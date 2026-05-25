namespace SimpleMediator.Domain.Models;

public class Order
{
    public int Id { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
