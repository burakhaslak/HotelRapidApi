using HotelRapidProject.DTOs.CryptoDtos;
using HotelRapidProject.DTOs.ExchangeDtos;
using HotelRapidProject.DTOs.FuelDtos;
using HotelRapidProject.DTOs.WeatherDtos;

namespace HotelRapidProject.Models
{
    public class DashboardViewModel
    {
        public ExchangeDataDto Usd { get; set; }
        public ExchangeDataDto Eur { get; set; }
        public ExchangeDataDto Gbp { get; set; }
        public ExchangeDataDto Rub { get; set; }


        public CryptoTickerDto Btc { get; set; }
        public CryptoTickerDto Eth { get; set; }
        public CryptoTickerDto Bnb { get; set; }
        public CryptoTickerDto Sol { get; set; }

        public FuelItemDto TurkeyFuel { get; set; }

        public WeatherRootDto IstanbulWeather { get; set; }
    }
}
