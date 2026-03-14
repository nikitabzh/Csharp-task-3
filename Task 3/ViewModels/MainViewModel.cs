using System.Collections.ObjectModel;
using System.Windows;
using Task3App.Commands;
using Task3App.Models;

namespace Task3App.ViewModels
{
    public class MainViewModel
    {
        private int _simCount;

        public ObservableCollection<SimulationManager> Simulations { get; }
        public RelayCommand AddSimulationCommand { get; }

        public MainViewModel()
        {
            Simulations = new ObservableCollection<SimulationManager>();
            AddSimulationCommand = new RelayCommand(_ => AddSimulation());
        }

        private void AddSimulation()
        {
            _simCount++;
            var bus = new Bus($"Маршрут {_simCount}", 15, 0.1, 5.0);
            var stop = new BusStop($"Остановка {_simCount}");
            var sim = new SimulationManager(bus, stop, 400.0, 700.0);
            
            Application.Current.Dispatcher.Invoke(() => Simulations.Add(sim));
            sim.Start();
        }
    }
}