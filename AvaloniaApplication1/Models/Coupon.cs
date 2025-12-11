using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Coupon
{
    public int Id { get; set; }

    public DateOnly DataOrderCoupon { get; set; }

    public string CompositionOrderCoupon { get; set; } = null!;

    public float AmountCoupon { get; set; }

    public int CodeCoupon { get; set; }

    public string AddresCoupon { get; set; } = null!;

    public virtual ICollection<Customer> IdCustomers { get; set; } = new List<Customer>();

    public virtual ICollection<Product> IdProducts { get; set; } = new List<Product>();
}
