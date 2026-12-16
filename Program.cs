using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet($"/abdimuratov2005_yandex_com", (string? x, string? y) => Return(x, y));

string Return(string? x, string? y)
{
  if (BigInteger.TryParse(x, out BigInteger parsedX) && BigInteger.TryParse(y, out BigInteger parsedY))
  {
    if (parsedX > BigInteger.Zero && parsedY > BigInteger.Zero)
    {
      var result = parsedX / Gcd(parsedX, parsedY) * parsedY;
      return result.ToString();
    }
  }

  return "NaN";
}

BigInteger Gcd(BigInteger a, BigInteger b)
{
  while (b != BigInteger.Zero)
  {
    var temp = a % b;
    a = b;
    b = temp;
  }
  return a;
}

app.Run();
