namespace Orders.Application.DTOs.Requests;

public class AddItemToCartRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public Dictionary<string, string> Variants { get; set; }
}