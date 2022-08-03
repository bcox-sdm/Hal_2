using Essentium3D.BLTouch.HMI.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using Essentium3D.BLTouch.Enums;
using System.Diagnostics;

namespace Essentium3D.BLTouch.HMI.ViewModel
{
    internal class BLTouchViewModel : ViewModelBase, IDisposable
    {
        const string NOT_CONNECTED = "NOT CONNECTED";
        BLTouchDevice TouchDevice;

        FirmwareEnums.Responses _response = FirmwareEnums.Responses.NAK;
        public FirmwareEnums.Responses Response
        {
            get => _response;
            set => SetProperty(ref _response, value);
        }

        bool _isConnected = false;
        public bool IsConnected
        {
            get => _isConnected;
            set => SetProperty(ref _isConnected, value);
        }

        string _port = NOT_CONNECTED;
        public string Port
        {
            get => _port;
            set => SetProperty(ref _port, value);
        }


        private readonly DelegateCommand _connectCommand;
        public ICommand ConnectCommand => _connectCommand;


        private readonly DelegateCommand _disconnectCommand;
        public ICommand DisconnectCommand => _disconnectCommand;

        private readonly DelegateCommand _deployPinCommand;
        public ICommand DeployPinCommand => _deployPinCommand;

        private readonly DelegateCommand _stowPinCommand;
        public ICommand StowPinCommand => _stowPinCommand;

        public BLTouchViewModel()
        {
            TouchDevice =  new BLTouchDevice();
            _deployPinCommand = new DelegateCommand(OnDeployPin, (object o) => IsConnected);
            _stowPinCommand = new DelegateCommand(OnStowPin, (object o) => IsConnected);
            _connectCommand = new DelegateCommand(OnConnect, (object o)=> !IsConnected);
            _disconnectCommand = new DelegateCommand(OnDisconnect, (object o)=> IsConnected);
        }

        private void OnDeployPin(object commandParameter)
        {
            Response = TouchDevice.DeployTouch();
        }

        private void OnStowPin(object commandParameter)
        {
            Response = TouchDevice.StowPin();
        }

        private void OnConnect(object commandParameter)
        {
            TouchDevice.AutoConnect();
            IsConnected = TouchDevice.IsConnected();
            Port = TouchDevice.GetPortName();
            UpdateCanExecute();

        }

        private void UpdateCanExecute()
        {
            _deployPinCommand.InvokeCanExecuteChanged();
            _stowPinCommand.InvokeCanExecuteChanged();
            _disconnectCommand.InvokeCanExecuteChanged();
            _connectCommand.InvokeCanExecuteChanged();
        }

        private void OnDisconnect(object commandParameter)
        {
            TouchDevice.Disconnect();
            IsConnected = TouchDevice.IsConnected();
            Port = NOT_CONNECTED;
            UpdateCanExecute();

        }

        public void Dispose()
        {
            if(IsConnected)
            {
                Debug.Write("DISPOSE: Disconnecting");
                TouchDevice.Disconnect();
            }
        }
    }
}
