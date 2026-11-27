using System;

namespace RentalIS.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public Contract Contract { get; set; } // Связь с договором
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }
}