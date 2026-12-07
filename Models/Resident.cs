using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Resident
{
    public int ResidentId { get; set; }

    public string FullName { get; set; } = null!;

    public string StudentId { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public DateOnly JoinDate { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Roomassignment> Roomassignments { get; set; } = new List<Roomassignment>();

    public virtual ICollection<Visitor> Visitors { get; set; } = new List<Visitor>();
}
