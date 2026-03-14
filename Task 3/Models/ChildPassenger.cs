namespace Task3App.Models
{
    public class ChildPassenger : IPassenger
    {
        public string TypeName => "Ребенок";
        public string Id { get; }

        public ChildPassenger(string id)
        {
            Id = id;
        }
    }
}