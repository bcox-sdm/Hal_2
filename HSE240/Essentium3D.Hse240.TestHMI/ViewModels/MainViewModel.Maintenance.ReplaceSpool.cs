using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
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
		#region Notify Properties
		private int? _ReplaceSpoolTransationIndex;
		public int? ReplaceSpoolTransationIndex
		{
			get => _ReplaceSpoolTransationIndex;
			set => SetProperty(ref _ReplaceSpoolTransationIndex, value);
		}

		
		#endregion

		#region Commands
		private void ConfigureMaintenanceReplaceSpoolommands()
		{
			_GoToReplaceSpool = new DelegateCommand(async p => await BeginReplaceSpool(p), (object o) => true);
		}

		public ICommand GoToReplaceSpool => _GoToReplaceSpool;
		private DelegateCommand _GoToReplaceSpool;

		

		#endregion

		#region Methods

		public async Task BeginReplaceSpool(object obj)
		{
			try
			{
				await _maintenanceServiceClient.EnterAsync(new EnterMode() { Mode = MaintenanceModesEnum.MaterialSwap });
				navigationServiceEx.Navigate(new Uri("Views/Maintenance/ReplaceSpool.xaml", UriKind.RelativeOrAbsolute));
				ReplaceSpoolTransationIndex = 0;
			}
			catch (Exception ex)
			{
				_dialogCoordinator.ShowError("Error message", $"Error on Enter Maintenance Replace Spool:\n {ex.Message}");
			}
		}

		

		#endregion
	}
}
