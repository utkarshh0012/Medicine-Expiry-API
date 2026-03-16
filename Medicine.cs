using System;

namespace MedicineAPI.Models
{
    public class Medicine
    {
        public int MedicineId { get; set; }

        public string MedicineName { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int Quantity { get; set; }
    }
}