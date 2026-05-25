using ApiGuildaAventureiros.Classes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


var dao = new MissaoDAO();


app.MapGet("/api/missoes/abertas", async () =>
{
    var lista = await dao.BuscarAbertasAsync();
    return Results.Ok(lista);
});
app.MapPost("/api/missoes", async (Missao novaMissao) =>
{
    if (novaMissao.Recompensa <= 0)
        return Results.BadRequest("A recompensa deve ser maior que zero.");

    await dao.NovaMissaoAsync(novaMissao);
    return Results.Ok("Missão publicada!");
});

app.MapPut("/api/missoes/{id}/concluir", async (int id) =>
{
    await dao.ConcluirMissaoAsync(id);
    return Results.Ok("Missão concluída!");
});

app.Run();