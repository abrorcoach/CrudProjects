namespace CqrsOrder.Application.Dtos;

public class OrderDto
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime Date { get; set; }
    public double TotalAmount { get; set; }
    public string Status { get; set; }
    public string PaymentMethod { get; set; }
    public string ShippingAddress { get; set; }
    public string BillingAddress { get; set; }
    public int ItemsCount { get; set; }
    public string Notes { get; set; }
}
