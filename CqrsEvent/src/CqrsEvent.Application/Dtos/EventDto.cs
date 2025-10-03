namespace CqrsEvent.Application.Dtos;

public class EventDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string Venue { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Organizer { get; set; }
    public double TicketPrice { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
}
