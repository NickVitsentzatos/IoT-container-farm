using ContainerFarmsApp.Models;
using ContainerFarmsApp.Repos;
using ContainerFarmsApp.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ContainerFarmsApp.Utilities;
using Xamarin.Forms;
using System.Threading.Tasks;
using Microsoft.Azure.Devices;

namespace ContainerFarmsApp.ViewModels
{
    public enum UserRoles
    {
        FarmTechnician,
        FleetManager
    }
    /// <summary>
    /// The main view model for the application.
    /// </summary>
    public class MainViewModel : ViewModel
    {
        private ContainerViewModel _selectedContainer;
        private ContainerViewModel _originalSelectedContainer;
        private NetworkConnectivity _connectivity;
        private UserRoles _currentUserRole;
        private RegistryManager _registryManager;

        public ObservableCollection<ContainerViewModel> Containers { get; } = new();
        public UserRoles CurrentUserRole
        {
            get => _currentUserRole;
            set
            {
                if (_currentUserRole == value)
                    return;

                _currentUserRole = value;
                OnPropertyChanged();
            }
        }

        public ICommand FarmTechnicianLoginCommand { get; }
        public ICommand FleetManagerLoginCommand { get; }
        public ICommand PlantSubsystemCommand { get; }
        public ICommand SecuritySubsystemCommand { get; }
        public ICommand GeoLocationSubsystemCommand { get; }
        public ICommand AddContainerCommand { get; }
        public ICommand EditContainerCommand { get; }
        public ICommand DeleteContainerCommand { get; }
        public ICommand SaveContainerCommand { get; }
        public ICommand CancelContainerCommand { get; }
        public ICommand UpdateTelemetryIntervalCommand { get; }

