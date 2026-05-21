using HotelRapidProject.DTOs.DestinationDtos;
using HotelRapidProject.DTOs.HotelDtos;
using HotelRapidProject.DTOs.HotelReviewDtos;
using HotelRapidProject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HotelRapidProject.Controllers
{
    public class HotelController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiKey = "YOUR API KEY";
        private const string ApiHost = "booking-com15.p.rapidapi.com";

        public HotelController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(string cityName, string checkIn, string checkOut, int adults, int children, int rooms)
        {
            if (string.IsNullOrEmpty(cityName))
            {
                return View(new List<HotelItem>());
            }

            var client = _httpClientFactory.CreateClient();

            string destinationId = await GetDestinationIdAsync(client, cityName);

            if (!string.IsNullOrEmpty(destinationId))
            {
                var hotels = await GetHotelsAsync(client, destinationId, checkIn, checkOut, adults, children, rooms);
                if (hotels != null && hotels.Any())
                {
                    ViewBag.CheckIn = checkIn;
                    ViewBag.CheckOut = checkOut;
                    ViewBag.Adults = adults;
                    ViewBag.Children = children;
                    ViewBag.Rooms = rooms;

                    return View(hotels);
                }
            }

            return View(new List<HotelItem>());
        }


        private async Task<string> GetDestinationIdAsync(HttpClient client, string cityName)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://{ApiHost}/api/v1/hotels/searchDestination?query={cityName}"),
                Headers =
                {
                    { "x-rapidapi-key", ApiKey },
                    { "x-rapidapi-host", ApiHost }
                }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(body);

            if (result != null && result.data != null && result.data.Count > 0)
            {
                return result.data[0].dest_id;
            }

            return null;
        }

        private async Task<List<HotelItem>> GetHotelsAsync(HttpClient client, string destId, string checkIn, string checkOut, int adults, int children, int rooms) 
        {
            string childrenAgeParam = children > 0 ? string.Join(",", Enumerable.Repeat("7", children)) : "";

            string searchUrl = $"https://{ApiHost}/api/v1/hotels/searchHotels?dest_id={destId}&search_type=city&arrival_date={checkIn}&departure_date={checkOut}&adults={adults}&room_qty={rooms}&currency_code=USD";

            if (children > 0) searchUrl += $"&children_ages={childrenAgeParam}";

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://{ApiHost}/api/v1/hotels/searchHotels?dest_id={destId}&search_type=city&arrival_date={checkIn}&departure_date={checkOut}&adults={adults}&children_number={children}&room_qty={rooms}&currency_code=USD"),
                Headers =
        {
            { "x-rapidapi-key", ApiKey },
            { "x-rapidapi-host", ApiHost }
        }
            };

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync();
            var hotelResult = JsonConvert.DeserializeObject<HotelListDto>(body);

            if (hotelResult != null && hotelResult.data != null && hotelResult.data.hotels != null)
            {
                return hotelResult.data.hotels.Take(20).ToList();
            }

            return null;
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id, string checkIn, string checkOut, int adults, int children, int rooms, double score, string scoreWord)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            var client = _httpClientFactory.CreateClient();

            var viewModel = new HotelDetailViewModel
            {
                CheckIn = checkIn,
                CheckOut = checkOut,
                Adults = adults,
                Children = children,
                Rooms =rooms,
                Score = score,
                ScoreWord = scoreWord
            };

            try
            {
                string childrenAgeParam = children > 0 ? string.Join(",", Enumerable.Repeat("7", children)) : "";
                string detailUrl = $"https://booking-com15.p.rapidapi.com/api/v1/hotels/getHotelDetails?hotel_id={id}&arrival_date={checkIn}&departure_date={checkOut}&adults={adults}&room_qty={rooms}";

                if (children > 0) detailUrl += $"&children_age={childrenAgeParam}";

                var detailRequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri(detailUrl),
                    Headers = { { "x-rapidapi-key", ApiKey }, { "x-rapidapi-host", ApiHost } }
                };

                using (var response = await client.SendAsync(detailRequest))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    // Kutuyu (RootDto) açıyoruz ve içindeki 'data'yı alıyoruz
                    var rootResult = JsonConvert.DeserializeObject<HotelDetailRootDto>(body);
                    viewModel.Details = rootResult?.data;
                }

                // 2. İSTEK: OTEL FOTOĞRAFLARI
                var photoRequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"https://booking-com15.p.rapidapi.com/api/v1/hotels/getHotelPhotos?hotel_id={id}"),
                    Headers = { { "x-rapidapi-key", ApiKey }, { "x-rapidapi-host", ApiHost } }
                };

                using (var response = await client.SendAsync(photoRequest))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    // Burada da Kutuyu (RootDto) açıyoruz
                    var photoResult = JsonConvert.DeserializeObject<HotelPhotoRootDto>(body);
                    // Eğer resim yoksa null düşmesin diye boş liste atıyoruz
                    viewModel.Photos = photoResult?.data ?? new List<HotelPhotoDto>();
                }
                //Description isteği
                var descRequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"https://booking-com15.p.rapidapi.com/api/v1/hotels/getDescriptionAndInfo?hotel_id={id}&languagecode=en-us"),
                    Headers = { { "x-rapidapi-key", ApiKey }, { "x-rapidapi-host", ApiHost } }
                };

                using (var response = await client.SendAsync(descRequest))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    var descResult = JsonConvert.DeserializeObject<HotelDescriptionRootDto>(body);

                    var mainDescription = descResult?.data?.FirstOrDefault(x => x.descriptiontype_id == 6)?.description;
                    viewModel.Description = mainDescription ?? "Description details are currently unavailable for this hotel.";
                }
                //Review için
                var reviewRequest = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"https://booking-com15.p.rapidapi.com/api/v1/hotels/getHotelReviews?hotel_id={id}&sort_option_id=sort_most_relevant&page_number=1&languagecode=en-us"),
                    Headers = { { "x-rapidapi-key", ApiKey }, { "x-rapidapi-host", ApiHost } }
                };

                using (var response = await client.SendAsync(reviewRequest))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    var reviewRoot = JsonConvert.DeserializeObject<HotelReviewRootDto>(body);

                    viewModel.Reviews = reviewRoot?.data?.result?.Take(5).ToList() ?? new List<ReviewItemDto>();
                }
            }
            catch (Exception)
            {
                // Bir hata olursa sessizce null atıyoruz, View tarafı "Kayıt Bulunamadı" ekranını gösteriyor.
                viewModel.Details = null;
            }

            return View(viewModel);
        }
    }
}
