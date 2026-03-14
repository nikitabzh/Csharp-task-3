namespace Task3App.Models
{
    public class SeniorPassenger : IPassenger
    {
        public string TypeName => "Пенсионер";
        public string Id { get; }

        public SeniorPassenger(string id)
        {
            Id = id;
        }
    }
}