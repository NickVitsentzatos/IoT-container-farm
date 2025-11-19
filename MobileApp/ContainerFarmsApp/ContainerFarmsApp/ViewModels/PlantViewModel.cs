using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using ContainerFarmsApp.Models;
using ContainerFarmsApp.Repos;
using ContainerFarmsApp.Utilities;
using ContainerFarmsApp.Views;
using Xamarin.Forms;

namespace ContainerFarmsApp.ViewModels
{
    public class PlantViewModel : ViewModel, ISubsystemViewModel
    {
        private bool _populatedData;
        private readonly PlantSubsystem _system;

        public string FanStateText => Fan ? "On" : "Off";
        public string LightStateText => Lights ? "On" : "Off";

        public ICommand DataClickCommand { get; set; }

        #region Properties

        public float Temperature
        {
            get => _system.Temperature;
            set
            {
                if (_system.Temperature == value)
                    return;

                _system.Temperature = value;
                OnPropertyChanged();
            }
        }

        public float Humidity
        {
            get => _system.Humidity;
            set
            {
                if (_system.Humidity == value)
                    return;

                _system.Humidity = value;
                OnPropertyChanged();
            }
        }

        public float WaterLevel
        {
            get => _system.WaterLevel;
            set
            {
                if (_system.WaterLevel == value)
                    return;

                _system.WaterLevel = value;
                OnPropertyChanged();
            }
        }

        public float Moisture
        {
            get => _system.Moisture;
            set
            {
                if (_system.Moisture == value)
                    return;

                _system.Moisture = value;
                 OnPropertyChanged();
            }
        }

        public bool Lights
        {
            get => _system.Lights;
            set
            {
                if (_system.Lights == value)
                    return;

                _system.Lights = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LightStateText));
            }
        }

        public bool Fan
        {
            get => _system.Fan;
            set
            {
                if (_system.Fan == value)
                    return;

                _system.Fan = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FanStateText));
            }
        }

        #endregion

        public PlantViewModel(PlantSubsystem system)
        {
            _system = system;
            DataClickCommand = new Command<string>(NavigateToDataPage);

            StartDataPopulation();
        }

        /// <summary>
        /// Starts receiving data from the hub and populating this view model with that data.
        /// </summary>
        private async void StartDataPopulation()
        {
            if (_populatedData)
                return;

            _populatedData = true;
            var container = App.MainViewModel.SelectedContainer;
            await ContainersRepo.ReceiveMessagesFromDeviceAsync(this, container.ConnectionString, container.HubName, container.PartitionId);
        }

        /// <summary>
        /// Navigate to the subsystem data page and provide the
        /// appropriate data to represent.
        /// </summary>
        /// <param name="subsystemData">The name of the data to represent.</param>
        private async void NavigateToDataPage(string subsystemData)
        {
            List<float> data = new();

            switch (subsystemData)
            {
                case "Temperature":
                    data.AddRange(ContainersRepo.PlantDataHistory.Select(plantSubsystem => plantSubsystem.Temperature));
                    break;
                case "Humidity":
                    data.AddRange(ContainersRepo.PlantDataHistory.Select(plantSubsystem => plantSubsystem.Humidity));
                    break;
                case "Water Level":
                    data.AddRange(ContainersRepo.PlantDataHistory.Select(plantSubsystem => plantSubsystem.WaterLevel));
                    break;
                case "Moisture":
                    data.AddRange(ContainersRepo.PlantDataHistory.Select(plantSubsystem => plantSubsystem.Moisture));
                    break;
                default:
                    await Globals.MessageService.ShowAlert("There was an error parsing data.");
                    return;
            }

            await Navigation.PushAsync(new SubsystemDataPage(data, subsystemData));
        }
    }
}
