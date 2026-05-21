namespace HotelRapidProject.DTOs.HotelDtos
{
    public class Property
    {
        public int id { get; set; }
        public string name { get; set; } // Otel Adı
        public int propertyClass { get; set; } // Yıldız Sayısı
        public double reviewScore { get; set; } // Puan (Örn: 8.5)
        public string reviewScoreWord { get; set; } // Puan Kelimesi (Örn: Very Good)
        public int reviewCount { get; set; } // Değerlendirme Sayısı
        public List<string> photoUrls { get; set; } // Fotoğraflar listesi
        public PriceBreakdown priceBreakdown { get; set; } // Fiyat nesnesi
    }
}
