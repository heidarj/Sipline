# Feature Specification: Beer Tasting Social & Guided Event Platform

**Feature Branch**: `001-build-an-app`  
**Created**: 2025-09-27  
**Status**: Draft  
**Input**: User description provided (beer tasting social event application)

## Execution Flow (main)

```text
1. Parse user description from Input
   → If empty: ERROR "No feature description provided"
2. Extract key concepts from description
   → Identify: actors, actions, data, constraints
3. For each unclear aspect:
   → Mark with [NEEDS CLARIFICATION: specific question]
4. Fill User Scenarios & Testing section
   → If no clear user flow: ERROR "Cannot determine user scenarios"
5. Generate Functional Requirements
   → Each requirement must be testable
   → Mark ambiguous requirements
6. Identify Key Entities (if data involved)
7. Run Review Checklist
   → If any [NEEDS CLARIFICATION]: WARN "Spec has uncertainties"
   → If implementation details found: ERROR "Remove tech details"
8. Return: SUCCESS (spec ready for planning)
```

---

## ⚡ Quick Guidelines

- ✅ Focus on WHAT users need and WHY
- ❌ Avoid HOW to implement (no tech stack, APIs, code structure)
- 👥 Written for business stakeholders, not developers

### Section Requirements

- **Mandatory sections**: Must be completed for every feature
- **Optional sections**: Include only when relevant to the feature
- When a section doesn't apply, remove it entirely (don't leave as "N/A")

### For AI Generation

When creating this spec from a user prompt:

1. **Mark all ambiguities**: Use [NEEDS CLARIFICATION: specific question] for any assumption you'd need to make
2. **Don't guess**: If the prompt doesn't specify something (e.g., "login system" without auth method), mark it
3. **Think like a tester**: Every vague requirement should fail the "testable and unambiguous" checklist item
4. **Common underspecified areas**:
   - User types and permissions
   - Data retention/deletion policies  
   - Performance targets and scale
   - Error handling behaviors
   - Integration requirements
   - Security/compliance needs

---

## User Scenarios & Testing *(mandatory)*

### Primary User Story

A host creates a beer tasting event (guided or free‑for‑all), imports a curated list of beers with metadata
and invites participants. Participants join from their devices, view the active or full lineup, taste beers,
record ratings with optional tasting notes, see evolving crowd sentiment (favorite, divisive, trending), and
at event end receive a recap summarizing personal ratings, group rankings, polarization, and style insights.

### Acceptance Scenarios

1. **Given** a host has created a guided event with a lineup of beers and participants have joined,
   **When** the host advances to the next beer, **Then** all participant interfaces update to show that beer
   as active and promote rating of the active beer, also allowing user to navigate the previous beers to view or amend ratings.
2. **Given** a free‑for‑all event with 10 beers imported, **When** a participant rates any subset of beers in
   any order, **Then** their ratings appear in the shared dashboard aggregates within seconds and overall
   favorites update accordingly.
3. **Given** participants have rated at least 5 beers, **When** the event ends, **Then** each participant can
   view a recap including: top 3 group favorites, their personal top 3, most polarizing beer (highest stdev),
   and a list of recommended styles based on preference patterns.
4. **Given** an invite link is sent to an email address, **When** the recipient opens it prior to event start,
   **Then** they see event details (time, mode, lineup preview) and a Join action.
5. **Given** a beer source integration returns metadata (style, ABV, image), **When** the host searches and
   adds a beer, **Then** that metadata is displayed without manual re‑entry.
6. **Given** a host authenticated with a Microsoft work or personal account begins typing a colleague's name,
   **When** matching contacts are found, **Then** the host can select them and send invites without manually
   entering email addresses.
7. **Given** an invited user receives a calendar invite, **When** they accept it in their calendar client,
   **Then** the event appears in their in‑app dashboard under Upcoming Events.
8. **Given** a user with past attendance history signs in, **When** they open their dashboard, **Then** they
   see a chronological list of past events with recap access.
9. **Given** a host marks an event as public, **When** another authenticated user visits the homepage on the
   event day, **Then** the public event appears in a "Today's Public Tastings" list.
10. **Given** a user attempts to join a public event with default security settings (join secret enabled & host
   approval ON), **When** the user submits the correct event join secret, **Then** they are admitted immediately;
   if the secret is incorrect or missing, the attempt is rejected with a retry prompt (no pending state). If
   the host has disabled the secret but left approval ON, joins enter a Pending state until explicitly approved.
