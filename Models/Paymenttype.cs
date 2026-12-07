using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Paymenttype
{
    public int PaymentTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
