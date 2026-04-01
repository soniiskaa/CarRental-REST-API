namespace CarRentalApi.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int CarId { get; set; } 
        public string ClientName { get; set; }
        public int RentDays { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime RentDate { get; set; }
    }
}
