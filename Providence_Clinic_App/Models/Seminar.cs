using System;
using System.Collections.Generic;

namespace Providence_Clinic_App.Models;

public partial class Seminar
{
    public int SeminarId { get; set; }

    public string Title { get; set; } = null!;

    public string? Speaker { get; set; }

    public DateTime? SeminarDate { get; set; }

    public string? Venue { get; set; }

   
    public bool IsComputerized { get; set; } 
}
