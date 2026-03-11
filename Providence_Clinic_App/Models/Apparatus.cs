using System;
using System.Collections.Generic;

namespace Providence_Clinic_App.Models;

public partial class Apparatus
{
    public int AppId { get; set; }

    public string? AppCode { get; set; }

    public string? Name { get; set; }

    public string? Status { get; set; }
}
