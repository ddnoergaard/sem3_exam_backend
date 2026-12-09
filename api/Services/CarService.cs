using api.Models;
using api.Models.DTO;
using api.Repositories.Interfaces;
using api.Services.Interfaces;
using System.Text.Json;

namespace api.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepo;
        private readonly HttpClient _httpClient;
        // Register HttpClient in Program.cs using AddHttpClient()
        private readonly IConfiguration _config;

        public CarService(ICarRepository carRepository, HttpClient httpClient, IConfiguration config)
        {
            _carRepo = carRepository;
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            return await _carRepo.GetAll();
        }

        public async Task<Car?> AddAsync(string licensePlate)
        {
            IEnumerable<Car> allSessions = await _carRepo.GetAllCarsByLicensePlate(licensePlate);

            Car? activeSession = HasActiveSession(allSessions);

            if (activeSession is not null)
            {
                await _carRepo.UpdateTimeDeparted(activeSession.Id, DateTime.UtcNow);
                activeSession.TimeDeparted = DateTime.UtcNow;
                return activeSession;
            }

            NummerpladeNETResponse? netResponse = await GetCarModelAndMake(licensePlate);

            if (netResponse is null) throw new ArgumentException("License plate does not exist");

            Car car = new Car
            {
                LicensePlate = licensePlate,
                TimeArrived = DateTime.UtcNow,
                Make = netResponse.Make,
                Model = netResponse.Model
            };

            return await _carRepo.Add(car);
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            return await _carRepo.GetById(id);
        }

        public async Task<Car?> UpdateTimeDepartedAsync(int id)
        {
            Car? carToUpdate = await _carRepo.GetById(id);
            if (carToUpdate is null) throw new ArgumentException("No car with that Id");

            return await _carRepo.UpdateTimeDeparted(id, DateTime.UtcNow);
        }

        public async Task<Car?> GetCarByLicensePlate(string licensePlate)
        {
            return await _carRepo.GetCarByLicensePlate(licensePlate);
        }

        private Car? HasActiveSession(IEnumerable<Car> list)
        {
            Car? activeSession = list.FirstOrDefault(c => c.TimeDeparted is null);
            return activeSession is null ? null : activeSession;
        }

        //AXEL
        private async Task<NummerpladeNETResponse> GetCarModelAndMake(string licensePlate)
        {
            string apiKey = _config.GetSection("API_KEYS")["NummerpladeNET"];
            try
            {
                string apiUrl = $"https://www.nummerplade.net/api/v1/koeretoej/{licensePlate}";

                _httpClient.DefaultRequestHeaders.Add("X-Api-Noegle", apiKey);

                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        var root = doc.RootElement;

                        if (root.GetProperty("ok").GetBoolean() && root.TryGetProperty("koeretoej", out var koeretoj))
                        {
                            if (koeretoj.TryGetProperty("maerke", out var maerke) && koeretoj.TryGetProperty("model", out var model))
                            {
                                NummerpladeNETResponse netResponse = new NummerpladeNETResponse { Model = model.GetString(), Make = maerke.GetString() };
                                return netResponse;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching Car Model: {ex.Message}");
            }
            return null;
        }

    }
}
