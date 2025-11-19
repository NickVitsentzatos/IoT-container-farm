using System.Collections.Generic;
using ContainerFarmsApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ContainerFarmsApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SubsystemDataPage : ContentPage
    {
        public SubsystemDataPage(List<float> data, string title)
        {
            InitializeComponent();
            BindingContext = new DataViewModel(data, title);
        }

        public SubsystemDataPage(List<float> data1, List<float> data2, string title)
        {
            InitializeComponent();
            BindingContext = new DataViewModel(data1, data2, title);
        }
    }
}