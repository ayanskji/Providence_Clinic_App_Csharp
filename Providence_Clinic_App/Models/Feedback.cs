using System;
using System.Collections.Generic;

namespace Providence_Clinic_App.Models;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public string? UserName { get; set; }

    public string? ClinicName { get; set; }

    public int? Rating { get; set; }

    public string? Comments { get; set; }

    public DateTime? SubmittedAt { get; set; }
}
