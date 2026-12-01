namespace InsecureStore.Models;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string ItemName { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
