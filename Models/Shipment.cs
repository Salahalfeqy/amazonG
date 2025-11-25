using System;
using System.Collections.Generic;

namespace amazonG.Models;

public partial class Shipment
{
    public int ShipmentId { get; set; }

    public DateTime ShipmentDate { get; set; }

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public int? CustomerId { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Order> Order { get; set; } = new List<Order>();
}
