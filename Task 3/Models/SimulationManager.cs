using System;
using System.Threading;
using System.Threading.Tasks;

namespace Task3App.Models
{
    public class SimulationManager : BindableBase
    {
        private readonly double _stopPosition;
        private readonly double _endPosition;
        private bool _isRunning;
        private bool _hasStoppedAtCurrentCycle;
        private string _status;
        private int _passengerIdCounter;

        public Bus Bus { get; }
        public BusStop Stop { get; }

        public string Status
        {
            get => _status;
            private set { _status = value; OnPropertyChanged(); }
        }

        public SimulationManager(Bus bus, BusStop stop, double stopPosition, double endPosition)
        {
            Bus = bus;
            Stop = stop;
            _stopPosition = stopPosition;
            _endPosition = endPosition;
            _status = "В пути";
            
            Bus.ArrivedAtStop += OnArrivedAtStop;
            Bus.BusFull += OnBusFull;
        }

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            Task.Run(RunSimulationLoop);
            Task.Run(RunPassengerSpawner);
        }

        private async Task RunSimulationLoop()
        {
            while (_isRunning)
            {
                // Логика остановки
                if (!_hasStoppedAtCurrentCycle && Bus.Position >= _stopPosition && Bus.Position < _stopPosition + 5)
                {
                    _hasStoppedAtCurrentCycle = true;
                    Bus.TriggerArrived();
                    await Task.Delay(2000);
                    Status = "В пути";
                }

                // Движение всегда активно
                Bus.Move();

                if (Bus.Position > _endPosition)
                {
                    Bus.ResetPosition();
                    _hasStoppedAtCurrentCycle = false;
                }

                await Task.Delay(50);
            }
        }

        private async Task RunPassengerSpawner()
        {
            while (_isRunning)
            {
                await Task.Delay(new Random().Next(1000, 3000));
                var passenger = PassengerFactory.CreateRandomPassenger($"P{++_passengerIdCounter}");
                Stop.Enqueue(passenger);
            }
        }

        private void OnArrivedAtStop(object sender, EventArgs e)
        {
            Status = "Посадка";
            while (Stop.HasPassengers)
            {
                var p = Stop.Dequeue();
                if (!Bus.TryBoard(p))
                {
                    Stop.Enqueue(p);
                    break;
                }
                Thread.Sleep(100);
            }
        }

        private void OnBusFull(object sender, EventArgs e)
        {
            // Статус меняем, но не прерываем работу (не делаем return)
            Status = "Автобус переполнен";
        }
    }
}