using System;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HIT.Common.Helpers
{
    public class GeoLocationService
    {
        private readonly HttpClient _http;

        public GeoLocationService(HttpClient http)
        {
            _http = http;
        }

        public async Task<(double Latitude, double Longitude)> GetLocationFromIp(string ip)
        {
            try
            {
                // ✅ Handle localhost cases (fallback to Google DNS IP for dev testing)
                if (string.IsNullOrWhiteSpace(ip) || ip == "::1" || ip == "127.0.0.1")
                {
                    ip = "8.8.8.8"; // Google public DNS, resolves to Mountain View, CA
                }

                var url = $"http://ip-api.com/json/{ip}";
                var response = await _http.GetFromJsonAsync<IpApiResponse>(url);

                if (response?.Status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return (response.Lat, response.Lon);
                }

                // fallback if lookup fails
                return (0, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GeoLocationService error: {ex.Message}");
                return (0, 0);
            }
        }
    }

    public class IpApiResponse
    {
        public string Status { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}
