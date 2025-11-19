using System.Windows.Input;

namespace ContainerFarmsApp.ViewModels
{
    public interface ISubsystemViewModel
    {
        public ICommand DataClickCommand { get; set; }
    }
}
