using System;

namespace RentalIS.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; } // Связь с клиентом
        public int ProductId { get; set; }
        public Product Product { get; set; } // Связь с товаром
        public int UserId { get; set; }
        public User User { get; set; } // Связь с сотрудником
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}