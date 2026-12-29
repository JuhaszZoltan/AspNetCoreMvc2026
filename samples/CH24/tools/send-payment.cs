// Eljátssza a fizetési szolgáltatót: dotnet run tools/send-payment.cs 1 19000
using System.Security.Cryptography;
using System.Text;

string secret = "proba-titok-fejleszteshez";
long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
string body = $$"""
    {"type":"payment.succeeded","bookingId":{{args[0]}},"amount":{{args[1]}},
    "createdAt":"{{DateTime.Now:s}}"}
    """;
byte[] hash = HMACSHA256.HashData(
    Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes($"{timestamp}.{body}"));

using HttpClient http = new();
http.DefaultRequestHeaders.Add("X-Timestamp", timestamp.ToString());
http.DefaultRequestHeaders.Add("X-Signature", Convert.ToHexStringLower(hash));
using HttpResponseMessage response = await http.PostAsync(
    "http://localhost:5260/webhooks/payments",
    new StringContent(body, Encoding.UTF8, "application/json"));
Console.WriteLine((int)response.StatusCode);
