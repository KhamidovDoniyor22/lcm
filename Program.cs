using System.Numerics;

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/{**path}", (HttpContext ctx) =>
{
    var x = Parse(ctx.Request.Query["x"].ToString());
    var y = Parse(ctx.Request.Query["y"].ToString());
    if (x is null || y is null) return Results.Text("NaN", "text/plain");

    var gcd = BigInteger.GreatestCommonDivisor(x.Value, y.Value);
    return Results.Text((x.Value / gcd * y.Value).ToString(), "text/plain");
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");

static BigInteger? Parse(string s)
{
    if (s.Length == 0 || !s.All(char.IsAsciiDigit)) return null;
    var n = BigInteger.Parse(s);
    if (n.IsZero) return null;
    return n;
}
