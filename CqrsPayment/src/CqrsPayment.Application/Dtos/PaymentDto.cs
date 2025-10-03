namespace CqrsPayment.Application.Dtos;

public class PaymentDto
{
    public int PaymentId { get; set; }
    public DateTime Date { get; set; }
    public double Amount { get; set; }
    public string Method { get; set; }
    public string Status { get; set; }
    public string Currency { get; set; }
    public string TransactionId { get; set; }
    public int CustomerId { get; set; }
    public int InvoiceId { get; set; }
    public string Notes { get; set; }
}
