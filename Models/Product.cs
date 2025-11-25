using System;
using System.Collections.Generic;

namespace amazonG.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int? CategoryId { get; set; }

    public int? SupplierId { get; set; }

    public DateOnly EntryDate { get; set; }

    public string? Review { get; set; }

    public virtual ICollection<Cart> Cart { get; set; } = new List<Cart>();

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderItem> OrderItem { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductPhotos> ProductPhotos { get; set; } = new List<ProductPhotos>();

    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<Wishlist> Wishlist { get; set; } = new List<Wishlist>();
}
