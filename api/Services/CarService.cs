using api.Models;
using api.Repositories;
using System.Net.Http.Json;
using api.Repositories.Interfaces;
using System.Text.Json;

namespace api.Services
{
    public class CarService
    {
        private readonly ICarRepository _carRepository;
        private readonly HttpClient _httpClient;

        public CarService(ICarRepository carRepository, HttpClient httpClient)
        {
            _carRepository = carRepository;
            _httpClient = httpClient;
        }

        private async Task<Car> GetCarModelAndMake(string licensePlate)
        {
            try
            {
                string apiUrl = $"https://www.nummerplade.net/api/v1/koeretoej/{licensePlate}";

                _httpClient.DefaultRequestHeaders.Add("X-Api-Noegle", "4cb864db4b5859ee92847576979b3d39a781fba6");

                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        var root = doc.RootElement;

                        if (root.GetProperty("ok").GetBoolean() && root.TryGetProperty("koeretoj", out var koeretoj))
                        {
                            if (koeretoj.TryGetProperty("maerke", out var maerke) && root.TryGetProperty("model", out var model)) 
                            {
                                Car car = new Car { Model = model.GetString(), Make = maerke.GetString() };
                                return car;
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error fetching Car Model: {ex.Message}");
            }
            return null;
        }
    }
}
