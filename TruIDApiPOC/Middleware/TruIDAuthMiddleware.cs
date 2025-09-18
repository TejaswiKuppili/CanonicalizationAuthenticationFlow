using System.Security.Cryptography;
using System.Text;
using TruIDApiPOC.Services;

namespace TruIDApiPOC.Middleware
{
    /// <summary>
    /// Middleware to authenticate requests using HMAC-SHA256 with TruID scheme.
    /// </summary>
    public class TruIDAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public TruIDAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Method to handle the authentication of incoming requests.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="repo"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context, PartnerRepository repo)
        {
            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing Authorization header");
                return;
            }

            if (!context.Request.Headers.TryGetValue("TimeStamp", out var timestampHeader))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Missing TimeStamp header");
                return;
            }

            var authHeaderValue = authHeader.ToString();
            if (!authHeaderValue.StartsWith("TruID "))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Authorization scheme");
                return;
            }

            var parts = authHeaderValue.Substring(6).Split(':'); // Remove "TruID " prefix
            if (parts.Length != 2)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Authorization format");
                return;
            }

            var apiKey = parts[0];
            var receivedSignature = parts[1];

            var partner = repo.GetPartnerByApiKey(apiKey);
            if (partner == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            // Get headers
            context.Request.Headers.TryGetValue("Content-MD5", out var contentMd5);
            var contentType = context.Request.ContentType ?? "application/json";
            var httpVerb = context.Request.Method;
            var requestPath = context.Request.Path + context.Request.QueryString;
            var timestamp = timestampHeader.ToString();

            // Create canonical string
            var canonicalString = $"{httpVerb}\n{contentMd5}\n{contentType}\n{timestamp}\n{requestPath}";

            // Compute HMAC-SHA256
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(partner.ApiSecret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(canonicalString));
            var computedSignature = Convert.ToBase64String(hash);

            if (computedSignature != receivedSignature)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid signature");
                return;
            }

            // Passed authentication
            await _next(context);
        }
    }

    // Extension method to add middleware
    public static class TruIDAuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseTruIDAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TruIDAuthMiddleware>();
        }
    }
}
