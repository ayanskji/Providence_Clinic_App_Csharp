using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Providence_Clinic_App.Models
{
    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        
        public int MedicineId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; } 

        [ForeignKey("MedicineId")]
        public virtual Medicine? Medicine { get; set; } 

        public int Quantity { get; set; }

        public decimal PriceAtTimeOfOrder { get; set; }
    }
}