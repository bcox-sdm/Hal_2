using Essentium3D.Hse240.TestHMI.ViewModels;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.Encapsulate
{
    public class DialogHostEncapsulate : IDialogHostEncapsulate
    {

        public Task<object?> Show(object content)
            => Show(content, null, null);

        public Task<object?> Show(object content, DialogOpenedEventHandler openedEventHandler)
            => Show(content, null, openedEventHandler, null);

        public Task<object?> Show(object content, DialogClosingEventHandler closingEventHandler)
            => Show(content, null, null, closingEventHandler);

        public Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler);

        public Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, closedEventHandler);

        public Task<object?> Show(object content, object dialogIdentifier)
            => Show(content, dialogIdentifier, null, null);

        public Task<object?> Show(object content, object dialogIdentifier, DialogOpenedEventHandler openedEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, null);

        public Task<object?> Show(object content, object dialogIdentifier, DialogClosingEventHandler closingEventHandler)
            => Show(content, dialogIdentifier, null, closingEventHandler);

        public Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, closingEventHandler, null);

        public async Task<object?> Show(object content, object? dialogIdentifier, DialogOpenedEventHandler? openedEventHandler, DialogClosingEventHandler? closingEventHandler, DialogClosedEventHandler? closedEventHandler)
            => DialogHost.Show(content, openedEventHandler, closingEventHandler, closedEventHandler);

        public void Close(object? dialogIdentifier)
        {
            try
            {
                DialogHost.Close(dialogIdentifier, null);
            }
            catch { }
        }

        public void Close(object? dialogIdentifier, object? parameter)
        {
            try
            {
                DialogHost.Close(dialogIdentifier, parameter);
            }
            catch { }
        }

        public DialogSession? GetDialogSession(object? dialogIdentifier)
            => DialogHost.GetDialogSession(dialogIdentifier);

        public void ShowError(string Title, string Message) 
            => DialogHost.Show(new DialogMessage(Message, Title, MessageType.Error));
        public void ShowWarning(string Title, string Message) 
            => DialogHost.Show(new DialogMessage(Message, Title, MessageType.Warning));

        public void ShowInformation(string Title, string Message)
          => DialogHost.Show(new DialogMessage(Message, Title, MessageType.Information));

        public async Task<bool> ShowConfirmation(string Title, string Message)
        {
            ConfirmationMessage message = new ConfirmationMessage(Title, Message,MessageType.Information);
            await DialogHost.Show(message);
            return await message.Task.Task;
        }
    }
}
