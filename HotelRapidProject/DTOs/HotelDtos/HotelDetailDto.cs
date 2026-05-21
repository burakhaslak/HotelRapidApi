namespace HotelRapidProject.DTOs.HotelDtos
{
    public class HotelDetailDto
    {
        public string hotel_name { get; set; }
        public string address { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public double review_score { get; set; }
        public string review_score_word { get; set; }
        public int review_nr { get; set; }
        public int propertyClass { get; set; }

        // Giriş - Çıkış saatleri için
        public CheckInOutInfo checkin { get; set; }
        public CheckInOutInfo checkout { get; set; }

        // Öne çıkan özellikler (WiFi, Havuz vb.)
        public List<PropertyHighlight> property_highlight_strip { get; set; }

        // Fiyatlandırma detayları
        public CompositePrice composite_price_breakdown { get; set; }
        public FacilitiesBlock facilities_block { get; set; }
    }

    public class CheckInOutInfo { public string fromTime { get; set; } public string untilTime { get; set; } }
    public class PropertyHighlight { public string name { get; set; } public string icon { get; set; } }
    public class CompositePrice { public PriceItem all_inclusive_amount { get; set; } public PriceItem gross_amount_per_night { get; set; } }
    public class PriceItem { public string currency { get; set; } public double value { get; set; } }
    public class FacilitiesBlock { public List<Facility> facilities { get; set; } }
    public class Facility { public string name { get; set; } public string icon { get; set; } }
}
