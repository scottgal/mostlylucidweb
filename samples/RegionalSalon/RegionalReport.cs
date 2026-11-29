namespace RegionalSalon;

public sealed record TreatmentOutcome(string Branch, string Technician, string Service,
    int StationMinutes, int TreatmentMinutes, bool Rework);
public sealed record LeadCover(string Technician, string Branch, string Handover,
    int BookingConflictsResolved, int CommitmentsMissed);

public static class RegionalReport
{
    public static void WriteTechnicianEvidence(IEnumerable<TreatmentOutcome> outcomes)
    {
        foreach (var group in outcomes.GroupBy(row => (row.Technician, row.Service, row.Branch)))
        {
            Console.WriteLine($"{group.Key.Technician}, {group.Key.Service}, {group.Key.Branch}: " +
                $"n={group.Count()}, average {group.Average(row => row.TreatmentMinutes):0} min, " +
                $"station time {group.Sum(row => row.StationMinutes)} min, " +
                $"rework {group.Count(row => row.Rework)}");
        }
    }

    public static void WriteLeadEvidence(IEnumerable<LeadCover> shifts)
    {
        foreach (var shift in shifts)
        {
            Console.WriteLine($"Lead cover: {shift.Technician}, {shift.Branch}, " +
                $"{shift.BookingConflictsResolved} conflicts resolved, " +
                $"{shift.CommitmentsMissed} commitments missed. {shift.Handover}");
        }
    }
}
