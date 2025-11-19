using ContainerFarmsApp.ViewModels;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ContainerFarmsApp.Views
{
  [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PlantPage : ContentPage
    {
        private const string LIGHTS_DESIRED_PROPERTY = "lights";
        private const string FAN_DESIRED_PROPERTY = "fan";

        public PlantPage()
        {
            InitializeComponent();
            BindingContext = new PlantViewModel(App.MainViewModel.SelectedContainer.PlantSubsystem) { Navigation = App.MainViewModel.Navigation };
            Title = App.MainViewModel.SelectedContainer.Name + "'s Plant Subsystem";
        }

        private async void LightSwitch_Toggled(object sender, ToggledEventArgs e)
        {
            Switch mySwitch = sender as Switch;
            await App.MainViewModel.UpdateDeviceTwinDesiredProperty(LIGHTS_DESIRED_PROPERTY, mySwitch.IsToggled.ToString().ToLower());
        }

        private async void FanSwitch_Toggled(object sender, ToggledEventArgs e)
        {
            Switch mySwitch = sender as Switch;
            await App.MainViewModel.UpdateDeviceTwinDesiredProperty(FAN_DESIRED_PROPERTY, mySwitch.IsToggled.ToString().ToLower());
        }
    }
}