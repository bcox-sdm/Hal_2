using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm;
using System.Timers;

namespace Essentium
{
    namespace Control
    {
        public class Controller : Object
        {
            #region Fields
            public AAControllerType Type;
            public int Ip_Address;
            protected Axis A, B, C, D; //Why not X,Y,Z
            public IList<Axis> Axes = new List<Axis>();
            public IList<Axis> CNCAxes = new List<Axis>();
            private AAComm.Services.AACommEventArgs _response;// First review sendmessage
            protected AAComm.CommAPI AAController;
            public System.Timers.Timer Timer_AllStat;
            public IList<int> AxesStatReg = new List<int>();
            public IList<int> AxesMotionStat = new List<int>();
            //
            /// </summary>
            /// 
            #endregion

            #region Constructors
            public Controller(AAControllerType type_val, int Ip_Address_val, int activeAxes)
            {
                AAController = new CommAPI();
                Type = type_val;
                Ip_Address = Ip_Address_val;
                switch (Type)
                {
                    case AAControllerType.Ci_Master:
                        A = new Axis(AxisId.A, this.SendMessage);
                        B = new Axis(AxisId.B, this.SendMessage);
                        C = new Axis(AxisId.C, this.SendMessage);
                        D = new Axis(AxisId.D, this.SendMessage);
                        //Needs a way to declare which axis are being used.
                        if ((activeAxes & (1 << 0)) != 0) Axes.Add(A);
                        if ((activeAxes & (1 << 1)) != 0) Axes.Add(B);
                        if ((activeAxes & (1 << 2)) != 0) Axes.Add(C);
                        if ((activeAxes & (1 << 3)) != 0) Axes.Add(D);
                        break;
                    case AAControllerType.AG300:
                        A = new Axis(AxisId.A, this.SendMessage);
                        B = new Axis(AxisId.B, this.SendMessage);
                        //Needs a way to declare which axis are being used.
                        if ((activeAxes & (1 << 0)) != 0) Axes.Add(A);
                        if ((activeAxes & (1 << 1)) != 0) Axes.Add(B);
                        break;
                }
                SetAllStatTimer();
            }
            #endregion //Constructor

            #region Parameters
            public AAComm.Services.ConnectionData CurrentConnectionData
            {
                get
                {
                    return AAController.CurrentConnectionData;
                }
            }

            public bool IsConnected
            {
                get
                {
                    return AAController.IsConnected;
                }
            }

            public AAComm.Services.ControllerIdentityContainer IdentityContainer
            {
                get
                {
                    return AAController.IdentityContainer;
                }
            }
            #endregion

            #region Services
            public AAComm.Services.AACommEventArgs SendMessage(string message, AAComm.Shared.MessageType messageType = AAComm.Shared.MessageType.Regular)
            {
                try
                {
                    AAComm.Services.AACommMessage testMsg = new AAComm.Services.AACommMessage(message, messageType);
                    //Console.WriteLine("Sending " + message);
                    Response = AAController.SendReceive(testMsg);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.ToString());
                    // AAComm.Services.AACommEventArgs errorResponse
                    // TODO Missing Error Management in SendMessage
                    // Convert/map supplier error to essentium error
                    // throw essentium error
                }
                return Response;

            }

            private void SetAllStatTimer()
            {
                // Create a timer with a 500 millisecond interval.
                Timer_AllStat = new System.Timers.Timer(500);
                // Hook up the Elapsed event for the timer. 
                Timer_AllStat.Elapsed += OnTimedEvent;
                Timer_AllStat.AutoReset = true;
                Timer_AllStat.Enabled = true;
                Timer_AllStat.Stop();
            }

            private void OnTimedEvent(Object source, ElapsedEventArgs e)
            {
                if (AAController.IsConnected && AAController.IsQueueEmpty)
                {
                    // TODO Flag that data is being updated so user could wait or find how to avoid using List.Clear
                    AAComm.Shared.AllStatData allStat = AllStatData;
                    AAComm.Shared.AllStatAxisData[] allStatAxisDataArray = { allStat.A, allStat.B, allStat.C, allStat.D, allStat.E, allStat.F };
                    AxesStatReg.Clear();
                    AxesMotionStat.Clear();
                    int idx = 0;
                    foreach (Axis axis in Axes)
                    {
                        axis.AllStatAxisData = allStatAxisDataArray[idx++];
                        AxesStatReg.Add(axis.AllStatAxisData.StatReg);
                        AxesMotionStat.Add(axis.AllStatAxisData.MotionStat);
                        //axis.AllStatAxisData.CiStatus_1-7 // MISSING DOCUMENTATION
                        //axis.AllStatAxisData.CNCAStatus_1-20// DOCUMENTATION IN WORD DOCUMENT
                        //axis.AllStatAxisData.ComtStatus_1 //Commutation Status
                        //axis.AllStatAxisData.ConFlt // ConFlt reports the error that caused the disabling of the motor, Redundant with AllCheckFaults()
                        //axis.AllStatAxisData.FifoStatus_1-5 // Possible usage to download the segments
                        //axis.AllStatAxisData.HomingStat //Possible usage only for Error in Home
                        //axis.AllStatAxisData.InTargetStat // InTargetStat indicates the progress of the motion until the target is reached, Possible usage for motion commands
                        //axis.AllStatAxisData.LimitStat // Limit Sensors status, possible usage
                        //axis.AllStatAxisData.MotionReason //MotionReason returns a value that represents the reason that caused the end of the latest motion. 
                        //axis.AllStatAxisData.ProgErr_1-8  //Inidcates an error in the userpograms Tasks 1-8
                        //axis.AllStatAxisData.ProgStat_1-8 //Indicates the status of the userprograms Tasks 1-8
                        //The rest of AllStatAxisData is data from axis (Pos, Vel, etc)
                    }
                }
                else
                {
                    throw new AAConnectionException(AAComm.Shared.ConnectResult.RequiredConnectionUnavailable, $"Lost connection with {this.AAController.CurrentConnectionData.ET_IP_Str}");
                }
            }

