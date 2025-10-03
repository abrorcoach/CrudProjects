namespace CqrsInvoice.Application.Dtos;

public class InvoiceDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; }
    public DateTime DateIssued { get; set; }
    public DateTime DueDate { get; set; }
    public double TotalAmount { get; set; }
    public double PaidAmount { get; set; }
    public string Status { get; set; }
    public string CustomerName { get; set; }
    public string CustomerAddress { get; set; }
    public string Notes { get; set; }
    public double Tax { get; set; }
}
