using Essentium3D.DesktopApps.Domain;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.SmartFeeder.HMI.Models;
using Essentium3D.SmartFeeder.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Essentium3D.SmartFeeder.HMI.ViewModel
{
    /// <summary>
    /// Smart Feeder View Model
    /// </summary>
    public class SmartFeederVM : ViewModelBase
    {
        #region Description
        /*
		 *	Description:
		 *		[None]
		 *	
		 *	Application:
		 *		[None]
		 *		
		 *	Developer:
		 *		[None]
		 *		
		 */
        #endregion Description

        #region Members



        #endregion Members

        #region Properties


        private ISmartFeeder _SmartFeeder;
        public ISmartFeeder SmartFeeder
        {
            get => _SmartFeeder;
            set => SetProperty(ref _SmartFeeder, value);
        }

        private bool[] _canisterArray = new bool[] { true, false, false, false };
        public bool[] CanisterArray
        {
            get { return _canisterArray; }
        }

        public int SelectedCanister
        {
            get { return Array.IndexOf(_canisterArray, true); }
        }

        private ObservableCollection<CanisterStatus> _canisterStatuses = new ObservableCollection<CanisterStatus>();

        public ObservableCollection<CanisterStatus> CanisterStatuses
        {
            get => _canisterStatuses;
            set => SetProperty(ref _canisterStatuses, value);
        }

        #endregion Properties

        #region Commands
        private ICommand _Connect;
        public ICommand Connect
        {
            get { return _Connect ?? (_Connect = new DelegateCommand(p => SmartFeeder.Connect(), o => true)); }
        }



        private ICommand _Load;
        public ICommand Load
        {
            get { return _Load ?? (_Load = new DelegateCommand(p => SmartFeeder.Load(SelectedCanister), o => true)); }
        }

        private ICommand _Unload;
        public ICommand UnLoad
        {
            get { return _Unload ?? (_Unload = new DelegateCommand(p => SmartFeeder.Unload(SelectedCanister), o => true)); }
        }


        private ICommand _Stop;
        public ICommand Stop
        {
            get { return _Stop ?? (_Stop = new DelegateCommand(p => SmartFeeder.Stop(SelectedCanister), o => true)); }
        }

        private ICommand _StartAuto;
        public ICommand StartAuto
        {
            get { return _StartAuto ?? (_StartAuto = new DelegateCommand(p => SmartFeeder.StartAutoFeed(SelectedCanister), o => true)); }
        }

        private ICommand _StopAuto;
        public ICommand StopAuto
        {
            get { return _StopAuto ?? (_StopAuto = new DelegateCommand(p => SmartFeeder.StopAutoFeed(SelectedCanister), o => true)); }
        }

        #endregion Commands

        #region Constructor
        public SmartFeederVM()
        {
            SmartFeeder = new ClearCoreSmartFeeder(Properties.Settings.Default.IPAddress,
                                                   Properties.Settings.Default.Port,
                                                   Properties.Settings.Default.NumberOfCanisters,
                                                   Properties.Settings.Default.IgnoreHeadSwitch);
            for (int i = 0; i < SmartFeeder.NumberOfCanisters; i++)
            {
                var canisterID = "Canister ";
                switch (i)
                {
                    case 0:
                        canisterID += "T0-A";
                        break;
                    case 1:
                        canisterID += "T0-B";
                        break;
                    case 2:
                        canisterID += "T1-A";
                        break;
                    case 3:
                        canisterID += "T1-B";
                        break;
                    default:
                        break;
                }
                CanisterStatuses.Add(new CanisterStatus()
                {
                    CanisterID = canisterID,
                    PreloadSensor = SmartFeeder.PreloadSensors[i],
                    State = SmartFeeder.CanisterStates[i],
                    Torque = SmartFeeder.Torque[i],
                });
            }
        }


        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public



        #endregion Public

        #region Protected



        #endregion Protected

        #region Private



        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

}
