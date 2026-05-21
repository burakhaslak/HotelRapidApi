using HotelRapidProject.DTOs.HotelDtos;
using HotelRapidProject.DTOs.HotelReviewDtos;

namespace HotelRapidProject.Models
{
    public class HotelDetailViewModel
    {
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public double Score { get; set; }
        public string ScoreWord { get; set; }
        public string Description { get; set; }
        public int Rooms { get; set; }
        public HotelDetailDto Details { get; set; }
        public List<HotelPhotoDto> Photos { get; set; }
        public List<ReviewItemDto> Reviews { get; set; }

    }
}
