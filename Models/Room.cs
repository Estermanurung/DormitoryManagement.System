using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Room
{
    public int RoomId { get; set; }

    public string RoomNumber { get; set; } = null!;

    public int RoomTypeId { get; set; }

    public int Floor { get; set; }

    public string? Status { get; set; }

    public virtual Roomtype RoomType { get; set; } = null!;

    public virtual ICollection<Roomassignment> Roomassignments { get; set; } = new List<Roomassignment>();
}
