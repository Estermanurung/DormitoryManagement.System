using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Roomassignment
{
    public int AssignmentId { get; set; }

    public int ResidentId { get; set; }

    public int RoomId { get; set; }

    public DateOnly CheckInDate { get; set; }

    public DateOnly? CheckOutDate { get; set; }

    public string? Status { get; set; }

    public virtual Resident Resident { get; set; } = null!;

    public virtual Room Room { get; set; } = null!;
}
