namespace CarRentalApi.DTOs
{
    public class RentalResponseDto
    {
        public int RentalId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string ClientName { get; set; }
        public int RentDays { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime RentDate { get; set; }
    }
}
