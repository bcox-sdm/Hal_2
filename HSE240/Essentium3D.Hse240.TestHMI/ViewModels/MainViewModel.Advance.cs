using Essentium3D.DesktopApps.Domain;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
	public partial class MainViewModel
	{
		#region Commands
		private void ConfigurAdvanceCommands()
		{
			_JogXPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Xplus), (object o) => true);
			_JogXLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Xless), (object o) => true);
			_JogYPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Yplus), (object o) => true);
			_JogYLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Yless), (object o) => true);
			_JogZPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Zplus), (object o) => true);
			_JogZLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Zless), (object o) => true);

            _HomeX = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.X), (object o) => true);
            _HomeY = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Y), (object o) => true);
            _HomeZ = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Z), (object o) => true);
            _HomeXY = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Xy), (object o) => true);
            _HomeAll = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.All), (object o) => true);
            // HomeX

        }

		public ICommand JogXPlus => _JogXPlus;
		private DelegateCommand _JogXPlus;

		public ICommand JogXLess => _JogXLess;
		private DelegateCommand _JogXLess;

		public ICommand JogYPlus => _JogYPlus;
		private DelegateCommand _JogYPlus;

		public ICommand JogYLess => _JogYLess;
		private DelegateCommand _JogYLess;

		public ICommand JogZPlus => _JogZPlus;
		private DelegateCommand _JogZPlus;

		public ICommand JogZLess => _JogZLess;
		private DelegateCommand _JogZLess;

        public ICommand HomeX => _HomeX;
        private DelegateCommand _HomeX;

        public ICommand HomeY => _HomeY;
        private DelegateCommand _HomeY;

        public ICommand HomeZ => _HomeZ;
        private DelegateCommand _HomeZ;

        public ICommand HomeXY => _HomeXY;
        private DelegateCommand _HomeXY;

        public ICommand HomeAll => _HomeAll;
        private DelegateCommand _HomeAll;

		#endregion

		#region Methods

		private bool ValidateIsSomethingRunning() {
			return Jogging is not null || Homing is not null;

        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Jogging;
		public async Task JogMethod(API.gRPC.JogDirectionEnum Direction)
		{
			try
			{
				if (ValidateIsSomethingRunning())
				{
					return;
				}
				Jogging = _advanceServiceClient.JogAsync(new API.gRPC.JogRequest() { Direction = Direction, Distance= distanceIndexToDistance() });
				await Jogging;
			}
			catch (Exception ex)
			{
				_dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
			}
			Jogging = null;
		}


        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Homing;
        public async Task HomeMethod(API.gRPC.HomeAxis Direction) {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                Homing = _advanceServiceClient.HomeAsync(new API.gRPC.HomeRequest() { Axis = Direction });
                await Homing;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
            Jogging = null;
        }



        private double distanceIndexToDistance()
		{
			switch (JogDistanceIndex)
			{
				case 0:
					return 0.1;
				case 1:
					return 1;
				case 2:
					return 10;
				case 3:
					return 25;
				case 4:
					return 50;
				case 5:
					return 100;
			}

			return 10;
		}

		#endregion

		#region Notify Properties
		private int _JogDistanceIndex = 0;
		public int JogDistanceIndex
		{
			get => _JogDistanceIndex;
			set => SetProperty(ref _JogDistanceIndex, value);
		}


		private double _JogDistance = 10;
		public double JogDistance
		{
			get => _JogDistance;
			set => SetProperty(ref _JogDistance, value);
		}

		#endregion
	}
}
