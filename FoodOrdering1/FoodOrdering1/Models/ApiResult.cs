namespace FoodOrdering1.Models
{
    public class ApiResult<T>
    {
        public string Status { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }
    }
}
