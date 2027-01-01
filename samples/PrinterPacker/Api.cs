using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace PrinterPacker;

public record PrintRequest(string[]? Parts);

public static class Api
{
    public static void Run(Plate plate)
    {
        const int width = 13; // This endpoint serves the standard printer only.
        Contract.Load("standard", plate); // Fail before listening if IDs have changed.
        var builder = WebApplication.CreateBuilder();
        // The host disposes the shared ONNX session on shutdown. The board
        // and the inference result are private to each request.
        builder.Services.AddSingleton(_ => new Planner("standard"));
        var app = builder.Build();
        var catalogue = plate.Parts.Keys.ToArray();

        app.MapPost("/layout", (PrintRequest request, Planner model) =>
        {
            if (request.Parts is not { Length: Plate.JobSize } names ||
                names.Distinct().Count() != Plate.JobSize)
                return Results.BadRequest("Choose 16 different parts.");

            // Match training order. In particular, never send an unknown ID
            // (-1) to the embedding lookup, where it could select the last row.
            var ids = names.Select(name => Array.IndexOf(catalogue, name)).Order().ToArray();
            if (ids[0] < 0) return Results.BadRequest("Unknown part. Check parts.json.");

            var scores = model.Score(ids, ids.Sum(i => plate.Keys[i][1]), width);
            var attempts = 0;
            foreach (var plan in Enumerable.Range(0, Plate.Plans).OrderByDescending(i => scores[i]))
            {
                attempts++;
                var layout = plate.Pack(ids, width, plan);
                if (layout.Count != ids.Length) continue;

                // The diagrams and HTTP response number squares from one.
                var placements = layout.Select(m => new
                {
                    part = catalogue[m.Id], x = m.X + 1, y = m.Y + 1, degrees = m.Degrees
                });
                return Results.Ok(new { plan, attempts, placements });
            }
            // A failed search says nothing about layouts outside these strategies.
            return Results.UnprocessableEntity("None of the twelve strategies completed this plate.");
        });
        app.Run("http://127.0.0.1:5087");
    }
}
