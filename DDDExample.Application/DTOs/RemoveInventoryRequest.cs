namespace DDDExample.Application.DTOs
{
    public class RemoveInventoryRequest
    {
        public string ProductId { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
