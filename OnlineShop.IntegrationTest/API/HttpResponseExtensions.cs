using System.Net;
using System.Net.Http.Json;

namespace OnlieShop.IntegrationTest.API;

public static class HttpResponseExtensions
{
    public static async Task ThrowIfBadRequestAsync(this HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorDetails = await response.Content.ReadAsStringAsync();
            throw new Exception($"API вернул BadRequest (400). Ошибка от сервера: {errorDetails}");
        }
    }
    public static Task<HttpResponseMessage> DeleteAsJsonAsync<T>(this HttpClient client, string requestUri, T value)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, requestUri)
        {
            Content = JsonContent.Create(value)
        };

        return client.SendAsync(request);
    }
}