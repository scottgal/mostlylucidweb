using NailSalonScheduling;
using PackingCalendars;

namespace RegionalSalon;

public sealed record Shift(string Id, string Technician, string Branch, int Start, int End);
public sealed record Visit(string Id, string Branch, string Service, int Start, int Minutes,
    string? RequiredTechnician = null);
public sealed record ShiftRequest(string Region, string Technician, string From, string To, string[] ShiftIds);
public sealed record Move(string Id, long Revision, ShiftRequest Context, string[] ShiftIds,
    string[] AffectedVisits, double SourceDelta, double DestinationDelta)
{
    public double RegionalDelta => SourceDelta + DestinationDelta;
}

public sealed class RegionalPlanner(
    Shift[] initial,
    Visit[] commitments,
    IReadOnlyDictionary<string, string[]> skills,
    IReadOnlyDictionary<string, int> stations)
{
    private Shift[] shifts = initial.ToArray();
    private long revision;
    private readonly Dictionary<string, Move> approvals = new(StringComparer.Ordinal);

    public IReadOnlyList<Move> Preview(ShiftRequest request, IReadOnlyList<Visit[]> scenarios)
    {
        if (scenarios.Count == 0)
            throw new ArgumentException("Provide at least one demand scenario.", nameof(scenarios));

        var alternatives = new List<Move>();
        if (request.ShiftIds.Length is < 1 or > 3 || request.ShiftIds.Distinct().Count() != request.ShiftIds.Length)
            throw new ArgumentException("Choose one to three distinct shifts.", nameof(request));

        // Small fixture: enumerate every nonempty subset of the requested shifts.
        for (var mask = 1; mask < (1 << request.ShiftIds.Length); mask++)
        {
            var ids = request.ShiftIds.Where((_, index) => (mask & (1 << index)) != 0).ToArray();
            var proposal = Apply(shifts, request, ids);
            if (proposal is null || Replay(proposal, []).Count != commitments.Length)
                continue;

            var source = 0;
            var destination = 0;
            foreach (var scenario in scenarios)
            {
                var baseline = Replay(shifts, scenario);
                var revised = Replay(proposal, scenario);
                source += Count(revised, request.From) - Count(baseline, request.From);
                destination += Count(revised, request.To) - Count(baseline, request.To);
            }

            var affected = commitments.Where(visit => shifts.Any(shift =>
                ids.Contains(shift.Id) && (visit.Branch == request.From || visit.Branch == request.To) &&
                visit.Start < shift.End && shift.Start < visit.Start + visit.Minutes))
                .Select(visit => visit.Id).ToArray();
            alternatives.Add(new(string.Join(",", ids), revision, request, ids.ToArray(), affected,
                (double)source / scenarios.Count, (double)destination / scenarios.Count));
        }

        return alternatives;
    }

    // Single-owner console sample. A shared store would make this operation transactional.
    public Move Approve(string commandId, Move move)
    {
        if (approvals.TryGetValue(commandId, out var prior))
        {
            if (prior.Id != move.Id || prior.Revision != move.Revision ||
                prior.Context.Region != move.Context.Region || prior.Context.Technician != move.Context.Technician ||
                prior.Context.From != move.Context.From || prior.Context.To != move.Context.To)
                throw new InvalidOperationException("Command ID belongs to another approval.");
            return prior;
        }

        if (move.Revision != revision)
            throw new InvalidOperationException("The rota changed. Preview again.");
        var updated = Apply(shifts, move.Context, move.ShiftIds);
        if (updated is null || Replay(updated, []).Count != commitments.Length)
            throw new InvalidOperationException("The move would break an existing commitment.");
        shifts = updated;
        revision++;
        approvals.Add(commandId, move);
        return move;
    }

    public IReadOnlyList<Visit> RunApprovedPlan(IEnumerable<Visit> arrivals) => Replay(shifts, arrivals);

    private static int Count(IEnumerable<Visit> visits, string branch) =>
        visits.Count(visit => visit.Branch == branch);

    private static Shift[]? Apply(Shift[] plan, ShiftRequest request, string[] ids)
    {
        if (ids.Length == 0 || ids.Distinct().Count() != ids.Length || request.From == request.To ||
            ids.Any(id => !request.ShiftIds.Contains(id) || !plan.Any(shift =>
                shift.Id == id && shift.Branch == request.From && shift.Technician == request.Technician)))
            return null;

        var result = plan.Select(shift => ids.Contains(shift.Id)
            ? shift with { Branch = request.To } : shift).ToArray();
        foreach (var technician in result.GroupBy(shift => shift.Technician))
        {
            var ordered = technician.OrderBy(shift => shift.Start).ToArray();
            for (var i = 1; i < ordered.Length; i++)
            {
                var travel = ordered[i - 1].Branch == ordered[i].Branch ? 0 : 25;
                if (ordered[i - 1].End + travel > ordered[i].Start)
                    return null;
            }
        }
        return result;
    }

    private List<Visit> Replay(Shift[] plan, IEnumerable<Visit> arrivals)
    {
        var opening = new TimeRange(plan.Min(shift => shift.Start), plan.Max(shift => shift.End));
        var resources = plan.GroupBy(shift => shift.Technician).Select(group =>
            new CalendarResource($"tech:{group.Key}", 1,
                group.Select(shift => new TimeRange(shift.Start, shift.End)).ToArray()))
            .Concat(stations.Select(branch => new CalendarResource($"station:{branch.Key}", branch.Value, [opening])));
        var calendar = new CapacityCalendar(resources);
        var served = new List<Visit>();
        foreach (var visit in commitments.OrderBy(visit => visit.Start).Concat(arrivals.OrderBy(visit => visit.Start)))
        {
            var end = visit.Start + visit.Minutes;
            foreach (var shift in plan.Where(shift => shift.Branch == visit.Branch && shift.Start <= visit.Start &&
                         end <= shift.End && skills[shift.Technician].Contains(visit.Service) &&
                         (visit.RequiredTechnician is null || visit.RequiredTechnician == shift.Technician)))
            {
                var time = new TimeRange(visit.Start, end);
                if (!calendar.TryReserve([new($"tech:{shift.Technician}", time), new($"station:{visit.Branch}", time)]))
                    continue;
                served.Add(visit);
                break;
            }
        }
        return served;
    }
}
