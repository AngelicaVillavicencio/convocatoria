namespace DDDExample.Application.DTOs
{
    public class AddInventoryRequest
    {
        public string ProductId { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