11. **Given** a host revokes an outstanding invite, **When** the invitee refreshes their dashboard, **Then** the
   event is removed from their Upcoming list within 60 seconds.
12. **Given** the app is running in a private organizational instance, **When** a user from the configured tenant signs in,
    **Then** sign‑in succeeds and organization directory contact search is available.
13. **Given** the app is running in a private organizational instance, **When** a user from an external domain attempts sign‑in,
    **Then** the attempt is rejected with a message indicating restricted access.
14. **Given** the app is running in a public instance, **When** an authenticated user without the EVENT_CREATOR role attempts to create an event,
    **Then** the action is blocked and they are prompted to request elevation.
15. **Given** the app is running in a public instance, **When** an EVENT_CREATOR creates an event, **Then** the event is created and logged with mode=public and creator_role=granted.
16. **Given** a user in public mode searches for contacts, **When** they type a name, **Then** only personal address book contacts (not org directory) are suggested.
17. **Given** an admin revokes EVENT_CREATOR from a user in public mode, **When** that user next attempts event creation, **Then** it fails with a permission error.
18. **Given** telemetry is enabled, **When** events are created, joined, or denied, **Then** structured logs include instance_mode, action, user_id (hashed), and outcome.

### Edge Cases

- Participant joins after event has already started (guided mode) → interface should show current beer and
  mark previous beers as “Missed” but still allow late rating backfill.
- Duplicate beer accidentally added → system should prevent identical item (same external ID) in lineup.
- Participant loses connection mid‑rating → partial input should not commit until submitted; unsent rating
  should be locally recoverable.
- Host switches mode mid‑event (guided ↔ free‑for‑all) → Allowed. Original guided order MUST be preserved and
   recoverable after any number of switches. When switching from guided → free, all beers become simultaneously
   rateable. When switching from free → guided, previously captured ratings remain; a participant MAY edit an
   existing rating only while that beer is the active guided beer.
- Beer source API outage OR beer not found in external catalog (e.g., newly released / never checked in)
   → provide manual entry flow: required minimal fields (name, style or 'Unknown', optional brewery, optional
   ABV, optional description). Image not required; use placeholder if absent.
- Calendar integration permission denied → system must still issue downloadable ICS file.
- Very large contact list (>5k) → incremental search without loading entire set.
- Public event converted back to private → previously joined users retained; event removed from discovery feed.
- Two events same start time & title → dashboard distinguishes by host name & unique ID.
- Cross‑timezone participants → times shown in local TZ with original TZ annotation.
- Public instance user attempts org directory search → returns empty result with explanation.
- Private instance misconfigured (no domains) → system falls back to maintenance mode blocking sign‑ins until config fixed.
- Role escalation race: two admins grant EVENT_CREATOR simultaneously → idempotent single assignment.
- Attempted event creation flood in public mode by non‑creators → rate limiting & audit log entries.
- Telemetry sink unavailable → events queued with backoff; after threshold revert to minimal in‑memory counters.

## Clarifications

### Session 2025-09-28

- Q1: What are the exact rating edit rules in free‑for‑all mode? → A: Unlimited edits until event closes; each edit audit‑logged.
- Q2: How should polarization (most polarizing beer) handle ties? → A: Higher rating count wins.
- Q3: What recap generation timing model should the system use at event end? → A: Streaming: recap progressively builds during event and finalizes on close.
- Q4: How should the system handle deletion/removal of a beer after ratings exist? → A: Logical soft delete: hide from active UI, keep in recap & metrics.
- Q5: How should approval + join secret interact when BOTH are enabled? → A: Host chooses per event (toggle secret_bypasses_approval, default true).

Notes:

- Edge case for repeated free‑for‑all edits captured (audit log + aggregate recompute).
- Soft delete semantics integrated (FR-051, entity LineupItem fields).
- Streaming recap reflected in FR-013.
- Polarization tie-break logic reflected in FR-010.
- Approval + secret toggle integrated into FR-041 & EventSecurity.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST allow a host to create a tasting event specifying: title, date/time, mode (guided | free), lineup size.
- **FR-002**: System MUST import beers by search from a trusted external source returning: name, style, ABV, brewery, description, image URL, external ID.
- **FR-003**: System MUST prevent adding the same external beer (same external ID) more than once to a single lineup.
- **FR-004**: System MUST enable sending invitations (email/shareable link) containing event summary and lineup preview.
- **FR-005**: Participants MUST authenticate using a Microsoft work or personal account. In PRIVATE mode, only
   users from the configured tenant/domain list are permitted. In PUBLIC mode, any Microsoft account may sign
   in. Invite links authorize access but NEVER bypass login.
