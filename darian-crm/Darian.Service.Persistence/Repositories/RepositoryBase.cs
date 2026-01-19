using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Darian.Service.Domain.Settings;
using Darian.Service.Persistence.Repositories.Interface;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static System.Text.RegularExpressions.Regex;

namespace Darian.Service.Persistence.Repositories;

public class RepositoryBase(IHttpClientFactory factory) : IRepositoryBase
{
    private readonly HttpClient _httpClient = factory.CreateClient("sessionKey");
    private readonly HttpClient _hanaHttpClient = factory.CreateClient("hana");

    public async Task<TEntity?> GetAsync<TEntity>(string endpoint, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonConvert.DeserializeObject<Response<TEntity>>(responseContent)!;

        return result.Value!.FirstOrDefault();
    }

    public async Task<List<TEntity>> GetAllAsync<TEntity>(string endpoint, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(_httpClient.BaseAddress + endpoint, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonConvert.DeserializeObject<Response<TEntity>>(responseContent);

        return result!.Value ?? [];
    }

    public async Task<TEntity> PostAsync<TEntity>(TEntity entity, string endpoint, CancellationToken cancellationToken)
    {
        var content = CreateHttpContent(entity);
        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return JsonConvert.DeserializeObject<TEntity>(responseContent)!;

        throw new Exception(responseContent);
    }

    public async Task<bool> PostAsync(string payload, string endpoint, CancellationToken cancellationToken)
    {
        var content = CreateHttpContent(payload);
        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return true;

        throw new Exception(responseContent);
    }

    public async Task<string?> GetCurrencyRateAsync(string endpoint, string payload, CancellationToken cancellationToken)
    {
        var content = CreateHttpContent(payload);
        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return responseContent;

        throw new Exception(responseContent);
    }

    public async Task<TEntity> PatchAsync<TEntity>(TEntity entity, string endpoint, CancellationToken cancellationToken)
    {
        var content = CreateHttpContent(entity);
        var response = await _httpClient.PatchAsync(endpoint, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return JsonConvert.DeserializeObject<TEntity>(responseContent)!;

        throw new Exception(responseContent);
    }
    
    public async Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken)
    {
        var response = await _httpClient.DeleteAsync(endpoint, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(responseContent);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PatchAsync(string payload, string endpoint, CancellationToken cancellationToken)
    {
        var content = CreateHttpContent(payload);
        var response = await _httpClient.PatchAsync(endpoint, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return true;

        throw new Exception(responseContent);
    }


    public async Task<List<TEntity>> GetFromHanaAsync<TEntity>(string path, CancellationToken cancellationToken = default)
    {
        var response = await _hanaHttpClient.GetAsync(path, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return JsonConvert.DeserializeObject<Response<TEntity>>(responseContent)!.Value!;

        throw new Exception(responseContent);
    }

    public async Task<List<TEntity>> GetFromHanaWithoutPaginationAsync<TEntity>(string path, CancellationToken cancellationToken = default)
    {
        _hanaHttpClient.DefaultRequestHeaders.Add("Prefer", "odata.maxpagesize=1000");
        var response = await _hanaHttpClient.GetAsync(path, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
            return JsonConvert.DeserializeObject<Response<TEntity>>(responseContent)!.Value!;

        throw new Exception(responseContent);
    }

    public async Task<bool> SendBatchRequestAsync(string payload, CancellationToken cancellationToken = default)
    {
        var content = CreateHttpContent(payload);
        content.Headers.ContentType = new MediaTypeHeaderValue("multipart/mixed");
        content.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("boundary", "batch"));

        var response = await _httpClient.PostAsync("$batch", content, cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        HandleBatchError(responseContent);

        response.EnsureSuccessStatusCode();

        return response.IsSuccessStatusCode;
    }

    private static StringContent CreateHttpContent<TEntity>(TEntity entity) =>
        new(JsonConvert.SerializeObject(entity), Encoding.UTF8, "application/json");

    private static StringContent CreateHttpContent(string payload) =>
        new(payload, Encoding.UTF8, "application/json");

    private static void HandleBatchError(string responseBody)
    {
        if (!responseBody.Contains("HTTP/1.1 400 Bad Request"))
            return;

        // Extract Content-ID
        var contentIdMatch = Match(responseBody, @"Content-ID:\s*(\d+)");
        var contentId = contentIdMatch.Success ? contentIdMatch.Groups[1].Value : "Not Found";

        // Extract JSON using regex
        var match = Match(responseBody, @"\{[\s\S]*\}", RegexOptions.Singleline);

        if (match.Success)
        {
            var jsonError = match.Value; // Extracted JSON

            var errorResponse = JObject.Parse(jsonError);
            var errorMessage = errorResponse["error"]?["message"]?.ToString();
            var errorCode = errorResponse["error"]?["code"]?.ToString();

            Console.WriteLine($"Error Code: {errorCode}");
            Console.WriteLine($"Error Message: {errorMessage}");


            throw new Exception($"{errorMessage}. Line Id: {contentId}");
        }

        Console.WriteLine("No valid JSON found in response.");
    }
}