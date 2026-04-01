namespace CarRentalApi.DTOs
{
    public class CreateCarDto
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal DailyPrice { get; set; }

    }
}
