using System.Threading.Tasks;
using Xamarin.Forms;

namespace ContainerFarmsApp.Utilities
{
    /// <summary>
    /// A class that represents a message service
    /// to display pop-ups in the app.
    ///
    /// Source: https://stackoverflow.com/questions/45277046/how-to-display-alert-from-viewmodel
    /// </summary>
    public class MessageService : IMessageService
    {
        public async Task ShowAlert(string message, string title = "Error")
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "Ok");
        }
    }
}
