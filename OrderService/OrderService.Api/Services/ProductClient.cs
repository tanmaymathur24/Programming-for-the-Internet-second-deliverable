using System.Net;
//call product service
public class ProductClient : IProductClient
{
    private readonly HttpClient _httpClient; //Http client for API calls

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;//inject Httpclient
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        //Call product Service to check by id
        var response = await _httpClient
            .GetAsync($"api/products/{productId}");
        //return true if product exists
        return response.StatusCode == HttpStatusCode.OK;
    }
}