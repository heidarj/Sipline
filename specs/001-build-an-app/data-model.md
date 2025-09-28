# Phase 1 Data Model

Source: `spec.md` FRs & research decisions

## Overview

The data model centers on an Event aggregate boundary. Ratings, lineup items, invites, roles, and recap artifacts are event‑partitioned to optimize locality and RU consumption (Cosmos partition key `/eventId`). Global configuration and roles use independent partitions keyed by id.

## Entities

### Event

Fields:

- id (GUID)
- title (string, 3-120 chars)
- scheduled_at (UTC datetime)
- mode (enum: guided|free)
- status (enum: draft|active|closed|reopened)
- host_user_id (string)
- visibility (enum: private|public)
- join_secret_hash (string nullable)
- secret_enabled (bool, default true)
- approval_required (bool, default false)
- secret_bypasses_approval (bool, default true)
- lineup_order (array<beer_id>)
- created_at (UTC datetime)
- published_at (UTC datetime nullable)
- version (int, increment on reopen for recap relationship)

Validation:

- scheduled_at must be > now - 5 minutes (grace) on creation
- title trimmed; collapse multi-space

### Beer

Fields:

- id (GUID)
- external_id (string nullable)
- name (string, required)
- style (string, required or 'Unknown')
- brewery (string nullable)
- abv (decimal nullable 0–70)
- description (string nullable, max 2000)
- image_url (string nullable)
- source (enum: external|manual)
- added_by (user id)
- created_at (UTC datetime)

Invariants:

- (event_id, external_id) unique enforced via LineupItem constraint not here.

### LineupItem

Fields:

- id (GUID)
- event_id
- beer_id
- position (int >=0)
- is_active (bool) // guided only; at most one true
- active_started_at (UTC datetime nullable)
- active_ended_at (UTC datetime nullable)
- is_removed (bool default false)
- removed_at (UTC datetime nullable)
- removed_by (user id nullable)

Constraints:

- Unique (event_id, position)
- Positions stable; removed items keep position.
- At most one is_active per event.

### Participant (User lightweight projection)

Fields:

- id (GUID)
- display_name (string)
- primary_email (string)
- joined_events_count (int denormalized)
- created_at (UTC datetime)
- last_active_at (UTC datetime)

### PreferenceProfile

Fields:

- id (GUID)
- participant_id
- liked_styles (array of string, max 50)
- avoided_styles (array of string, max 50)
- derived_style_vector (array of float, nullable)
- updated_at (UTC datetime)

### Rating

Partition: event_id

Fields:

- id (GUID)
- event_id
- beer_id
- participant_id
- score (decimal 0.0–5.0 step 0.1)
- notes (string nullable, max 1000)
- created_at (UTC datetime)
- updated_at (UTC datetime nullable) // edit in free-for-all or during active guided turn
- revision (int >=1)
- audit: previous_score (optional stored only for last change?) -> For full history rely on ActivityLog

Rules:

- Edits allowed until final close (FR‑007, FR‑018). On reopen new edits allowed; revision increments.

### HighlightAggregate (working / streaming)

Fields:

- id (event_id) // 1:1
- event_id
- version (int matches Event.version)
- top_favorite_beer_id
- polarizing_beer_id
- trending_beer_id
- metrics: per_beer { beer_id: { avg, count, stdev, rolling_samples[] } }
- updated_at

### RecapSnapshot

Fields:

- id (GUID)
- event_id
- version (int)
- generated_at
- group_ranking (array of beer_id)
- personal_rankings (array of objects: participant_id, ordered_beer_ids[]) // potential size risk; monitor
- polarizing_beer_id
- style_insights (array of objects: style, affinity_score)

### InviteToken

Fields:

- token (string unguessable)
- event_id
- created_at
- revoked_at (nullable)
- expires_at (nullable)
- created_by

### EventInvite

Fields:

- id (GUID)
- event_id
- participant_email (string) // user may not exist yet
- participant_user_id (nullable)
- status (enum invited|accepted|declined|revoked|pending)
- created_at
- updated_at
- calendar_sent_at (nullable)

### UserEventRole

Fields:

- id
- event_id
- user_id
- role (host|participant)
- joined_at
- left_at (nullable)
- rating_completion_percent (0–100)

### RoleAssignment

Fields:

- id
- user_id
- role_name (EVENT_CREATOR|ADMIN)
- granted_by
- granted_at
- revoked_at (nullable)

### InstanceConfig

Singleton Document (id = 'instance')

Fields:

- id
- mode (PRIVATE_ORG|PUBLIC)
- allowed_domains (array of string)
- telemetry_enabled (bool)
- feature_flags (object)
- updated_at

### EventSecurity (Logical grouping inside Event)

Represented by fields on Event (secret hash etc.)

### ActivityLog (Append-only)

Fields:

- id (GUID)
- event_id (nullable for global)
- type (enum: event_create|beer_add|beer_remove|mode_switch|rating_submit|rating_update|join_attempt|join_success|join_denied|secret_rotate|secret_toggle|role_grant|role_revoke|event_close|event_reopen)
- actor_user_id (nullable system)
- payload (object serializing before/after deltas)
- created_at

## Relationships Summary

- Event 1..* LineupItem (ordered) -> Beer many via beer_id
- Event 1..* Rating (participant scoped)
- Participant 1..* Rating
- Event 1..* EventInvite -> optional Participant
- Event 1..* UserEventRole -> Participant
- Event 1..1 HighlightAggregate
- Event 1..* RecapSnapshot (versioned)

## Derived / Computed Rules

- rating_completion_percent = (# beers rated by user where not removed) / (# lineup beers where not removed) * 100
- top_favorite computed with threshold count>=3 and highest avg
- polarizing tie break by higher count
- trending uses rolling_samples ring buffer; compute delta between avg(last N) and avg(previous N) where N tuned (e.g., 5 samples or 10m window)

## Indexing & Partitioning (Cosmos)

Partition Keys:

- Ratings, LineupItem, HighlightAggregate, EventInvite, UserEventRole, ActivityLog (event_id)
- RecapSnapshot (event_id) (query by event)
- Beer (id) (may be reused across events; cross-event referencing allowed but lineup scoping by LineupItem)
- Event (id)
- RoleAssignment (id)
- InstanceConfig (id='instance')

Composite Index Considerations (later if needed): (event_id, beer_id) for rating fetch; (event_id, created_at) for chronological log tail.

## Validation & Error Modes

- Duplicate external_id: reject on adding lineup (conflict error)
- Rating edit after closure: 409 Conflict
- Join attempt unauthorized domain: 403 with reason code
- Secret mismatch: 401 with RETRY indication

## Open Risks (Data Model)

- Potential large RecapSnapshot size for many participants; mitigation: compress personal_rankings or move to separate collection later.
- ActivityLog growth: apply TTL (e.g., 90 days) later.

-- End Data Model --
