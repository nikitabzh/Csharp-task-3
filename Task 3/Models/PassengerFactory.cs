using System;
using System.Linq;
using System.Reflection;

namespace Task3App.Models
{
    public static class PassengerFactory
    {
        private static readonly Type[] PassengerTypes;
        private static readonly Random Rnd = new Random();

        static PassengerFactory()
        {
            PassengerTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => typeof(IPassenger).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToArray();
        }

        public static IPassenger CreateRandomPassenger(string id)
        {
            var type = PassengerTypes[Rnd.Next(PassengerTypes.Length)];
            return (IPassenger)Activator.CreateInstance(type, id);
        }
    }
}