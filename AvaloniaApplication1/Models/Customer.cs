using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string NameCustomer { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Login { get; set; } = null!;

    public virtual ICollection<Coupon> IdCoupons { get; set; } = new List<Coupon>();
}
