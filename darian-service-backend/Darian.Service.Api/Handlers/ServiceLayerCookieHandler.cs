using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Darian.Service.Domain.Settings;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Darian.Service.Api.Handlers;

public partial class ServiceLayerCookieHandler(IOptions<SapUser> options) : DelegatingHandler
{
    private string? _cookies;
    private readonly SapUser _options = options.Value;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // If session cookies are not available, login to get them.
        if (string.IsNullOrWhiteSpace(_cookies))
        {
            var loginRequest = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUri}Login");

            var loginPayload = new
            {
                _options.CompanyDB,
                _options.UserName,
                _options.Password,
                _options.Language
            };

            loginRequest.Content = new StringContent(JsonConvert.SerializeObject(loginPayload), Encoding.UTF8, "application/json");

            var loginResponse = await base.SendAsync(loginRequest, cancellationToken);
            if (!loginResponse.IsSuccessStatusCode)
                return loginResponse;

            if (loginResponse.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
            {
                var combinedCookies = string.Join("; ", setCookieHeaders);
                var sessionMatch = SessionIdRegex().Match(combinedCookies);
                var routeidMatch = RouteIdRegex().Match(combinedCookies);

                if (sessionMatch.Success && routeidMatch.Success)
                {
                    var b1Session = sessionMatch.Groups[1].Value;
                    var routeid = routeidMatch.Groups[1].Value;
                    _cookies = $"B1SESSION={b1Session}; ROUTEID={routeid}";
                    //Console.WriteLine($"Logged in to SAP B1. Session: {_cookies}");
                }
            }
        }

        // Apply cookies to request.
        if (request.Headers.Contains("Cookie"))
            request.Headers.Remove("Cookie");

        if (!string.IsNullOrWhiteSpace(_cookies))
            request.Headers.Add("Cookie", _cookies);

        var response = await base.SendAsync(request, cancellationToken);

        // Handle unauthorized response and retry once
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        _cookies = null;
        return await SendAsync(request, cancellationToken);
    }

    [GeneratedRegex("B1SESSION=([^;]+)")]
    private static partial Regex SessionIdRegex();

    [GeneratedRegex("ROUTEID=([^;]+)")]
    private static partial Regex RouteIdRegex();
}