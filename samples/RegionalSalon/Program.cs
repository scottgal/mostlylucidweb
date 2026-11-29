using Mostlylucid.Relevance;
using Mostlylucid.Relevance.Sqlite;
using RegionalSalon;

const string king = "King Street";
const string market = "Market Street";
const string region = "north";
var fridays = new[] { 0, 7 * 1440, 14 * 1440 };
var shifts = fridays.SelectMany((day, i) => new[]
{
    new Shift($"friday-{i + 1}", "Sarah", king, day + 720, day + 960),
    new Shift($"market-{i + 1}", "Jo", market, day + 720, day + 960)
}).ToArray();
Visit[] committed = [new("promised-sarah", king, "removal", fridays[2] + 780, 60, "Sarah")];
var planner = new RegionalPlanner(shifts, committed,
    new Dictionary<string, string[]> { ["Sarah"] = ["removal", "gels"], ["Jo"] = ["gels"] },
    new Dictionary<string, int> { [king] = 1, [market] = 2 });

var busy = fridays.SelectMany((day, i) => new[]
{
    new Visit($"king-{i}", king, "gels", day + 720, 45),
    new Visit($"market-a-{i}", market, "removal", day + 720, 60),
    new Visit($"market-b-{i}", market, "removal", day + 780, 60)
}).ToArray();
var quiet = busy.Where(visit => !visit.Id.StartsWith("market-b-", StringComparison.Ordinal)).ToArray();
var request = new ShiftRequest(region, "Sarah", king, market, ["friday-1", "friday-2", "friday-3"]);
var previews = planner.Preview(request, [busy, quiet]);
if (previews.Count != 3 || previews.Any(move => move.ShiftIds.Contains("friday-3")))
    throw new InvalidOperationException("Expected the promised booking to block the full request and Friday 3.");

var directory = Path.Combine(Path.GetTempPath(), "regional-salon-" + Guid.NewGuid().ToString("N"));
await using var hub = new RelevanceHub(new SqliteRelevanceFactory(directory, ["local"]));
var engine = await hub.OpenAsync(new RelevanceSpace(region, "shift-moves"), RelevanceDefinition.ForVectors(3));

// Fixture evidence for the region. It belongs to the policy's subject, not to Sarah's customer record.
await engine.SaveAsync("items", new RelevanceItem("earlier-move", [-0.25f, 0.5f, 1f]));
await engine.SaveAsync("events", new RelevanceObservation("prior-approval", region, "earlier-move", "helpful"));
var pool = previews.Select(move => new RelevanceItem(move.Id,
    [(float)(move.SourceDelta / 4), (float)(move.DestinationDelta / 4), 1f])).ToArray();
var suggestions = await engine.RankCandidatesAsync(region, "next", pool, count: pool.Length);

foreach (var suggestion in suggestions)
{
    var move = previews.Single(candidate => candidate.Id == suggestion.Id);
    Console.WriteLine($"{move.Id}: {king} {move.SourceDelta:+0.0;-0.0;0}, " +
                      $"{market} {move.DestinationDelta:+0.0;-0.0;0}, region {move.RegionalDelta:+0.0;-0.0;0}");
}

// The manager chooses the two-shift alternative after reviewing the ranked list.
var selected = previews.Single(move => move.ShiftIds.Length == 2);
var approved = planner.Approve("manager-approval-1", selected);
if (planner.Approve("manager-approval-1", selected) != approved)
    throw new InvalidOperationException("Retry should return the original approval.");

try
{
    planner.Approve("another-command", selected);
    throw new Exception("Expected stale approval to be rejected.");
}
catch (InvalidOperationException exception) when (exception.Message == "The rota changed. Preview again.")
{
    Console.WriteLine("Stale approval rejected.");
}

var baseline = new RegionalPlanner(shifts, committed,
    new Dictionary<string, string[]> { ["Sarah"] = ["removal", "gels"], ["Jo"] = ["gels"] },
    new Dictionary<string, int> { [king] = 1, [market] = 2 });
var before = baseline.RunApprovedPlan(busy);
var actual = planner.RunApprovedPlan(busy);
Console.WriteLine($"Approved: {approved.Id}. Fixture actuals under the busy scenario:");
foreach (var branch in new[] { king, market })
    {
    var baselineCount = before.Count(visit => visit.Branch == branch);
    var approvedCount = actual.Count(visit => visit.Branch == branch);
    var expected = branch == king ? approved.SourceDelta : approved.DestinationDelta;
    Console.WriteLine($"  {branch}: baseline {baselineCount}, approved {approvedCount}, " +
                      $"scenario delta {approvedCount - baselineCount}, forecast delta {expected:0.0}");
}

RegionalReport.WriteTechnicianEvidence(
[
    new(king, "Sarah", "removal", 65, 52, false),
    new(market, "Sarah", "removal", 65, 55, false),
    new(market, "Sarah", "removal", 65, 58, true)
]);
RegionalReport.WriteLeadEvidence(
[
    new("Sarah", market, "Moved a qualified colleague onto the delayed removal.", 1, 0)
]);