- **FR-006**: In guided mode, only the currently active beer is rateable; advancing is host‑controlled.
- **FR-007**: In free‑for‑all mode, all lineup beers are simultaneously rateable in any order. Participants MAY edit a rating for any beer unlimited times until the event is closed; each edit MUST be audit‑logged and MUST trigger aggregate recomputation within the near‑real time SLA.
- **FR-008**: System MUST capture per‑participant rating (e.g., 0.0–5.0 scale) and optional tasting notes per beer.
- **FR-009**: System MUST update aggregate metrics (average rating, rating count, standard deviation) in near‑real time (<5s) after each rating submission.
- **FR-010**: System MUST compute and display dynamic highlights: current top favorite (highest avg with ≥3 ratings),
  most polarizing (highest stdev with ≥3 ratings; tie-break = beer with higher rating count), trending (largest
  average rating delta over a rolling 10‑minute window). Rolling window length is a sensible default (10 minutes)
  and MAY be made configurable post‑MVP.
- **FR-011**: System MUST provide a shared dashboard visible to all participants showing lineup progress (guided) or completion percentages (free).
- **FR-012**: System MUST store participant stated style preferences (liked styles, avoided styles) prior to or during event.
- **FR-013**: System MUST maintain a progressively updating (streaming) recap data model during the event (partial rankings & emerging polarization) and on event closure MUST finalize an immutable recap snapshot per participant containing: personal ranking, group ranking, most polarizing beer, style alignment insights. After finalization, further rating edits are disallowed (see FR-018). If the host reopens the event (FR-018), the prior snapshot remains archived (versioned) and a new streaming recap instance resumes until re‑closed.
- **FR-014 (MVP)**: System MUST allow exporting event recap data to CSV (single downloadable file). No other
   export formats in MVP.
- **FR-015**: System MUST persist historical events for future viewing by host and participants who joined.
- **FR-016**: System MUST handle external API failures OR zero-result responses by offering a manual beer entry
   form requiring: name (non-empty), style (select or 'Unknown'), plus optional fields: brewery, ABV, description,
   image URL. If no image provided, a standard placeholder MUST display. Manual entries MUST be flagged with
   origin = "manual" and remain editable by host until first rating is submitted.
- **FR-017**: System MUST track when each participant submits a rating (timestamp) to enable timeline analytics.
- **FR-018**: System MUST prevent rating edits after event closure. Host MAY reopen a closed event, re‑enabling
   edits until re‑closed; all reopen/close actions are audit‑logged.
- **FR-019**: System MUST flag insufficient data (e.g., fewer than 3 ratings) before computing polarization metrics.
- **FR-020**: System MUST secure invite links (unguessable token) and invalidate tokens if event is deleted.
- **FR-021**: System MUST log key actions: event creation, beer additions/removals, mode changes, ratings submissions (for audit & troubleshooting).
- **FR-023**: System MUST ensure consistent UX wording for states: “Active”, “Upcoming”, “Rated”, “Missed”.
- **FR-025**: System MUST allow host to finalize event generating immutable summary snapshot.

- **FR-027**: System MUST allow mode switching (guided ↔ free) mid‑event without data loss; switching back to
   guided MUST restore the original lineup order.
- **FR-028**: When switching from free to guided mode, pre‑existing ratings MUST persist; participants MAY
   edit a prior rating during the beer's active guided turn (edits MUST update aggregates in near‑real
   time and be audit‑logged as an update event).

- **FR-029**: When a beer is not found in the external catalog (valid request, zero matches), the system MUST
   allow immediate manual creation without counting as an error; if the external API is unreachable (network
   failure), system MUST surface a retry option plus manual path. Both conditions MUST be distinguishable in
   audit logs (reason: NOT_FOUND vs SOURCE_UNAVAILABLE).

