namespace CqrsTicket.Application.Dtos;

public class TicketDto
{
    public int Id { get; set; }
    public string TicketNumber { get; set; }
    public int EventId { get; set; }
    public string SeatNumber { get; set; }
    public double Price { get; set; }
    public DateTime DateIssued { get; set; }
    public DateTime ValidUntil { get; set; }
    public string Status { get; set; }
    public string CustomerName { get; set; }
    public string Venue { get; set; }
    public string Barcode { get; set; }
}
