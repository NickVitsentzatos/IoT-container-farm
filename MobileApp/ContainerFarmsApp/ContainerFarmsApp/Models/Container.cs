namespace ContainerFarmsApp.Models
{
    /// <summary>
    /// Represents a container with individual subsystems.
    /// </summary>
    public class Container
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }
        public string IoTHubConnectionString { get; set; }
        public string HubName { get; set; }
        public string DeviceTwinName { get; set; }
        public int TelemetryInterval { get; set; }
        public int PartitionId { get; set; }
        public PlantSubsystem PlantSubsystem { get; set; }
        public SecuritySubsystem SecuritySubsystem { get; set; }
        public GeoLocationSubsystem GeoLocationSubsystem { get; set; }
    }
}
