using System;
using System.Collections.Generic;

namespace amazonG.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public virtual ICollection<Cart> Cart { get; set; } = new List<Cart>();

    public virtual ICollection<Order> Order { get; set; } = new List<Order>();

    public virtual ICollection<Payment> Payment { get; set; } = new List<Payment>();

    public virtual ICollection<Shipment> Shipment { get; set; } = new List<Shipment>();

    public virtual ICollection<Wishlist> Wishlist { get; set; } = new List<Wishlist>();
}
