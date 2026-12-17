var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/daniksw1t_gmail_com", (int x, int y) =>
{
    if (x <= 0 || y <= 0)
    {
        return Results.BadRequest("NaN");
    }

    long nod = GetGcd(x, y);
    long nok = (x / nod) * y;
    return Results.Ok(nok.ToString());
});
static long GetGcd(long a, long b)
{
    while (b != 0)
    {
        long temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

app.Run();

