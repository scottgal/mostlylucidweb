# Regional salon planning

Run from the repository root:

```sh
dotnet run --project samples/RegionalSalon -c Release
```

The fixture starts with two branches and three dated shifts. A confirmed
appointment with Sarah blocks the whole request. The planner previews the
remaining choices, replays quiet and busy demand against both calendars,
and reports the change in completed visits by branch. Relevance ranks the
transient proposals using the region's seeded preference history. Approval
checks the revision and preserves the existing booking. The review compares
two simulator runs with the same visits. The final reports show synthetic
treatment and lead-cover evidence for a manager to inspect.

The planner reuses the resource calendar from NailSalonScheduling. The sample
uses fixed start times and durations, station counts, service qualifications,
and a fixed travel time. The rota and approval log are in memory. Relevance
uses a local SQLite database. Stock transfers, full staffing rules and
transactional multi-user approval are extensions discussed in the article.
