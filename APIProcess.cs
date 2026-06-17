using SoftwareEngineering_v1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;


namespace SoftwareEngineering_v1
{

    public class APIProcess
    {
        private static readonly HttpClient _httpClient = new();

         

        static APIProcess()
        {
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("SolarTracker", "1.0"));
        }

        public async Task<Coordinates_Class> CoordinatesFromAPI(string userAdress)
        {
            //Parse the adress into an URL for the nominatim API
            string query = Uri.EscapeDataString($"{userAdress}");
            string url = $"https://nominatim.openstreetmap.org/search?q={query}&format=json&limit=1";

            //Send nominatim API request and ensure that the response is valid. If not throw an error
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            //
            string json = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            //If Json is empty, throw exception
            if (root.GetArrayLength() == 0)
            {
                MessageBox.Show("You've reached Null Island. Please check your address!");
                return new Coordinates_Class(0, 0);
            }


            //throw new Exception($"Adresse nicht gefunden: {userAdress.getStreet()} {userAdress.getHousnr()}, {userAdress.getCity()}");

            //Return the Coordinates
            JsonElement first = root[0];
            return new Coordinates_Class
            (
                double.Parse(first.GetProperty("lon").GetString()!, System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(first.GetProperty("lat").GetString()!, System.Globalization.CultureInfo.InvariantCulture)
            );
        }

        public async Task<WeatherHistory> WeatherHistoryFromAPI(Coordinates_Class userCoordinates)
        {

            //Get the sunshine hours for the last year (2025)
            int year = DateTime.Now.Year - 1;
            string startDate = $"{year}-01-01";
            string endDate = $"{year}-12-31";

            //Combine the Url for the OpenMeteoAPI
            string url = $"https://archive-api.open-meteo.com/v1/archive" +
                         $"?latitude={userCoordinates.getLatitude().ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                         $"&longitude={userCoordinates.getLongitude().ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                         $"&start_date={startDate}&end_date={endDate}" +
                         $"&daily=sunshine_duration";

            //Send the OpenMeteo API Request and ensure its validity.
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            //The HTTP response is read as string, parsed as a json and from the json we extract the json element daily which contains our sunshine duration.
            string json = await response.Content.ReadAsStringAsync();

            //FOR DEBUG ONLY: Write the json file physically onto the system to inspect it.
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement daily = doc.RootElement.GetProperty("daily");

            return new WeatherHistory
            {
                //return the recorded time and sunshine duration in hours
                Time = daily.GetProperty("time").EnumerateArray()
                            .Select(e => e.GetString()!)
                            .ToList(),
                SunshineDurationHours = daily.GetProperty("sunshine_duration").EnumerateArray()
                            .Select(e => e.ValueKind == JsonValueKind.Null ? 0.0 : e.GetDouble() / 3600.0)
                            .ToList()
            };
        }
    }
}
