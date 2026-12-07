using System;

namespace FP_DormitoryManagement.System.Models;

public partial class Complaint
{
    public int ComplaintId { get; set; }

    public int ResidentId { get; set; }

    public string ComplaintTitle { get; set; } = null!;

    public string ComplaintDescription { get; set; } = null!;

    public DateTime? ComplaintDate { get; set; }

    public string? Status { get; set; }

    public string? AdminResponse { get; set; }

    public virtual Resident Resident { get; set; } = null!;
}