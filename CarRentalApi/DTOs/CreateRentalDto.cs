namespace CarRentalApi.DTOs
{
    public class CreateRentalDto
    {
        public int CarId { get; set; }
        public string ClientName { get; set; }
        public int RentDays { get; set; }
    }
}
