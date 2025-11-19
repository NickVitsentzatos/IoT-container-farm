namespace ContainerFarmsApp.Models
{
    /// <summary>
    /// Represents the security subsystem.
    /// </summary>
    public class SecuritySubsystem
    {
        public float Noise { get; set; }
        public float Luminosity { get; set; }
        public bool Motion { get; set; }
        public bool Lock { get; set; }
        public bool Buzzer { get; set; }
        public bool Door { get; set; }
    }
}
