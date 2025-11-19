using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

namespace ContainerFarmsApp.ViewModels
{
    /// <summary>
    /// The base class for all view models.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        public INavigation Navigation { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}