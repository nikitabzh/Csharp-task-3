using System;
using System.Collections.Generic;

namespace Task3App.Models
{
    public class Bus : BindableBase
    {
        private readonly int _maxCapacity;
        private readonly double _fullProbability;
        private readonly double _speed;
        private readonly Random _rnd;
        private readonly List<IPassenger> _passengers;
        private double _position;

        public event EventHandler ArrivedAtStop;
        public event EventHandler BusFull;

        public string RouteName { get; }
        public int CurrentPassengerCount => _passengers.Count;

        public double Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged();
            }
        }

        public Bus(string routeName, int maxCapacity, double fullProbability, double speed)
        {
            RouteName = routeName;
            _maxCapacity = maxCapacity;
            _fullProbability = fullProbability;
            _speed = speed;
            _rnd = new Random();
            _passengers = new List<IPassenger>();
            _position = 0;
        }

        public void Move()
        {
            Position += _speed;
        }

        public void ResetPosition()
        {
            Position = 0;
            _passengers.Clear();
            OnPropertyChanged(nameof(CurrentPassengerCount));
        }

        public void TriggerArrived()
        {
            ArrivedAtStop?.Invoke(this, EventArgs.Empty);
        }

        public bool TryBoard(IPassenger passenger)
        {
            if (_passengers.Count >= _maxCapacity || _rnd.NextDouble() < _fullProbability)
            {
                BusFull?.Invoke(this, EventArgs.Empty);
                return false;
            }

            _passengers.Add(passenger);
            OnPropertyChanged(nameof(CurrentPassengerCount));
            return true;
        }
    }
}