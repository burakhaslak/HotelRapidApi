namespace HotelRapidProject.DTOs.ExchangeDtos
{
    public class ExchangeDataDto
    {
        public string from_symbol { get; set; }
        public string to_symbol { get; set; }
        public double exchange_rate { get; set; }
        public double previous_close { get; set; }
        public string last_update_utc { get; set; }
    }
}
