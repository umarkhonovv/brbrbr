using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Darian.Service.Domain.Settings;
using Microsoft.Extensions.Options;

namespace Darian.Service.Api.Handlers;

public partial class HanaCookieHandler(IOptions<HanaUser> hanaOptions) : DelegatingHandler
{
    private string? _cookies;
    private readonly HanaUser _hanaOptions = hanaOptions.Value;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Remove the existing "Cookie" header if it exists.
        if (request.Headers.Contains("Cookie"))
            request.Headers.Remove("Cookie");

        if (!string.IsNullOrWhiteSpace(_cookies))
        {
            // If cookies are available, add them to the request.
            request.Headers.Add("Cookie", _cookies);
            request.Headers.Authorization = null;
        }
        else
        {
            // If no cookies are available, set the Authorization header.
            var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_hanaOptions.UserName}:{_hanaOptions.Password}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);
        }

        // Send the request.
        var response = await base.SendAsync(request, cancellationToken);

        // Update cookies from the response if available.
        if (response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders) && string.IsNullOrWhiteSpace(_cookies))
        {
            var combinedCookies = string.Join("; ", setCookieHeaders);

            // Look for xsSecureId and sapxslb cookies.
            var xsMatch = XsRegex().Match(combinedCookies);
            var sapMatch = SapRegex().Match(combinedCookies);

            if (xsMatch.Success && sapMatch.Success)
            {
                var xsKey = xsMatch.Groups[1].Value;
                var xsValue = xsMatch.Groups[2].Value;
                var sapxslb = sapMatch.Groups[1].Value;
                _cookies = $"{xsKey}={xsValue}; sapxslb={sapxslb}";
#if DEBUG

                Console.WriteLine($"New cookies for XsEngine: {_cookies}");
#endif
            }
        }

        // This is to handle cases where the session might have expired.
        if (response.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrWhiteSpace(_cookies))
            return response;

        _cookies = null;
        response = await SendAsync(request, cancellationToken);

        return response;
    }

    [GeneratedRegex(@"(xsSecureId\w+)=([^;]+)")]
    private static partial Regex XsRegex();

    [GeneratedRegex(@"sapxslb=([^;]+)")]
    private static partial Regex SapRegex();
}