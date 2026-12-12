var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var store = new PaymentStore();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/payments/{id:guid}", (Guid id) =>
    store.Find(id) is { } payment ? Results.Ok(payment) : Results.NotFound());
app.MapPost("/payments", (HttpRequest request, CreatePayment input) =>
{
    var key = request.Headers["Idempotency-Key"].ToString().Trim();
    var currency = input.Currency?.Trim().ToUpperInvariant();
    if (key.Length is 0 or > 128 || input.Amount <= 0 ||
        decimal.Round(input.Amount, 2) != input.Amount ||
        currency is null || currency.Length != 3 ||
        currency.Any(c => c < 'A' || c > 'Z'))
        return Results.BadRequest(new { error = "Invalid key, amount or currency." });
    var (payment, created, conflict) = store.Create(key, input.Amount, currency);
    if (conflict) return Results.Conflict(new { error = "Key already used with a different request." });
    return created ? Results.Created($"/payments/{payment.Id}", payment) : Results.Ok(payment);
});
app.Run();

record CreatePayment(decimal Amount, string? Currency);
record Payment(Guid Id, decimal Amount, string Currency, string Status);
sealed class PaymentStore
{
    private readonly object gate = new();
    private readonly Dictionary<string, Payment> byKey = new(StringComparer.Ordinal);
    private readonly Dictionary<Guid, Payment> byId = new();
    public (Payment Payment, bool Created, bool Conflict) Create(string key, decimal amount, string currency)
    {
        lock (gate)
        {
            if (byKey.TryGetValue(key, out var prior))
                return (prior, false, prior.Amount != amount || prior.Currency != currency);
            var payment = new Payment(Guid.NewGuid(), amount, currency, "Initiated");
            byKey.Add(key, payment);
            byId.Add(payment.Id, payment);
            return (payment, true, false);
        }
    }
    public Payment? Find(Guid id) { lock (gate) return byId.GetValueOrDefault(id); }
}
