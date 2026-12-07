using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Visitor
{
    public int VisitorsId { get; set; }

    public int ResidentId { get; set; }

    public string VisitorsName { get; set; } = null!;

    public string? Relationship { get; set; }

    public string? PhoneNumber { get; set; }

    public DateOnly VisitDate { get; set; }

    public TimeOnly CheckInTime { get; set; }

    public TimeOnly CheckOutTime { get; set; }

    public string? Purpose { get; set; }

    public virtual Resident Resident { get; set; } = null!;
}
