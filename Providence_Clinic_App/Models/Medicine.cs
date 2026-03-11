using System;
using System.Collections.Generic;

namespace Providence_Clinic_App.Models;

public partial class Medicine
{
    public int MedId { get; set; }

    public string MedCode { get; set; } = null!;

    public string MedName { get; set; } = null!;

    public string? Category { get; set; }

    public int? StockQuantity { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal? Price { get; set; }
}
