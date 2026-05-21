# 🌍 TravelHub & Live Intelligence Dashboard

**TravelHub** is a modern hotel booking engine and real-time travel assistant developed using ASP.NET Core MVC. 
This application goes beyond merely fetching data; it is a fully-fledged system that blends data from multiple sources with custom business logic, ensuring data consistency and showcasing advanced architectural concepts.

## Key Features

### 1. Dynamic Hotel Booking Engine (Booking.com API)
* **Real-Time Search:** Instant hotel listings based on destination, dates, and the number of adults/children.
* **Smart Pricing:** Integrated `room_qty` and `children_ages` parameters to ensure 100% accurate price calculations tailored to exact room capacities and child requirements.
* **Currency Synchronization:** Implemented global `currency_code=USD` integration to eliminate exchange rate discrepancies between search results and detail pages.

### 2. Live Intelligence Dashboard
Brings together 4 global APIs onto a single screen to serve as a real-time assistant for travelers:
* **💱 Currency Rates (Real-Time Finance API):** Live exchange rates and daily percentage changes for USD, EUR, GBP, and RUB against the Turkish Lira (TRY).
* **⛽ Fuel Index (Cross-API Logic):** Fetches Euro-based gasoline, diesel, and LPG prices from a European Gas API and dynamically converts them to **live TRY prices** by multiplying them with the system's own real-time EUR exchange rate data.
* **🪙 Digital Assets (Binance API):** Real-time USDT prices and 24-hour changes for BTC, ETH, BNB, and SOL. Implemented `InvariantCulture` to prevent cultural localization bugs (e.g., comma vs. period decimal separator issues).
* **🌤️ Weather (OpenWeather API):** Live weather conditions and humidity for Istanbul. Automatically calculates and converts Fahrenheit data received from the API into Celsius (°C) in the background.

## Tech Stack

* **Backend:** C#, ASP.NET Core MVC, .NET 8
* **API Integration:** `IHttpClientFactory`, HttpClient, Newtonsoft.Json
* **Frontend:** HTML5, Tailwind CSS, Material Symbols
* **Data Providers:** RapidAPI (Booking.com, Real-Time Finance, Binance, Gas-Price, OpenWeather)
* **Architecture:** DTO (Data Transfer Object) Pattern, ViewModels

---
## 📸 Screenshots

<img width="1920" height="918" alt="homepage" src="https://github.com/user-attachments/assets/61d8c1b2-f539-4558-9b79-bb84740ae593" />
<img width="1908" height="918" alt="hotels1" src="https://github.com/user-attachments/assets/7f590edb-5e2f-41ee-9b6e-3bee7c5bf0c5" />
<img width="1903" height="916" alt="hotels2" src="https://github.com/user-attachments/assets/3feb8284-a38a-4335-b42d-7a504fd8ef0d" />
<img width="1904" height="919" alt="hotels3" src="https://github.com/user-attachments/assets/fb8f48c0-c42d-4007-a4ec-e8ec34553a72" />
<img width="1901" height="920" alt="hotels4" src="https://github.com/user-attachments/assets/76bb97d3-ad96-41af-bb78-a43e893de1d1" />
<img width="1903" height="918" alt="details1" src="https://github.com/user-attachments/assets/6a645afd-3336-48d8-98d0-db690cea2539" />
<img width="1906" height="916" alt="details2" src="https://github.com/user-attachments/assets/0a5bddbd-7f43-4ba1-90e5-90fdea87c67a" />
<img width="1903" height="922" alt="details3" src="https://github.com/user-attachments/assets/2b264590-3661-4845-8adb-ed051bfc7a92" />
<img width="1920" height="915" alt="detailsphotogallery" src="https://github.com/user-attachments/assets/8563cc6f-5594-47d5-829f-63a914826296" />
<img width="1908" height="696" alt="livedata1" src="https://github.com/user-attachments/assets/dd88ec41-4d54-4761-a7dc-c7830ea83660" />
<img width="1904" height="452" alt="livedata2" src="https://github.com/user-attachments/assets/2e94c714-09dc-4711-bf7c-5b28fbc3c2db" />