- **FR-030**: System MUST store minimal user profile after Microsoft sign‑in: user_id, display_name, primary_email.
- **FR-031**: System MUST provide type‑ahead contact search (≤10 results per query). In PRIVATE mode it sources
   organization directory + historical invitees; in PUBLIC mode it is limited to the user's personal contacts /
   historical invitees only. Latency target <500ms (p95).
- **FR-032**: System MUST generate a calendar invite (ICS file download) for every event creation AND attach/send
   to selected invitees; duplicate calendar entries must be avoided.
- **FR-033**: System MUST present a personal dashboard with Upcoming (future invited/hosting) and Past sections,
   each showing count badges.
- **FR-034**: System MUST support event visibility flag (private default, public optional) persisted with event.
- **FR-035**: System MUST list all public events starting "today" (00:00–23:59 server local) on a discovery page with
   title, start time (user local TZ), host name, and participant count (current number joined). No maximum
   capacity enforcement in MVP.
- **FR-036**: System MUST allow authenticated users to join public events; if host has approval workflow enabled
   and join secret disabled, join requests enter Pending until host approves or rejects.
- **FR-037**: System MUST prevent duplicate invites; attempting to re‑invite returns prior status (Invited | Accepted | Declined | Pending).
- **FR-038**: System MUST allow host to revoke invites, invalidating associated tokens within <60s propagation.
- **FR-039**: System MUST maintain per‑user attendance history including role (host|participant) and rating completion percentage.
- **FR-040**: System MUST offer downloadable ICS for every event to all authenticated users with access.
- **FR-041**: System MUST support an event join secret (default: enabled, 6-character mixed alphanumeric) displayed
   to host and already joined participants. A per‑event toggle `secret_bypasses_approval` (default true) determines
   interaction with approval: if true, providing the correct secret auto‑admits the user (approval skipped); if false,
   the correct secret is required first, then the join enters Pending awaiting host approval. Toggle changes affect
   only subsequent join attempts (not retroactive). Host MAY regenerate secret (invalidates prior secret), disable
   the secret entirely, or change the bypass toggle. All secret regenerations, enable/disable actions, and toggle
   changes MUST be audit‑logged.
- **FR-042**: System MUST support two deployment instance modes: PRIVATE_ORG and PUBLIC. Mode is immutable at
   runtime launch (change requires reconfiguration + restart) and exposed via telemetry.
- **FR-043**: In PRIVATE_ORG mode, authentication MUST reject users not belonging to allowed tenant/domain list
   with a clear error and correlation id.
- **FR-044**: In PUBLIC mode, directory (org-wide) lookup MUST be disabled; only personal address book & prior
   invites are searchable.
- **FR-045**: In PRIVATE_ORG mode, any authenticated user MAY create events; in PUBLIC mode only users with
   EVENT_CREATOR role may create events.
- **FR-046**: System MUST provide admin capability to grant/revoke EVENT_CREATOR role; operations are audit‑logged
   (actor, target, timestamp, previous_state, new_state).
- **FR-047**: Invitation workflow MUST adapt per mode: PRIVATE uses directory + manual email; PUBLIC uses personal
   contacts + manual email (no directory). UI MUST label source of each suggested contact.
- **FR-048**: System MUST emit structured telemetry for core actions (auth_success, auth_denied, event_create,
   invite_sent, invite_revoked, join_attempt, join_success, join_denied, rating_submitted) including instance_mode,
   anonymized user hash, outcome, latency_ms.
- **FR-049**: System MUST expose an administrative observability summary (endpoint or dashboard) with rolling 24h
   metrics: events_created, join_success_rate, join_denied_count, avg_ratings_per_event, error_rate, top 5 error codes.
- **FR-050**: Metrics Access Control: GLOBAL metrics (FR-049) visible only to ADMIN role. Event‑level metrics
   (e.g., ratings velocity, participation rate, error slices for that event) visible to event host and ADMIN.
   Host MAY generate a shareable read‑only link for their event metrics (expires ≤7 days). Access attempts are
   audit‑logged.
- **FR-051**: Beer Removal Semantics: If a lineup beer has zero ratings it MAY be fully removed (physical deletion). If ≥1 rating exists, removal MUST become a logical soft delete (is_removed=true, removed_at, removed_by). Soft‑deleted beers MUST: (a) be hidden from active/free‑for‑all selection list and guided progression, (b) remain in recap & all aggregate computations, (c) display a “Removed” label in historical & recap views, (d) preserve original position (no reindex). No reinstatement in MVP; adding again creates a new entry. Action MUST be audit‑logged with before_state/after_state.

