namespace SimpleMediator.Infrastructure.DataAccess.Entities;

public class OrderEntity
{
    public int Id { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
