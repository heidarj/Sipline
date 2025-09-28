# Quickstart (Feature Development Flow)

This quickstart focuses on validating the beer tasting event end‑to‑end for MVP using contract & integration tests.

## Prerequisites

- .NET 8 SDK installed
- Azure Cosmos DB emulator or connection string
- Microsoft Identity app registration (client id, tenant settings)
- Application Insights instrumentation key (or connection string)

## High-Level Steps

1. Create Event (host) -> returns event_id
2. Add beers (search or manual) -> returns lineup items
3. Start event (activate first beer if guided) or switch to free mode
4. Participant joins with secret (if enabled) -> receives admission
5. Participant submits ratings (multiple beers)
6. Aggregates update & SignalR events broadcast
7. Host closes event -> recap snapshot generated
8. Retrieve recap (personal + group) & metrics endpoint (admin/host)

## Minimal Smoke Test (Manual)

1. Launch app locally (dotnet run)
2. Sign in as host (any Microsoft account allowed in PUBLIC mode)
3. Create event with 3 beers (manual entries acceptable)
4. Open second browser/incognito -> participant sign in
5. Join event using displayed secret
6. In free-for-all mode rate all beers, edit one rating twice
7. Confirm dashboard updates within 5s
8. Close event, verify recap shows top favorite & polarizing (if >=3 ratings)
9. Attempt rating edit post-close -> expect 409
10. Reopen event, edit rating, close again -> confirm new version in recap list

## Expected Outcomes

- Real-time updates visible (ratings count increments without manual refresh)
- Aggregates consistent with displayed ratings
- Recap snapshot immutable after closure until reopen
- Audit log entries for rating_submit, rating_update, event_close, event_reopen

## Troubleshooting

- No real-time updates: check SignalR negotiate endpoint & console logs
- Aggregates stale >5s: inspect change feed processor logs, ensure lease container exists
- Admission failure: verify secret_enabled + secret_bypasses_approval flag logic

-- End Quickstart --
