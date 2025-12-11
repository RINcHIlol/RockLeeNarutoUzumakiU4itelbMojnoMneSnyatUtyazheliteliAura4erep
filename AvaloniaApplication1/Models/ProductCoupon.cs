using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class ProductCoupon
{
    public int IdProduct { get; set; }

    public int IdCoupon { get; set; }

    public virtual Coupon IdCouponNavigation { get; set; } = null!;

    public virtual Product IdProductNavigation { get; set; } = null!;
}
