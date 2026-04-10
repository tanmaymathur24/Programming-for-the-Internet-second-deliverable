namespace ApiGateway.Models
{
    public class DashboardUpdateRequest
    {
        public object? Order { get; set; }
        public object? Payment { get; set; }
        public object? Product { get; set; }
    }
}