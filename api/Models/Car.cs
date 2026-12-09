namespace api.Models
{
    public class Car
    {
        // properties
        public int Id { get; set; }
        public string LicensePlate { get; set; }
        public DateTime TimeArrived { get; set; }
        public DateTime? TimeDeparted { get; set; }
        public string? Make { get; set; }
        public string? Model { get; set; }


        // ToString method
        public override string ToString()
        {
            return $"Car Id: {Id}, License Plate: {LicensePlate}, Make: {Make}, Model: {Model}, Time Arrived: {TimeArrived}, Time Departed: {TimeDeparted}";
        }
    }
}

