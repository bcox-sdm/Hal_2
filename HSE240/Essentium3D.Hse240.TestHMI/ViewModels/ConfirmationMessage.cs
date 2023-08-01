using Essentium3D.DesktopApps.Domain;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public class ConfirmationMessage
    {
        public ConfirmationMessage(string message, string title, MessageType type = MessageType.Information)
        {
            Title = title;
            Message = message;
            Type = type;
            _Cancel = new DelegateCommand(async p => await CancelMethod(p), (object o) => true);
            _Ok = new DelegateCommand(async p => await OkMethod(p), (object o) => true);
        }
        public string Title { get; set; }
        public string Message { get; set; }
        public MessageType Type { get; set; }

        public TaskCompletionSource<bool> Task { get; } = new TaskCompletionSource<bool>();

        public ICommand Cancel => _Cancel;
        private DelegateCommand _Cancel;

        public ICommand Ok => _Ok;
        private DelegateCommand _Ok;


        public async Task CancelMethod(object arg)
        {
            try
            {
                DialogHost.Close(null);
                Task.SetResult(false);
            }
            catch { }
        }

        public async Task OkMethod(object arg)
        {
            try
            {
                DialogHost.Close(null);
                Task.SetResult(true);
            }
            catch { }
        }
    }
}
