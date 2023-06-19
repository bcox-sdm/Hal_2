using MaterialDesignThemes.Wpf;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Encapsulate
{
    public interface IDialogHostEncapsulate
    {
        void Close(object? dialogIdentifier);
        void Close(object? dialogIdentifier, object? parameter);
        DialogSession? GetDialogSession(object? dialogIdentifier);
        Task<object?> Show(object content);
        Task<object?> Show(object content, DialogClosingEventHandler closingEventHandler);
        Task<object?> Show(object content, DialogOpenedEventHandler openedEventHandler);
        Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler);
        Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler);
        Task<object?> Show(object content, object dialogIdentifier);
        Task<object?> Show(object content, object dialogIdentifier, DialogClosingEventHandler closingEventHandler);
        Task<object?> Show(object content, object dialogIdentifier, DialogOpenedEventHandler openedEventHandler);
        Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler);
        Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler);
        public void ShowError(string Title, string Message);
        public void ShowWarning(string Title, string Message);
        public void ShowInformation(string Title, string Message);
        
        Task<bool> ShowConfirmation(string Title, string Message);
    }
}