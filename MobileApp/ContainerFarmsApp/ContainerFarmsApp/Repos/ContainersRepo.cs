using ContainerFarmsApp.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Azure.Messaging.EventHubs.Consumer;
using Newtonsoft.Json;
using System;
using ContainerFarmsApp.ViewModels;
using System.Threading;
using Azure.Messaging.EventHubs;
using ContainerFarmsApp.Utilities;

namespace ContainerFarmsApp.Repos
{
    /// <summary>
    /// Contains all logic for receiving and populating data from the hub.
    /// Acts as a repository of container data.
    /// </summary>
    public static class ContainersRepo
    {
        public static List<PlantSubsystem> PlantDataHistory { get; set; } = new();
        public static List<SecuritySubsystem> SecurityDataHistory { get; set; } = new();
        public static List<GeoLocationSubsystem> LocationDataHistory { get; set; } = new();

        /// <summary>
        /// Retrieves the messages that are sent to the hub, and updates the plant subsystem.
        /// NOTE: The code inside the foreach is executed every time there is a new message that is sent.
        /// </summary>
        /// <returns></returns>
        public static async Task ReceiveMessagesFromDeviceAsync(ISubsystemViewModel viewModel, string connectionString, string hubName, int partitionId)
        {
            EventHubConsumerClient consumer = default;

            PlantDataHistory = new List<PlantSubsystem>();
            SecurityDataHistory = new List<SecuritySubsystem>();
            LocationDataHistory = new List<GeoLocationSubsystem>();

            try
            {
                await using var consumerAttempt = new EventHubConsumerClient(EventHubConsumerClient.DefaultConsumerGroupName, connectionString, hubName);
                consumer = consumerAttempt; // So its visible outside of try / catch

                using CancellationTokenSource cancellationSource = new CancellationTokenSource();
                cancellationSource.CancelAfter(TimeSpan.FromSeconds(240));

                await foreach (PartitionEvent partitionEvent in consumer.ReadEventsFromPartitionAsync(partitionId.ToString(), EventPosition.Latest, cancellationSource.Token))
                {
                    try
                    {
                        string data = Encoding.UTF8.GetString(partitionEvent.Data.Body.ToArray());
                        PopulateViewModelWithData(viewModel, JsonConvert.DeserializeObject<List<object>>(data));
                    }
                    catch (Exception)
                    {
                        // Ignored for debugging purposes. If a payload sends invalid data, we do not want to throw an error.
                    }
                }
            }
            catch (Exception exception)
            {
                switch (exception)
                {
                    case EventHubsException:
                    case FormatException:
                        await Globals.MessageService.ShowAlert("There was an error reading data from the hub." +
                                                               "Please ensure that the connection string and hub name are valid.");
                        break;
                    case TaskCanceledException:
                        await Globals.MessageService.ShowAlert("Closed connection to hub.", "Time Exceeded");
                        break;
                    default:
                        await Globals.MessageService.ShowAlert($"An unknown error occurred:\n{exception.Message}");
                        break;
                }
            }
            finally
            {
                if (consumer != null)
                    await consumer.CloseAsync();
            }
        }

        /// <summary>
        /// Given the type of the view model, populate its data with the parsed list.
        /// </summary>
        /// <param name="viewModel">The <see cref="ISubsystemViewModel"/> to update.</param>
        /// <param name="list">The parsed list.</param>
        private static void PopulateViewModelWithData(ISubsystemViewModel viewModel, IReadOnlyList<object> list)
        {
            const int SECURITY_DATA_INDEX = 2;
            const int PLANT_DATA_INDEX = 1;
            const int GEO_LOCATION_DATA_INDEX = 0;

            if (viewModel.GetType() == typeof(PlantViewModel))
            {
                var plantSubsystem = JsonConvert.DeserializeObject<PlantSubsystem>(list[PLANT_DATA_INDEX].ToString());
                
                if (viewModel is not PlantViewModel subsystem)
                    return;

                subsystem.Temperature = plantSubsystem.Temperature;
                subsystem.Humidity = plantSubsystem.Humidity;
                subsystem.Moisture = plantSubsystem.Moisture;
                subsystem.WaterLevel = plantSubsystem.WaterLevel;
                subsystem.Fan = plantSubsystem.Fan;
                subsystem.Lights = plantSubsystem.Lights;

                PlantDataHistory.Add(plantSubsystem);
            }
            else if (viewModel.GetType() == typeof(SecurityViewModel))
            {
                var securitySubsystem = JsonConvert.DeserializeObject<SecuritySubsystem>(list[SECURITY_DATA_INDEX].ToString());

                if (viewModel is not SecurityViewModel subsystem)
                    return;

                subsystem.Noise = securitySubsystem.Noise;
                subsystem.Luminosity = securitySubsystem.Luminosity;
                subsystem.Motion = securitySubsystem.Motion;
                subsystem.Lock = securitySubsystem.Lock;
                subsystem.Buzzer = securitySubsystem.Buzzer;
                subsystem.Door = securitySubsystem.Door;

                SecurityDataHistory.Add(securitySubsystem);
            }
            else
            {
                var geoLocationSubsystem = JsonConvert.DeserializeObject<GeoLocationSubsystem>(list[GEO_LOCATION_DATA_INDEX].ToString());

                if (viewModel is not GeoLocationViewModel subsystem)
                    return;

                subsystem.Pitch = geoLocationSubsystem.Pitch;
                subsystem.Roll = geoLocationSubsystem.Roll;
                subsystem.BuzzerState = geoLocationSubsystem.BuzzerState;
                subsystem.Latitude = geoLocationSubsystem.Latitude;
                subsystem.Longitude = geoLocationSubsystem.Longitude;
                subsystem.Vibration = geoLocationSubsystem.Vibration;

                LocationDataHistory.Add(geoLocationSubsystem);
            }
        }

        /// <summary>
        /// Loads the application with default container values.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{T}"/> of containers.</returns>
        public static IEnumerable<Container> LoadContainers()
        {
            yield return new Container()
            {
                Name = "Main Container",
                ConnectionString = "Endpoint=sb://ihsuprodyqres009dednamespace.servicebus.windows.net/;SharedAccessKeyName=iothubowner;SharedAccessKey=pK6gGt+A5yFfn4XRqkYh/MBvmAhmWP/nVBxfovmTM2k=;EntityPath=iothub-ehub-thomas-co-18101174-1e3a817701",
                HubName = "iothub-ehub-thomas-co-18101174-1e3a817701",
                IoTHubConnectionString = "HostName=Thomas-CO-W22-Hub1.azure-devices.net;SharedAccessKeyName=service;SharedAccessKey=Z5m4VgSjUjcDKuN9R283TwHhNdPSllic0s28bQQz93I=",
                DeviceTwinName = "Lab8Device",
                PartitionId = 1,
                TelemetryInterval = 5,
                PlantSubsystem = new PlantSubsystem()
                {
                    Temperature = 0f,
                    Humidity = 0f,
                    WaterLevel = 0f,
                    Moisture = 0f,
                    Fan = false,
                    Lights = false
                },
                SecuritySubsystem = new SecuritySubsystem()
                {
                    Noise = 0f,
                    Luminosity = 0f,
                    Motion = false,
                    Lock = false,
                    Buzzer = false
                },
                GeoLocationSubsystem = new GeoLocationSubsystem()
                {
                    Pitch = 0f,
                    Roll = 0f,
                    BuzzerState = false,
                    Latitude = 0f,
                    Longitude = 0f,
                    Vibration = 0f
                }
            };
        }
    }
}
