using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Roomtype
{
    public int RoomTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public int Capacity { get; set; }

    public decimal MonthlyPrice { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
