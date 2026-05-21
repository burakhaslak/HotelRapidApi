namespace HotelRapidProject.DTOs.WeatherDtos
{
    public class WeatherRootDto
    {
        public string name { get; set; } // Şehir Adı (Istanbul)
        public WeatherMainDto main { get; set; }
        public List<WeatherDetailDto> weather { get; set; }
    }
}