            public AAComm.Services.AACommEventArgs Response
            {
                /// Used for catch errors on messages
                get { return _response; }
                set
                {
                    if (value.IsError)
                    {
                        int errorCode = AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorCodeFromErrorString(value.MsgReceived);
                        string errorDescription = AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(errorCode);
                        throw new Exception($"\n Error in message {value.MsgSent}\n Response {value.MsgReceived}\n Error Code: {errorCode}\n Descripton: {errorDescription}\n");
                    }

                    _response = value;
                }
            }

            #endregion

            #region Methods
            public AAComm.Shared.ConnectResult Connect(int attempts = 10, string connectionName = "") //MISSING return definition connectResult???
            {
                // Include TimeOut
                // Move attemps to constant
                // Configure Connection Parameters
                // 
                AAComm.Services.ConnectionData connectionData = new AAComm.Services.ConnectionData
                {
                    ControllerType = (int)Type,
                    CommChannelType = AAComm.Shared.ChannelType.Ethernet, // Set Ethernet Channel
                    ET_IP_1 = 172,
                    ET_IP_2 = 1,
                    ET_IP_3 = 1,
                    ET_IP_4 = Ip_Address,
                    Name = connectionName
                };
                //Connect to Controller
                AAComm.Shared.ConnectResult connectResult = new AAComm.Shared.ConnectResult();
                bool forceAboutData = false;
                for (int i = 1; i <= attempts; i++)
                {
                    connectResult = AAController.Connect(connectionData, forceAboutData);
                    if (connectResult == AAComm.Shared.ConnectResult.Success || connectResult == AAComm.Shared.ConnectResult.AlreadyConnected)
                        break;
                    if (!(connectResult == AAComm.Shared.ConnectResult.RequiredConnectionUnavailable ||
                             connectResult == AAComm.Shared.ConnectResult.FailControllerType))
                        throw new AAConnectionException(connectResult);
                }
                //Timer_AllStat.Start();
                return connectResult;
            }

            public void KillAll()
            {
                foreach (Axis axis in Axes)
                {
                    axis.StopMotion();
                    axis.MotorOff();
                }
            }

            public void StopAll()
            {
                foreach (Axis axis in Axes)
                {
                    axis.StopMotion();
                }
            }

            public void Reset()
            {

                Response = this.SendMessage("Areset", AAComm.Shared.MessageType.Reset);
            }



            public AAComm.Shared.AllStatData AllStatData
            {
                get
                {
                    int axesMask = 0;
                    foreach (Axis axis in Axes)
                        axesMask = axesMask | ((int)axis.id - 64);
                    int groupMask = (int)GroupMask.All;
                    AAComm.Services.AACommMessage testMsg = new AAComm.Services.AACommMessage($"AAllStat[{axesMask}],{groupMask}");
                    //Console.WriteLine("Sending " + message);
                    Response = AAController.SendReceive(testMsg);
                    AAComm.Services.AllStatInterpreter AllStatInterpreter = new AAComm.Services.AllStatInterpreter();
                    AAComm.Shared.AllStatData allStatData = AllStatInterpreter.ParseAllStatData(axesMask, AAController.IdentityContainer.NumberOfAxes, groupMask, _response.MsgReceived);
                    return allStatData;
                }
            }

            public void AllStartHome(bool NoWait = true)
            {
                foreach (Axis axis in Axes) axis.StartHome(NoWait: true);
                if (NoWait) return;
                foreach (Axis axis in Axes) axis.WaitHome();
            }

            public int[] AllCheckHome()
            {
                int[] home = new int[6];
                int i = 0;
                foreach (Axis axis in Axes)
                {
                    home[i] = axis.CheckHome();
                    i++;
                }
                return home;
            }

            public int[] AllCheckHomingStat()
            {
                int[] homeStat = new int[6];
                int i = 0;
                foreach (Axis axis in Axes)
                {
                    homeStat[i] = axis.HomingStat;
                    i++;
                }
                return homeStat;
            }

            public int[] AllCheckStop()
            {   /// All stop when all int in array are 0
                int[] stop = new int[6];
                int i = 0;
                foreach (Axis axis in Axes)
                {

                    stop[i] = Convert.ToInt32(axis.MotionStat != 0);
                    i++;
                }
                return stop;
            }

