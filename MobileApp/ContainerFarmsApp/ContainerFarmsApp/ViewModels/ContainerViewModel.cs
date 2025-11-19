using ContainerFarmsApp.Models;

namespace ContainerFarmsApp.ViewModels
{
    /// <summary>
    /// The view model for containers.
    /// </summary>
    public class ContainerViewModel : ViewModel
    {
        private readonly Container _container;

        #region Properties

        public string Name
        {
            get => _container.Name;
            set
            {
                if (_container.Name == value)
                    return;

                _container.Name = value;
                OnPropertyChanged();
            }
        }

        public string ConnectionString
        {
            get => _container.ConnectionString;
            set
            {
                if (_container.ConnectionString == value)
                    return;

                _container.ConnectionString = value;
                OnPropertyChanged();
            }
        }

        public string IoTHubConnectionString
        {
            get => _container.IoTHubConnectionString;
            set
            {
                if (_container.IoTHubConnectionString == value)
                    return;

                _container.IoTHubConnectionString = value;
                OnPropertyChanged();
            }
        }

        public string HubName
        {
            get => _container.HubName;
            set
            {
                if (_container.HubName == value)
                    return;

                _container.HubName = value;
                OnPropertyChanged();
            }
        }

        public string DeviceTwinName
        {
            get => _container.DeviceTwinName;
            set
            {
                if (_container.DeviceTwinName == value)
                    return;

                _container.DeviceTwinName = value;
                OnPropertyChanged();
            }
        }

        public int TelemetryInterval
        {
            get => _container.TelemetryInterval;
            set
            {
                if (_container.TelemetryInterval == value)
                    return;

                _container.TelemetryInterval = value;
                OnPropertyChanged();
            }
        }

        public int PartitionId
        {
            get => _container.PartitionId;
            set
            {
                if (_container.PartitionId == value)
                    return;

                _container.PartitionId = value;
                OnPropertyChanged();
            }
        }

        public PlantSubsystem PlantSubsystem
        {
            get => _container.PlantSubsystem;
            set
            {
                if (_container.PlantSubsystem == value)
                    return;

                _container.PlantSubsystem = value;
                OnPropertyChanged();
            }
        }

        public SecuritySubsystem SecuritySubsystem
        {
            get => _container.SecuritySubsystem;
            set
            {
                if (_container.SecuritySubsystem == value)
                    return;

                _container.SecuritySubsystem = value;
                OnPropertyChanged();
            }
        }
        
        public GeoLocationSubsystem GeoLocationSubsystem
        {
            get => _container.GeoLocationSubsystem;
            set
            {
                if (_container.GeoLocationSubsystem == value)
                    return;

                _container.GeoLocationSubsystem = value;
                OnPropertyChanged();
            }
        }

        #endregion

        public ContainerViewModel(Container container)
        {
            _container = container;
        }
    }
}
