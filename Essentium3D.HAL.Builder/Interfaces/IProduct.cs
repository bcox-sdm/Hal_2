using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System.Threading;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IProduct
    {
        double XYDistance { get; set; }
        double ZDistance { get; set; }
        double EDistance { get; set; }
        string FileDirectory { get; set; }
        string FileName { get; set; }
        double XYSpeed { get; set; }
        double ZSpeed { get; set; }
        double ESpeed { get; set; }
        double SafeZDistance { get; set; }
        int ActiveToolHead { get; set; }
        List<ToolHead> ToolHeads { get; }
        bool IsMoving { get; }
        bool IsHoming { get; }
        bool IsPrinting { get; }
        bool IsHomeSuccessful { get; }
        int CNCFreeSpace { get; }
        bool IsConnected { get; }
        bool IsSynchronized { get; }
        double Feedrate { get; }

        IDigitalInput CalibrationSensor { get;}

        void CheckSystem();
        bool IsJogging(HSE_AxisID axisId);
        void StartRefreshData(int refreshRate);
        void StopRefreshData();
        void Connect();
        dynamic CurrentValues();
        void Disconnect();
        void Halt();
        void HomeAll();
        void Jog(HSE_AxisID id, JogType jogType, Directions direction);
        void DisableAll();
        void Park();
        bool PermitABL();
        bool PermitPark();
        bool PermitRunning();
        void PrepareMachine();
        string ReportHomeError();
        string ReportAxisError();
        void SetHomePositions();
        void SetHeaterTemp(double temp);
        void EnableAll();
        void MoveToPoint(double x, double y, double z, bool safeZFirst = false);
        void StartCNC();
        void StopAxis(HSE_AxisID axisId);
        void SetCNCStepMode(ON_OFF stepMode);
        void SetFeedRateOverride(int v);
        void StartABL();
        void AbortABL();
        void SyncAxes_Enable();
        void SyncAxes_Disable();
        void ResetAxes();
        void SyncAxes_Home();
        bool CheckAxesErrors();
        void SyncAxes_Reset();
        void SyncAxes_SetOffsets(double z2Offset, double z3Offset);
        void SetStandbyTemp(double temp);
        IToolHeadHSE GetToolHeadById(int id);
        Axis GetToolHeadAxis(string axis, int toolId);
        string ReportPrintProgress();
        string ReportExtruderRegisters(int extruderId = 0);
        void DisableHeater();
        double GetHeaterTemp(int toolHead);
        void EnableHeater();

        void MoveRelative(MoveRelativeCommand distances);
        void AbortAll();
        void StopAll();

        void StartTouchRoutine(ManualResetEvent mre);
        void ResetLatchedErrors();
        object GetHeaterSetPoint(int v);
        void ResetControllerPrograms();


    }
}
