using System.Collections.Generic;
using System.Linq;
using ContainerFarmsApp.Models;
using ContainerFarmsApp.Repos;
using System.Windows.Input;
using ContainerFarmsApp.Utilities;
using ContainerFarmsApp.Views;
using Xamarin.Forms;

namespace ContainerFarmsApp.ViewModels
{
    public class SecurityViewModel : ViewModel, ISubsystemViewModel
    {
        private bool _populatedData;
        private readonly SecuritySubsystem _system;
        private const string LOCK_DESIRED_PROPERTY = "lock";

        public ICommand LockStateCommand { get; }
        public ICommand DataClickCommand { get; set; }

        #region Properties

        public float Noise
        {
            get => _system.Noise;
            set
            {
                if (_system.Noise == value)
                    return;

                _system.Noise = value;
                OnPropertyChanged();
            }
        }

        public float Luminosity
        {
            get => _system.Luminosity;
            set
            {
                if (_system.Luminosity == value) 
                    return;

                _system.Luminosity = value;
                OnPropertyChanged();
            }
        }

        public bool Motion
        {
            get => _system.Motion;
            set
            {
                if (_system.Motion == value) 
                    return;

                _system.Motion = value;
                OnPropertyChanged();
            }
        }

        public bool Lock
        {
            get => _system.Lock;
            set
            {
                if (_system.Lock == value) 
                    return;

                _system.Lock = value;
                OnPropertyChanged();
            }
        }

        public bool Buzzer
        {
            get => _system.Buzzer;
            set
            {
                if (_system.Buzzer == value) 
                    return;

                _system.Buzzer = value;
                OnPropertyChanged();
            }
        }

        public bool Door
        {
            get => _system.Door;
            set
            {
                if (_system.Door == value) 
                    return;

                _system.Door = value;
                OnPropertyChanged();
            }
        }

        #endregion

        public SecurityViewModel(SecuritySubsystem system)
        {
            LockStateCommand = new Command(ChangeLockState);

            _system = system;
            DataClickCommand = new Command<string>(NavigateToDataPage);
            StartDataPopulation();
        }

        /// <summary>
        /// Changes the lock state.
        /// </summary>
        private async void ChangeLockState()
        {
            Lock = !Lock;
            await App.MainViewModel.UpdateDeviceTwinDesiredProperty(LOCK_DESIRED_PROPERTY, Lock.ToString().ToLower());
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
                case "Noise":
                    data.AddRange(ContainersRepo.SecurityDataHistory.Select(securitySubsystem => securitySubsystem.Noise));
                    break;
                case "Luminosity":
                    data.AddRange(ContainersRepo.SecurityDataHistory.Select(securitySubsystem => securitySubsystem.Luminosity));
                    break;
                default:
                    await Globals.MessageService.ShowAlert("There was an error parsing data.");
                    return;
            }

            await Navigation.PushAsync(new SubsystemDataPage(data, subsystemData));
        }
    }
}
