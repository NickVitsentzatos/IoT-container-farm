namespace ContainerFarmsApp.Models
{
    /// <summary>
    /// Represents the geo-location subsystem.
    /// </summary>
    public class GeoLocationSubsystem
    {
        public float Pitch { get; set; }
        public float Roll { get; set; }
        public bool BuzzerState { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public float Vibration { get; set; }
    }
}
