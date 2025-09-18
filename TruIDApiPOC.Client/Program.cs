using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};

var client = new HttpClient();

var url = "https://localhost:7056/weatherforecast";
var apiKey = "partner-public-key";
var apiSecret = "partner-private-secret";
var method = "GET";
var timestamp = DateTime.UtcNow.ToString("r");
var contentType = "application/json";
string contentMd5 = ""; // GET request has no body

var requestPath = "/weatherforecast";

// Create canonical string
var canonicalString = $"{method}\n{contentMd5}\n{contentType}\n{timestamp}\n{requestPath}";

// HMAC-SHA256
using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(apiSecret));
var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(canonicalString));
var signature = Convert.ToBase64String(hash);

var request = new HttpRequestMessage(HttpMethod.Get, url);
request.Headers.Add("Authorization", $"TruID {apiKey}:{signature}");
request.Headers.Add("TimeStamp", timestamp);

var response = await client.SendAsync(request);
Console.WriteLine(await response.Content.ReadAsStringAsync());
