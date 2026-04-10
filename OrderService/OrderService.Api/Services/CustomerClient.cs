using System.Net;
//client used to call customer service
public class CustomerClient : ICustomerClient
{
    // Http client for API requests
    private readonly HttpClient _httpClient;

    public CustomerClient(HttpClient httpClient)
    {
        _httpClient = httpClient; //inject Httpclient
    }

    public async Task<bool> CustomerExistsAsync(int customerId)
    {  //customer Service for check id
        var response = await _httpClient.GetAsync(
            $"api/customers/{customerId}");
        //return true if customer exists
        return response.StatusCode == HttpStatusCode.OK;
    }
}
