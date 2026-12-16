var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet($"/abdimuratov2005_yandex_com", (string? x, string? y) => Return(x, y));

string Return(string? x, string? y)
{
  if (long.TryParse(x, out long parsedX) && long.TryParse(y, out long parsedY))
  {
    if (parsedX > 0 && parsedY > 0)
    {
      var result = parsedX / Gcd(parsedX, parsedY) * parsedY;
      return result.ToString();
    }
  }

  return "NaN";
}

long Gcd(long a, long b)
{
  while (b != 0)
  {
    var temp = a % b;
    a = b;
    b = temp;
  }
  return a;
}

app.Run();