            public void AllMotorOn()
            {
                foreach (Axis axis in Axes)
                {
                    AxisId id = axis.id;
                    axis.MotorOn();
                    //System.Threading.Thread.Sleep(2000);
                }
            }

            public void Disconnect()
            {
                //Timer_AllStat.Stop();
                //Timer_AllStat.Dispose();
                AAController.Disconnect();
            }

            public string StartServer(string path)
            {
                return AAController.StartAACommServer(path);
            }

            public void CloserServer()
            {
                AAController.CloseAACommServer();
            }

            public void CloserServer(bool isForceClose)
            {
                AAController.CloseAACommServer(isForceClose);
            }



            public void AllCheckFaults() // TODO possible Replacement with Timer of all stat or integration in timer
            {
                int i = 1;
                try
                {
                    foreach (Axis axis in Axes)
                    {
                        axis.CheckFault();
                        i <<= 1;
                    }
                }
                catch (Essentium.Control.AAaxisException ex)
                {
                    throw new AAaxisException(ex.ErrorCode, $"Axis: {((AxisMask)i).ToString("F")}");
                }

            }


            public void SerialSend(int toRegister, int fromRegister)
            {
                /// toRegister: AGenData register where data is stored in sender controller
                /// fromRegister: AGenData register where the data is going to be stored in receiver controller
                this.SendMessage($"ASendToCntrlr[{toRegister}] = {fromRegister}");
            }

            #endregion //Methods

            #region CNC_Methods

            public void CNC_DeclareAxes(int CNCAxesMask)
            {
                /// CNCAxesMask[bit0] = A 
                /// CNCAxesMask[bit1] = B 
                /// CNCAxesMask[bit2] = C
                /// CNCAxesMask[bit3] = D 
                //Needs a way to declare which axis are being used.
                if ((CNCAxesMask & (1 << 0)) != 0) CNCAxes.Add(A);
                if ((CNCAxesMask & (1 << 1)) != 0) CNCAxes.Add(B);
                if ((CNCAxesMask & (1 << 2)) != 0) CNCAxes.Add(C);
                if ((CNCAxesMask & (1 << 3)) != 0) CNCAxes.Add(D);
            }

            // CNC RELATED COMMANDS

            public void CNC_Start()
            {
                if (CNCAxes.Count > 0)
                {
                    // Comfigure CNC mode to all involved axes
                    foreach (Axis axis in CNCAxes)
                    {
                        axis.MotorOn();
                        axis.MotionMode = MotionModeType.CNC;
                    }
                    // StartCNCMode
                    this.A.StartMotion();
                }
                else
                {
                    //TODO NEW ERROR for CNC implementation
                    throw new NotImplementedException();
                }
            }

            public int CNC_FeedrateOverride
            {
                /// value is in percentage (0-200)
                get
                {
                    Response = this.SendMessage(string.Format("ACNCAPercents "));
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value >= 0) && (value <= 200))
                    {
                        Response = this.SendMessage(string.Format($"ACNCAPercents, {value}"));
                    }
                }
            }

            public int CNC_Feedrate
            {
                /// Current path velocity, units: mm/s
                /// ReadOnly
                get
                {
                    Response = this.SendMessage(string.Format("ACNCAdPosRef"));
                    return Convert.ToInt32(Response.MsgReceived);
                }
            }

            public int CNC_ActiveFeedrate
            {
                /// Desired path velocity, units: mm/s
                /// ReadOnly
                get
                {
                    Response = this.SendMessage(string.Format("ACNCASpeed"));
                    return Convert.ToInt32(Response.MsgReceived);
                }
            }

            public void CNC_ClearFIFO()
            {
                Response = this.SendMessage(string.Format("ACNCAClear"));
            }

            public void CNC_Pause()
            {
                Response = this.SendMessage(string.Format("ACNCAPause"));
            }

            // TODO CNCAAccel, CNCADecel, CNCAEndSpeed, CNCAAbsTrgt, CNCAPosRef
            // TODO CNCAEmrgDec
            // TODO CNCAJerk
            // TODO CNCAEncRatio // Axis Related

            private bool _CNC_StepMode; // use to force boolean input
            public bool CNC_StepMode
            {
                /// value is in percentage (0-200)
                get
                {
                    Response = this.SendMessage("ACNCAStepMode ");
                    return Convert.ToBoolean(Response.MsgReceived);
                }
                set
                {
                    _CNC_StepMode = value;
                    Response = this.SendMessage($"ACNCAStepMode, {Convert.ToInt32(_CNC_StepMode)}");
                }
            }

            public int CNC_GetFreeSpace()
            {
                Response = this.SendMessage("ACNCAStatus[7]");
                return Convert.ToInt32(Response.MsgReceived);
            }

            public bool CNC_CheckinMotion()
            {
                /// true = In Motion
                Response = this.SendMessage("ACNCAStatus[10]");
                int inMotion = Convert.ToInt32(Response.MsgReceived);
                inMotion &= 0x1;
                return inMotion == 1 ? true : false;
            }
        }
        #endregion CNC_Methods
    }
}

