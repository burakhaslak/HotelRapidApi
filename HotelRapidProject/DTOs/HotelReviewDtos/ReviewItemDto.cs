namespace HotelRapidProject.DTOs.HotelReviewDtos
{
    public class ReviewItemDto
    {
        public string title { get; set; }
        public string date { get; set; }
        public double average_score { get; set; }
        public string pros { get; set; }
        public string cons { get; set; }
        public ReviewAuthorDto author { get; set; }
    }
}
