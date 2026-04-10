using System.Net;
//client used to call Order Service
public class OrderClient : IOrderClient
{
    private readonly HttpClient _httpClient;// Http client for api calls

    public OrderClient(HttpClient httpClient)
    {
        _httpClient = httpClient;// inject Httpclient
    }

    public async Task<bool> OrderExistsAsync(int orderId)
    {
        // call order service to check if order exists
        var response = await _httpClient
            .GetAsync($"api/orders/{orderId}");
         // return true if order exists
        return response.StatusCode == HttpStatusCode.OK;
    }
}