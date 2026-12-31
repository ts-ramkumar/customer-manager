namespace CustomerManager.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
    public DateOnly JoinDate { get; set; }
}