### Deferred Technical Clarifications (Post‑MVP – intentionally out of scope for initial delivery)

| Topic | Deferred Detail | Reason for Deferral | Risk | Mitigation |
|-------|-----------------|--------------------|------|------------|
| Contact search pagination | Page size / pagination strategy | Non-essential for MVP with ≤10 incremental results | Potential perf degradation at scale | Introduce cursor pagination later |
| Telemetry retention & sampling policy | Exact retention period, sampling %, export pipeline | Operational concern; can be added after usage patterns emerge | Storage growth / noisy data | Enforce temporary 7‑day rolling store by ops script |
| Event capacity limits | Max participants & waitlist rules | Not critical to core tasting flow | Overcrowded events potential | Add soft warning if >N (config) later |


Ambiguities explicitly marked above—must be resolved before planning exits Phase 0 per constitution Principle 2.

#### Deferred / Post‑MVP (Removed Requirements for Traceability)

- FR-022 Session recovery (account login requirement reduces immediate need; revisit after initial auth flow).
- FR-024 Personalized recommendations (out of MVP; requires preference modeling iteration).
- FR-026 Participant subset filtering (nice-to-have analytics feature; defer for initial simplicity & focus).

### Key Entities *(include if feature involves data)*

- **Event**: Represents a tasting session. Attributes: id, title, scheduled_at, mode (guided|free), status (draft|active|closed), host_id, lineup_order, created_at.
- **Beer**: External or manual item in lineup. Attributes: id, external_id (nullable), name, style, brewery, abv, description, image_url, source, added_by, created_at.
- **LineupItem**: Join structure mapping Event↔Beer with position, is_active (guided), active_started_at, active_ended_at, is_removed (bool, default false), removed_at (nullable), removed_by (nullable user_id).
- **Participant**: User (lightweight or registered). Attributes: id, display_name, email (optional), preferences_profile_id, joined_at, last_active_at.
- **PreferenceProfile**: Captures liked_styles[], avoided_styles[], derived_style_vector (computed post‑event).
- **Rating**: Participant’s evaluation of a Beer in an Event. Attributes: id, event_id, beer_id, participant_id, score, notes, created_at.
- **HighlightSnapshot**: Derived metrics at time intervals or on demand. Attributes: id, event_id, top_favorite_beer_id, polarizing_beer_id, trending_beer_id, generated_at, calculation_basis.
- **InviteToken**: Secure join token. Attributes: token, event_id, created_at, expires_at (optional), revoked_at.
- **EventInvite**: Invitation record. Attributes: id, event_id, user_id, status (invited|accepted|declined|revoked|pending), created_at, updated_at, calendar_sent_at.
- **UserEventRole**: Attendance linkage. Attributes: id, event_id, user_id, role (host|participant), joined_at, left_at, rating_completion_percent.
- **EventVisibility**: (Conceptual; part of Event) visibility (private|public), published_at.
- **InstanceConfig**: mode (PRIVATE_ORG|PUBLIC), allowed_domains[], feature_flags (json), telemetry_enabled (bool).
- **RoleAssignment**: id, user_id, role_name (EVENT_CREATOR|ADMIN), granted_by, granted_at, revoked_at.
- **EventSecurity**: (Conceptual; part of Event) join_secret (hashed), secret_enabled (bool), approval_required (bool), secret_bypasses_approval (bool, default true), secret_last_rotated_at.

---

## Review & Acceptance Checklist

GATE: Automated checks run during main() execution

### Content Quality

- [x] No implementation details (languages, frameworks, APIs)
- [x] Focused on user value and business needs
- [x] Written for non-technical stakeholders
- [x] All mandatory sections completed

### Requirement Completeness

- [x] No [NEEDS CLARIFICATION] markers remain
- [x] Requirements are testable and unambiguous  
- [x] Success criteria are measurable
- [x] Scope is clearly bounded
- [x] Dependencies and assumptions identified

---

## Execution Status

Updated by main() during processing

- [ ] User description parsed
- [ ] Key concepts extracted
- [ ] Ambiguities marked
- [ ] User scenarios defined
- [ ] Requirements generated
- [ ] Entities identified
- [ ] Review checklist passed

---
