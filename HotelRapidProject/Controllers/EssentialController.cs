using HotelRapidProject.DTOs.CryptoDtos;
using HotelRapidProject.DTOs.ExchangeDtos;
using HotelRapidProject.DTOs.FuelDtos;
using HotelRapidProject.DTOs.WeatherDtos;
using HotelRapidProject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HotelRapidProject.Controllers
{
    public class EssentialController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiKey = "YOUR API KEY";
        private const string ApiHost = "real-time-finance-data.p.rapidapi.com";

        public EssentialController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            var allCryptos = await GetCryptoDataAsync(client);

            // 3 kuru eşzamanlı olarak çekip ViewModel'e dolduruyoruz
            var viewModel = new DashboardViewModel
            {
                Usd = await GetExchangeRateAsync(client, "USD"),
                Eur = await GetExchangeRateAsync(client, "EUR"),
                Gbp = await GetExchangeRateAsync(client, "GBP"),
                Rub = await GetExchangeRateAsync(client, "RUB"),

                Btc = allCryptos?.FirstOrDefault(x => x.symbol == "BTCUSDT"),
                Eth = allCryptos?.FirstOrDefault(x => x.symbol == "ETHUSDT"),
                Bnb = allCryptos?.FirstOrDefault(x => x.symbol == "BNBUSDT"),
                Sol = allCryptos?.FirstOrDefault(x => x.symbol == "SOLUSDT"),

                TurkeyFuel = await GetFuelDataAsync(client),
                IstanbulWeather = await GetWeatherDataAsync(client)
            };

            return View(viewModel);
        }

        private async Task<ExchangeDataDto> GetExchangeRateAsync(HttpClient client, string fromSymbol)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://{ApiHost}/currency-exchange-rate?from_symbol={fromSymbol}&to_symbol=TRY&language=en"),
                Headers =
                {
                    { "x-rapidapi-key", ApiKey },
                    { "x-rapidapi-host", ApiHost }
                }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ExchangeRootDto>(body);

            return result?.data;
        }

        private async Task<List<CryptoTickerDto>> GetCryptoDataAsync(HttpClient client)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://binance43.p.rapidapi.com/ticker/24hr"),
                Headers =
        {
            { "x-rapidapi-key", ApiKey },
            { "x-rapidapi-host", "binance43.p.rapidapi.com" }
        }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return new List<CryptoTickerDto>();

            var body = await response.Content.ReadAsStringAsync();
            // Gelen veri doğrudan bir Array olduğu için List'e deserialize ediyoruz
            return JsonConvert.DeserializeObject<List<CryptoTickerDto>>(body);
        }

        private async Task<FuelItemDto> GetFuelDataAsync(HttpClient client)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://gas-price.p.rapidapi.com/europeanCountries"),
                Headers =
        {
            // DİKKAT: Kendi RapidAPI anahtarını buraya koyduğundan emin ol
            { "x-rapidapi-key", ApiKey },
            { "x-rapidapi-host", "gas-price.p.rapidapi.com" }
        }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync();
            var fuelRoot = JsonConvert.DeserializeObject<FuelRootDto>(body);

            return fuelRoot?.result?.FirstOrDefault(x => x.country == "Turkey");
        }

        private async Task<WeatherRootDto> GetWeatherDataAsync(HttpClient client)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://open-weather13.p.rapidapi.com/city?city=istanbul&lang=EN"),
                Headers =
        {
            { "x-rapidapi-key", ApiKey },
            { "x-rapidapi-host", "open-weather13.p.rapidapi.com" }
        }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<WeatherRootDto>(body);
        }
    }
}
