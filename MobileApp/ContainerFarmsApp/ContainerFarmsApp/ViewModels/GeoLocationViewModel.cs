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
    /// <summary>
    /// The view model for the geo-location subsystem.
    /// </summary>
    public class GeoLocationViewModel : ViewModel, ISubsystemViewModel
    {
        private bool _populatedData;
        private readonly GeoLocationSubsystem _system;

        public ICommand DataClickCommand { get; set; }

        #region Properties

        public float Pitch
        {
            get => _system.Pitch;
            set
            {
                if (Pitch == value)
                    return;

                _system.Pitch = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Pitch));
            }
        }

        public float Roll
        {
            get => _system.Roll;
            set
            {
                if (Roll == value)
                    return;

                _system.Roll = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Roll));
            }
        }

        public bool BuzzerState
        {
            get => _system.BuzzerState;
            set
            {
                if (BuzzerState == value)
                    return;

                _system.BuzzerState = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BuzzerState));
            }
        }

        public float Latitude
        {
            get => _system.Latitude;
            set
            {
                if (Latitude == value)
                    return;

                _system.Latitude = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Latitude));
            }
        }

        public float Longitude
        {
            get => _system.Longitude;
            set
            {
                if (Longitude == value)
                    return;

                _system.Longitude = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Longitude));
            }
        }

        public float Vibration
        {
            get => _system.Vibration;
            set
            {
                if (Vibration == value)
                    return;

                _system.Vibration = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Vibration));
            }
        }

        #endregion

        public GeoLocationViewModel(GeoLocationSubsystem system)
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
            List<float> data1 = new();
            List<float> data2 = new();

            switch (subsystemData)
            {
                case "Vibration":
                    data1.AddRange(ContainersRepo.LocationDataHistory.Select(locationSubsystem => locationSubsystem.Vibration));
                    break;
                case "Angles":
                    data1.AddRange(ContainersRepo.LocationDataHistory.Select(locationSubsystem => locationSubsystem.Pitch));
                    data2.AddRange(ContainersRepo.LocationDataHistory.Select(locationSubsystem => locationSubsystem.Roll));
                    await App.MainViewModel.Navigation.PushAsync(new SubsystemDataPage(data1, data2, subsystemData)); // TODO Fix
                    return;
                default:
                    await Globals.MessageService.ShowAlert("There was an error parsing data.");
                    return;
            }

            await Navigation.PushAsync(new SubsystemDataPage(data1, subsystemData));
        }
    }
}
