using System;
using System.Collections.Generic;

namespace pos_application.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Tax { get; set; }
    public decimal SubTotal { get; set; }
    
    // Navigation property
    public List<OrderItem> OrderItems { get; set; } = new();
}
