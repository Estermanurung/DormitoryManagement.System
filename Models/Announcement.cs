using System;
using System.Collections.Generic;

namespace FP_DormitoryManagement.System.Models;

public partial class Announcement
{
    public int AnnouncementsId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime? PublishDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? Status { get; set; }
}
