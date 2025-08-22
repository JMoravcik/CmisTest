using CmisTest.Logic.Data;
using CmisTest.Logic.Tools;
using CmisTest.Logic.Tools.Implementations;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICrosswordSolver, CrosswordSolver>();
var app = builder.Build();


app.MapGet("/", () => "Hello World!");

app.MapPost("/solve", (ICrosswordSolver solver, [FromBody] CrosswordData request ) =>
{
    var solvedCrossword = solver.SolveCrossword(request);
    return Results.Ok(solvedCrossword);
});

app.Run();
