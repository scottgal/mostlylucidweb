using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace PrinterPacker;

public record PrintRequest(string[]? Parts);

public static class Api
{
    public static void Run(Plate plate)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddSingleton(_=>new Planner("standard"));
        var app = builder.Build();
        var catalogue = plate.Parts.Keys.ToArray();

        app.MapPost("/layout", (PrintRequest request, Planner model) =>
        {
            if (request.Parts is not {Length:16} names || names.Distinct().Count()!=16)
                return Results.BadRequest("Choose 16 different parts.");
            var ids=names.Select(name=>Array.IndexOf(catalogue,name)).Order().ToArray();
            if(ids[0]<0) return Results.BadRequest("Unknown part. Check parts.json.");
            var scores=model.Score(ids,ids.Sum(i=>plate.Keys[i][1]),13);
            var attempts=0;
            foreach(var plan in Enumerable.Range(0,12).OrderByDescending(i=>scores[i]))
            {
                attempts++;
                var layout=plate.Pack(ids,13,plan);
                if(layout.Count!=16) continue;
                return Results.Ok(new {plan,attempts,placements=layout.Select(m=>new {
                    part=catalogue[m.Id],x=m.X+1,y=m.Y+1,degrees=90*m.Turn})});
            }
            return Results.UnprocessableEntity("None of the twelve strategies completed this plate.");
        });
        app.Run("http://127.0.0.1:5087");
    }
}
