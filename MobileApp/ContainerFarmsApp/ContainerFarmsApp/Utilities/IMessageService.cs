using System.Threading.Tasks;

namespace ContainerFarmsApp.Utilities
{
    /// <summary>
    /// An interface that represents a message service
    /// to display pop-ups in the app.
    ///
    /// Source: https://stackoverflow.com/questions/45277046/how-to-display-alert-from-viewmodel
    /// </summary>
    public interface IMessageService
    {
        /// <summary>
        /// Displays an alert popup to the user.
        /// </summary>
        /// <param name="message">The message of the alert.</param>
        /// <param name="title">The title of the alert.</param>
        /// <returns></returns>
        Task ShowAlert(string message, string title = "Error");
    }
}
