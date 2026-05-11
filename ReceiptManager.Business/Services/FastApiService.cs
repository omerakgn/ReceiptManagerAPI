// ReceiptManager.Business/Services/FastApiService.cs
using Microsoft.Extensions.Configuration;

namespace ReceiptManager.Business.Services;

public class FastApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public FastApiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["FastApi:BaseUrl"]!;
    }

    public async Task<string> ExtractReceiptDataAsync(Stream imageStream, string fileName, string contentType)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageStream);

        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

        content.Add(streamContent, "file", fileName);

        var response = await _httpClient.PostAsync($"{_baseUrl}/extract", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"FastAPI hatası: {error}");
        }

        return await response.Content.ReadAsStringAsync();
    }
}