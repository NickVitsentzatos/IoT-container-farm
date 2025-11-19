namespace ContainerFarmsApp.Models
{
    /// <summary>
    /// Represents the plant subsystem.
    /// </summary>
    public class PlantSubsystem
    {
        public float Temperature { get; set; }
        public float Humidity { get; set; }
        public float WaterLevel { get; set; }
        public float Moisture { get; set; }
        public bool Fan { get; set; }
        public bool Lights { get; set; }
    }
}
