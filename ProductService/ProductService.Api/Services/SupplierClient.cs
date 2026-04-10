using System.Net;
// call supplier service
public class SupplierClient : ISupplierClient
{
    private readonly HttpClient _httpClient;// Http client for Api calls

    public SupplierClient(HttpClient httpClient)
    {
        _httpClient = httpClient;//inject Httpclient
    }

    public async Task<bool> SupplierExistsAsync(int supplierId)
    {
        //call supplier service
        var response = await _httpClient
            .GetAsync($"api/suppliers/{supplierId}");
        //return true if supplier exists
        return response.StatusCode == HttpStatusCode.OK;
    }
}