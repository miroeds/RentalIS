namespace RentalIS.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } // Связь с категорией
        public decimal PricePerDay { get; set; }
        public decimal Deposit { get; set; }
        public string Status { get; set; }
    }
}