using System;
using System.Collections.Generic;

namespace amazonG.Models;

public partial class ProductPhotos
{
    public int PhotoId { get; set; }

    public int? ProductId { get; set; }

    public string PhotoUrl { get; set; } = null!;

    public virtual Product? Product { get; set; }
}
