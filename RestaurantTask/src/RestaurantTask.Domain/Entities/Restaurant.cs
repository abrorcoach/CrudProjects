namespace RestaurantTask.Domain.Entities;

public class Restaurant
{
    public int Id { get; set; }           
    public string Name { get; set; }      
    public string Address { get; set; }   
    public string City { get; set; }      
    public string Cuisine { get; set; }   
    public double Rating { get; set; }    
    public string Phone { get; set; }     
    public string Email { get; set; }     
    public string OpeningHours { get; set; } 
    public string MenuItems { get; set; }    
    public string Owner { get; set; }        
}
