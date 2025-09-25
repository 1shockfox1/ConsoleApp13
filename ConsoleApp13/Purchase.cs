using System;
using System.Collections.Generic;

namespace ConsoleApp13;

public partial class Purchase
{
    public int CodeBook { get; set; }

    public DateTime DateOrder { get; set; }

    public int CodeDelivery { get; set; }

    public bool TypePurchase { get; set; }

    public decimal Cost { get; set; }

    public int? Amount { get; set; }

    public int CodePurchase { get; set; }

    public virtual Delivery CodeDeliveryNavigation { get; set; } = null!;
}
