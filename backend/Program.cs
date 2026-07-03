using GastosBackend.Models;
using GastosBackend.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Register the data store as a singleton service so all requests share the same cached state.
builder.Services.AddSingleton<DataStore>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/people", (DataStore store) => Results.Ok(store.GetPeople()));

app.MapPost("/api/people", async (PersonCreateRequest request, DataStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new { message = "O nome da pessoa é obrigatório." });
    }

    if (request.Age < 0)
    {
        return Results.BadRequest(new { message = "A idade deve ser um número positivo." });
    }

    var person = new Person
    {
        Id = Guid.NewGuid(),
        Name = request.Name.Trim(),
        Age = request.Age
    };

    await store.AddPersonAsync(person);
    return Results.Created($"/api/people/{person.Id}", person);
});

app.MapDelete("/api/people/{id:guid}", async (Guid id, DataStore store) =>
{
    var deleted = await store.DeletePersonAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound(new { message = "Pessoa não encontrada." });
});

app.MapGet("/api/transactions", (DataStore store) => Results.Ok(store.GetTransactions()));

app.MapPost("/api/transactions", async (TransactionCreateRequest request, DataStore store) =>
{
    if (request.PersonId == Guid.Empty)
    {
        return Results.BadRequest(new { message = "O identificador da pessoa é obrigatório." });
    }

    if (string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.BadRequest(new { message = "A descrição da transação é obrigatória." });
    }

    if (request.Value <= 0)
    {
        return Results.BadRequest(new { message = "O valor da transação deve ser maior que zero." });
    }

    if (!TryParseTransactionType(request.Type, out var transactionType))
    {
        return Results.BadRequest(new { message = "O tipo da transação deve ser 'despesa' ou 'receita'." });
    }

    var person = store.GetPersonById(request.PersonId);
    if (person is null)
    {
        return Results.BadRequest(new { message = "Pessoa informada não existe no cadastro." });
    }

    if (person.Age < 18 && transactionType == TransactionType.Income)
    {
        return Results.BadRequest(new { message = "Menores de 18 anos não podem cadastrar receitas." });
    }

    var transaction = new Transaction
    {
        Id = Guid.NewGuid(),
        Description = request.Description.Trim(),
        Value = request.Value,
        Type = transactionType,
        PersonId = person.Id,
        CreatedAt = DateTime.UtcNow
    };

    await store.AddTransactionAsync(transaction);
    return Results.Created($"/api/transactions/{transaction.Id}", transaction);
});

app.MapGet("/api/totals", (DataStore store) => Results.Ok(store.GetTotals()));

app.MapGet("/", () => Results.Ok(new { message = "API de controle de gastos residenciais ativa." }));

app.Run("http://localhost:5000");

static bool TryParseTransactionType(string typeString, out TransactionType type)
{
    if (string.Equals(typeString, "despesa", StringComparison.OrdinalIgnoreCase) || string.Equals(typeString, "expense", StringComparison.OrdinalIgnoreCase))
    {
        type = TransactionType.Expense;
        return true;
    }

    if (string.Equals(typeString, "receita", StringComparison.OrdinalIgnoreCase) || string.Equals(typeString, "income", StringComparison.OrdinalIgnoreCase))
    {
        type = TransactionType.Income;
        return true;
    }

    type = default;
    return false;
}

public record PersonCreateRequest(string Name, int Age);
public record TransactionCreateRequest(Guid PersonId, string Description, decimal Value, string Type);
