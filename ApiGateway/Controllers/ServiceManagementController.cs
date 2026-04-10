using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [ApiController]

    // Base route for all endpoints in this controller
    [Route("manage")]
    public class ServiceManagementController : ControllerBase
    {
        // HttpClient instance used to call downstream services
        private readonly HttpClient _httpClient;

        public ServiceManagementController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get all orders
        [HttpGet("orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var response = await _httpClient.GetAsync("http://orderservice:8080/api/orders");
            var content = await response.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }

        // Get a specific order by ID
        [HttpGet("orders/{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var response = await _httpClient.GetAsync($"http://orderservice:8080/api/orders/{id}");
            var content = await response.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }

        // Create a new order
        // [HttpPost("orders")]
        // public async Task<IActionResult> CreateOrder([FromBody] object request)
        // {
        //     var response = await _httpClient.PostAsJsonAsync(
        //         "http://orderservice:8080/api/orders",
        //         request);

        //     var content = await response.Content.ReadAsStringAsync();

        //     return StatusCode((int)response.StatusCode, content);
        // }

        // Update an existing order
        // [HttpPut("orders/{id}")]
        // public async Task<IActionResult> UpdateOrder(int id, [FromBody] object request)
        // {
        //     var response = await _httpClient.PutAsJsonAsync(
        //         $"http://orderservice:8080/api/orders/{id}",
        //         request);

        //     var content = await response.Content.ReadAsStringAsync();

        //     return StatusCode((int)response.StatusCode, content);
        // }

        // Delete an order by ID
        // [HttpDelete("orders/{id}")]
        // public async Task<IActionResult> DeleteOrder(int id)
        // {
        //     var response = await _httpClient.DeleteAsync($"http://orderservice:8080/api/orders/{id}");
        //     var content = await response.Content.ReadAsStringAsync();

        //     return StatusCode((int)response.StatusCode, content);
        // }

        // Get all payments
        [HttpGet("payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            var response = await _httpClient.GetAsync("http://paymentservice:8080/api/payments");
            var content = await response.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }

        // Get a specific payment by ID
        [HttpGet("payments/{id}")]
        public async Task<IActionResult> GetPayment(int id)
        {
            var response = await _httpClient.GetAsync($"http://paymentservice:8080/api/payments/{id}");
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }

        // Update an existing payment
        // [HttpPut("payments/{id}")]
        // public async Task<IActionResult> UpdatePayment(int id, [FromBody] object request)
        // {
        //     var response = await _httpClient.PutAsJsonAsync(
        //         $"http://paymentservice:8080/api/payments/{id}",
        //         request);

        //     return Ok(await response.Content.ReadAsStringAsync());
        // }

        // Delete a payment by ID
        // [HttpDelete("payments/{id}")]
        // public async Task<IActionResult> DeletePayment(int id)
        // {
        //     var response = await _httpClient.DeleteAsync($"http://paymentservice:8080/api/payments/{id}");
        //     return Ok(await response.Content.ReadAsStringAsync());
        // }

        // Get all products
        [HttpGet("products")]
        public async Task<IActionResult> GetAllProducts()
        {
            var response = await _httpClient.GetAsync("http://productservice:8080/api/products");
            var content = await response.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }

        // Get a specific product by ID
        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var response = await _httpClient.GetAsync($"http://productservice:8080/api/products/{id}");
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }

        // Update an existing product
        // [HttpPut("products/{id}")]
        // public async Task<IActionResult> UpdateProduct(int id, [FromBody] object request)
        // {
        //     var response = await _httpClient.PutAsJsonAsync(
        //         $"http://productservice:8080/api/products/{id}",
        //         request);

        //     return Ok(await response.Content.ReadAsStringAsync());
        // }

        // Delete a product by ID
        // [HttpDelete("products/{id}")]
        // public async Task<IActionResult> DeleteProduct(int id)
        // {
        //     var response = await _httpClient.DeleteAsync($"http://productservice:8080/api/products/{id}");
        //     return Ok(await response.Content.ReadAsStringAsync());
        // }
    }
}