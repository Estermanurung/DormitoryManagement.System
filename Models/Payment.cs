using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int ResidentId { get; set; }

    public int PaymentTypeId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string? PaymentStatus { get; set; }

    public string? Description { get; set; }

    public virtual Paymenttype PaymentType { get; set; } = null!;

    public virtual Resident Resident { get; set; } = null!;
}
