using System;
using System.Collections.Generic;

namespace amazonG.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public virtual ICollection<Product> Product { get; set; } = new List<Product>();
}
