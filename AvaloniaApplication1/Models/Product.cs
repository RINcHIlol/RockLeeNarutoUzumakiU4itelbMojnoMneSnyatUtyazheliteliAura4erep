using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Product
{
    public int Id { get; set; }

    public string NameProduct { get; set; } = null!;

    public byte[]? ImageProduct { get; set; }

    public string DescriptionProduct { get; set; } = null!;

    public float CostProduct { get; set; }

    public virtual ICollection<Coupon> IdCoupons { get; set; } = new List<Coupon>();
}