        public ContainerViewModel SelectedContainer
        {
            get => _selectedContainer;
            set
            {
                if (_selectedContainer == value)
                    return;

                _selectedContainer = value;
                if(SelectedContainer.IoTHubConnectionString != null)
                {
                    _registryManager = RegistryManager.CreateFromConnectionString(SelectedContainer.IoTHubConnectionString);
                }
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            PlantSubsystemCommand = new Command(ViewPlantSubsystem);
            SecuritySubsystemCommand = new Command(ViewSecuritySubsystem);
            GeoLocationSubsystemCommand = new Command(ViewGeoLocationSubsystem);
            AddContainerCommand = new Command(AddContainer);
            EditContainerCommand = new Command<ContainerViewModel>(EditContainer);
            DeleteContainerCommand = new Command<ContainerViewModel>(DeleteContainer);
            SaveContainerCommand = new Command(SaveContainer);
            CancelContainerCommand = new Command(CancelContainer);
            FarmTechnicianLoginCommand = new Command<string>(OnLogin);
            FleetManagerLoginCommand = new Command<string>(OnLogin);
            UpdateTelemetryIntervalCommand = new Command(UpdateTelemetryInterval);

            // Validates internet connectivity
            _connectivity = new NetworkConnectivity();

            PopulateContainers();
        }

        /// <summary>
        /// Navigates to the plant subsystem.
        /// </summary>
        private void ViewPlantSubsystem()
        {
            Navigation.PushAsync(new PlantPage());
        }

        /// <summary>
        /// Navigates to the security subsystem.
        /// </summary>
        private void ViewSecuritySubsystem()
        {
            Navigation.PushAsync(new SecurityPage());
        }

        /// <summary>
        /// Navigates to the geo-location subsystem.
        /// </summary>
        private void ViewGeoLocationSubsystem()
        {
            Navigation.PushAsync(new GeoLocationPage());
        }

        /// <summary>
        /// Creates a new, empty container and navigates to the
        /// container info page.
        /// </summary>
        private void AddContainer()
        {
            _originalSelectedContainer = null;

            SelectedContainer = new ContainerViewModel(new Container());
            ContainerInfoPage containerInfoPage = new ContainerInfoPage { Title = "New Container" };
            Navigation.PushAsync(containerInfoPage);
        }

        /// <summary>
        /// Given the provided container, navigate to the
        /// container info page in edit mode.
        /// </summary>
        /// <param name="container">The container to edit.</param>
        private void EditContainer(ContainerViewModel container)
        {
            SelectedContainer = container;

            Container originalContainer = new Container()
            {
                Name = SelectedContainer.Name,
                ConnectionString = SelectedContainer.ConnectionString,
                HubName = SelectedContainer.HubName,
                PlantSubsystem = SelectedContainer.PlantSubsystem,
                SecuritySubsystem = SelectedContainer.SecuritySubsystem,
                GeoLocationSubsystem = SelectedContainer.GeoLocationSubsystem,
                PartitionId = SelectedContainer.PartitionId,
                IoTHubConnectionString = SelectedContainer.IoTHubConnectionString,
                DeviceTwinName = SelectedContainer.DeviceTwinName,
                TelemetryInterval = SelectedContainer.TelemetryInterval
            };

            _originalSelectedContainer = new ContainerViewModel(originalContainer);
            ContainerInfoPage containerInfoPage = new ContainerInfoPage { Title = "Edit Container" };
            Navigation.PushAsync(containerInfoPage);
        }

        /// <summary>
        /// Deletes the specified container from the list of containers.
        /// </summary>
        /// <param name="container">The container to delete.</param>
        private void DeleteContainer(ContainerViewModel container)
        {
            Containers.Remove(container);
        }

        /// <summary>
        /// Saves the data of the selected container.
        /// </summary>
        private async void SaveContainer()
        {
            if (!Containers.Contains(SelectedContainer))
            {
                SelectedContainer.PlantSubsystem = new PlantSubsystem();
                SelectedContainer.SecuritySubsystem = new SecuritySubsystem();
                SelectedContainer.GeoLocationSubsystem = new GeoLocationSubsystem();

                Containers.Add(SelectedContainer);
            }

            await Navigation.PopAsync();
        }

        /// <summary>
        /// Navigate back when in the user presses the cancel
        /// option in the container info page.
        /// </summary>
        private async void CancelContainer()
        {
            await Navigation.PopAsync();

            if (_originalSelectedContainer != null)
                Containers[Containers.IndexOf(SelectedContainer)] = _originalSelectedContainer;
        }

        /// <summary>
        /// Update the telemetry interval for a specific container
        /// </summary>
        private async void UpdateTelemetryInterval()
        {
            const string TELEMETRY_INTERVAL_DESIRED_PROPERTY = "telemetryInterval";

            await UpdateDeviceTwinDesiredProperty(TELEMETRY_INTERVAL_DESIRED_PROPERTY, SelectedContainer.TelemetryInterval.ToString());
            await Navigation.PopAsync();
        }

        /// <summary>
        /// Populate the list of containers with dummy data.
        /// </summary>
        private void PopulateContainers()
        {
            foreach (Container container in ContainersRepo.LoadContainers())
                Containers.Add(new ContainerViewModel(container));
        }

        /// <summary>
        /// Login functionality.
        /// </summary>
        private async void OnLogin(string userRole)
        {
            // Made it a (enhanced) switch for expandability purposes
            CurrentUserRole = userRole switch
            {
                "Farm Technician" => UserRoles.FarmTechnician,
                "Fleet Manager" => UserRoles.FleetManager,
                _ => CurrentUserRole
            };

            await Navigation.PushAsync(new ContainersCollectionPage());
        }

        public async Task UpdateDeviceTwinDesiredProperty(string property, string value)
        {
            if (SelectedContainer.IoTHubConnectionString == null || SelectedContainer.DeviceTwinName == null)
                return;

            var twin = await _registryManager.GetTwinAsync(SelectedContainer.DeviceTwinName);
            var patch =
            @$"{{
                properties: {{
                    desired: {{
                      {property}: {value}
                    }}
                }}
            }}";

            try
            {
                await _registryManager.UpdateTwinAsync(twin.DeviceId, patch, twin.ETag);
            }
            catch
            {
                // Ignored
            }
        }
    }
}
