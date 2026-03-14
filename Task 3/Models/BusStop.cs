using System.Collections.Concurrent;

namespace Task3App.Models
{
    public class BusStop : BindableBase
    {
        private readonly ConcurrentQueue<IPassenger> _queue;
        public string Name { get; }
        public int QueueCount => _queue.Count;
        public bool HasPassengers => !_queue.IsEmpty;

        public BusStop(string name)
        {
            Name = name;
            _queue = new ConcurrentQueue<IPassenger>();
        }

        public void Enqueue(IPassenger passenger)
        {
            _queue.Enqueue(passenger);
            OnPropertyChanged(nameof(QueueCount));
        }

        public IPassenger Dequeue()
        {
            if (_queue.TryDequeue(out var passenger))
            {
                OnPropertyChanged(nameof(QueueCount));
                return passenger;
            }
            return null;
        }
    }
}