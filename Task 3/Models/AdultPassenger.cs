namespace Task3App.Models
{
    public class AdultPassenger : IPassenger
    {
        public string TypeName => "Взрослый";
        public string Id { get; }

        public AdultPassenger(string id)
        {
            Id = id;
        }
    }
}