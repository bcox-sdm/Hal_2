using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm;

namespace Essentium
{
    namespace Control
    {
        public class Axis : Object
        {
            #region FIELDS
            //public const int SAMPLE_TIME = 61; // (1/16384)= 61 micro seconds
            // TODO find how to pass SendMessage method with optional parameter
            readonly Func<string, AAComm.Shared.MessageType, AAComm.Services.AACommEventArgs> SendMessage;
            public AxisId id;
            private AAComm.Services.AACommEventArgs response;
            readonly string[] motionStatInterpreter = AAComm.Services.ControllerErrorInterpreter.MotionStatTexts;
            public AAComm.Shared.AllStatAxisData AllStatAxisData = new AAComm.Shared.AllStatAxisData();
            #endregion FIELDS

            #region CONSTRUCTOR
            public Axis(AxisId Id_val, Func<string, AAComm.Shared.MessageType, AAComm.Services.AACommEventArgs> SendMessage_Method)
            {
                
                //Pass the reference of the controller sendmessage
                SendMessage = SendMessage_Method;
                
                id = Id_val;
                // Some values should initialize from config and others from user program
                //Accel = 1000000;
                //Decel = 1000000;
                //EmrgDec = 100000;
                //Speed = 100000;
                //RelTrgt = 0; //0 enables absolute position
                //AbsTrgt = 0;
                //Jerk = JerkType.No_Jerk;
                //Ratio = -1;
                //this.MotorOff();
            }
            #endregion //Constructor

            #region INTERNAL_ERROR_MANAGAMENT
            public AAComm.Services.AACommEventArgs Response
            {
                get { return response; }
                set
                {
                    if (value.IsError)
                    {
                        int errorCode = AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorCodeFromErrorString(value.MsgReceived);
                        string errorDescription = AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(errorCode);
                        throw new Exception($"Error in Message: {value.MsgSent}, Response: {errorDescription}");
                    }
                    response = value;
                }
            }
            #endregion

            #region PARAMETERS
            public double UserUnits
            {
                /// Specify the user units per unit of encoder count
                get
                {
                    Response = this.SendMessage($"{(char)this.id}UsrUnits", AAComm.Shared.MessageType.Regular);
                    return (Convert.ToDouble(Response.MsgReceived) / 65536);
                }
                set
                {
                    int _userUnits = (int)(value * 65536);
                    if ((_userUnits >= 1) && (_userUnits <= 2147483647))
                    {
                        Response = this.SendMessage($"{(char)this.id}UsrUnits, {_userUnits}", AAComm.Shared.MessageType.Regular);
                    }
                    else
                        throw new FieldAccessException($"User Units assigned to Axis {(char)this.id} is out of range: 1>={_userUnits}<=2,147,483,647");
                }
            }

            public int EncoderResolution
            {
                /// For Rotary: is counts per revolution, For Linear: counts per electrical cycle.
                /// Used to determine pattern of voltage applied to the motor phases
                get
                {
                    Response = this.SendMessage($"{(char)this.id}EncRes", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
            }
            public int Ratio
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}MasterFact", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value >= -100) && (value <= 100))
                    {
                        Response = this.SendMessage($"{(char)this.id}MasterFact, {(int)value * 65536}", AAComm.Shared.MessageType.Regular);
                    }
                }
            }

            public int Pos
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}Pos", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
            }

            public JerkType Jerk
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}Jerk", AAComm.Shared.MessageType.Regular);
                    return (JerkType)Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    Response = this.SendMessage($"{(char)this.id}Jerk = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public MotionModeType MotionMode
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}MotionMode", AAComm.Shared.MessageType.Regular);
                    return (MotionModeType)Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    this.StopMotion();
                    Response = this.SendMessage($"{(char)this.id}MotionMode = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public OperationModeType OperationMode
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}OperationMode", AAComm.Shared.MessageType.Regular);
                    return (OperationModeType)Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    this.MotorOff();
                    Response = this.SendMessage($"{(char)this.id}OperationMode = {(int)value}", AAComm.Shared.MessageType.Regular);
                }

            }

            public int Accel
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}Accel", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value > 0) && (value <= int.MaxValue))
                        Response = this.SendMessage($"{(char)this.id}Accel = {(int)value}", AAComm.Shared.MessageType.Regular);
                }

            }

            public int Decel
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}Decel", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value > 0) && (value <= int.MaxValue))
                        Response = this.SendMessage($"{(char)this.id}Decel = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public int EmrgDec
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}EmrgDec", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value > 0) && (value <= int.MaxValue))
                        Response = this.SendMessage($"{(char)this.id}EmrgDec = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public int Speed
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}Speed", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value >= int.MinValue) && (value <= int.MaxValue))
                        Response = this.SendMessage($"{(char)this.id}Speed = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public int CNCEncoderRatio
            {
                get
                {
                    //ACNCAEncRatio = 256
                    //BCNCAEncRatio = 256
                    Response = this.SendMessage($"{(char)this.id}CNCAEncRatio", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    if ((value >= int.MinValue) && (value <= int.MaxValue))
                        Response = this.SendMessage($"{(char)this.id}CNCAEncRatio = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public MotionParamsType MotionParameters
            {
                get
                {
                    MotionParamsType motionParams;
                    motionParams.accel = Accel;
                    motionParams.decel = Decel;
                    motionParams.emrgDecel = EmrgDec;
                    motionParams.speed = Speed;
                    motionParams.jerk = Jerk;
                    return motionParams;
                }
                set
                {
                    Accel = value.accel;
                    Decel = value.decel;
                    EmrgDec = value.emrgDecel;
                    Speed = value.speed;
                    Jerk = value.jerk;
                }
            }


            public int RelTrgt
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}RelTrgt", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    Response = this.SendMessage($"{(char)this.id}RelTrgt = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public int AbsTrgt
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}AbsTrgt", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                }
                set
                {
                    Response = this.SendMessage($"{(char)this.id}AbsTrgt = {(int)value}", AAComm.Shared.MessageType.Regular);
                }
            }

            public int MotionStat
            {
                // TODO Implement MotionStat with Flags instead of int
                get
                {
                    Response = this.SendMessage($"{(char)this.id}MotionStat", AAComm.Shared.MessageType.Regular);
                    //MotionStatType motionStat = new MotionStatType(); ;
                    //motionStat.code = 
                    //if (motionStat.code < 0 || motionStat.code > 15)
                    //    throw new Exception($"MotionStat Error: Unknown Code {motionStat.code}, message received: {Response.MsgReceived}");
                    //motionStat.description = motionStatInterpreter[motionStat.code];
                    return Convert.ToInt32(Response.MsgReceived);
                }

            }

            public int HomingStat
            {
                get
                {
                    Response = this.SendMessage($"{(char)this.id}HomingStat", AAComm.Shared.MessageType.Regular);
                    return Convert.ToInt32(Response.MsgReceived);
                    // TODO MISSING ENUM FOR HOMESTAT OPTINS
                }
            }
            #endregion //parameters

            #region AAMETHODS

            public void StartMotion()
            {
                Response = this.SendMessage($"{(char)this.id}Begin", AAComm.Shared.MessageType.Regular);
            }

            public void StopMotion()
            {
                Response = this.SendMessage($"{(char)this.id}Stop", AAComm.Shared.MessageType.Regular);
            }

            public void MotorOn()
            {
                Response = this.SendMessage($"{(char)this.id}MotorOn = 1", AAComm.Shared.MessageType.Regular);
            }

            public void MotorOff()
            {
                Response = this.SendMessage($"{(char)this.id}MotorOn = 0", AAComm.Shared.MessageType.Regular);
            }

            public int StartHome(bool NoWait = false)
            {
                this.StopMotion();
                Response = this.SendMessage($"{(char)this.id}HomingOn = 1", AAComm.Shared.MessageType.Regular);
                if (NoWait)
                    return 0;
                this.WaitHome();
                return this.HomingStat;
            }

            public void WaitHome()
            {
                Response = this.SendMessage($"{(char)this.id}HomingOn", AAComm.Shared.MessageType.Regular);
                int home = Convert.ToInt32(Response.MsgReceived);
                while (CheckHome() != 0) { }
            }

            public int CheckHome()
            {
                Response = this.SendMessage($"{(char)this.id}HomingOn", AAComm.Shared.MessageType.Regular);
                return Convert.ToInt32(Response.MsgReceived);
            }

            
            

            public void SetPosition(int counts)
            {
                /// Given in counts
                Response = this.SendMessage($"{(char)this.id}SetPosition,{counts}", AAComm.Shared.MessageType.Regular);
            }



            public void CheckFault()
            {
                Response = this.SendMessage($"{(char)this.id}ConFlt", AAComm.Shared.MessageType.Regular);
                uint errorCode = Convert.ToUInt32(Response.MsgReceived);
                if (errorCode != 0)
                    throw new Essentium.Control.AAaxisException(errorCode);
            }

            public void StartCommutation()
            {
                Response = this.SendMessage($"{(char)this.id}ComtMode = 1282", AAComm.Shared.MessageType.Regular);
            }
            
            #endregion //AAmethods

            #region  ESSENTIUM_METHODS
            public void MoveRelative(int distance)//, int Speed, int Accel, int Decel, int EmrgDec, JerkType jerk)
            {
                //Make sure correct config
                if (this.MotionMode != MotionModeType.PTP)
                    this.MotionMode = MotionModeType.PTP;

                //Config Move
                this.RelTrgt = distance;

                //Start Motion
                this.MotorOn();
                this.StartMotion();
            }

            public void MoveRelative(int distance, MotionParamsType motionParam)
            {
                MotionParameters = motionParam;
                this.MoveRelative(distance);
            }

            public void MoveAbsolute(int position)//, int Speed, int Accel, int Decel, int EmrgDec, JerkType jerk)
            {
                //Make sure correct config
                if (this.MotionMode != MotionModeType.PTP)
                    this.MotionMode = MotionModeType.PTP;

                //Config Move
                this.RelTrgt = 0;
                this.AbsTrgt = position;

                //Start Motion
                this.MotorOn();
                System.Threading.Thread.Sleep(100);
                this.StartMotion();
            }

            public void MoveAbosulte(int position, MotionParamsType motionParam)
            {
                try
                {
                    MotionParameters = motionParam;
                    this.MoveAbsolute(position);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.ToString() + ": Error at Motion Absolute");
                }
               
            }


            public void JogVelocity(int velocity)//, int Speed, int Accel, int Decel, int EmrgDec, JerkType jerk)
            {
                //Make sure correct config\
                if (this.MotionMode != MotionModeType.Jog)
                    this.MotionMode = MotionModeType.Jog;

                //Config Move
                this.Speed = velocity;

                //Start Motion
                this.MotorOn();
                this.StartMotion();
            }

            public void JogVelocity(int velocity, MotionParamsType motionParams)
            {
                MotionParameters = motionParams;
                this.JogVelocity(velocity);
            }


            public bool WaitMotorStop()
            {
                int status = this.MotionStat;
                while (status != 0)
                {
                    if (status == -1)
                    {
                        this.MotorOff();
                        return true;
                    }
                    status = this.MotionStat;
                }
                return false;
            }

            /*{public void SetMotionParams(MotionParams motionParams, JerkType jerk)
                //if default == 0 is ignored
                Speed = motionParams.speed;
                Accel = motionParams.accel;
                Decel = motionParams.decel;
                EmrgDec = motionParams.emrgDecel;
                Jerk = jerk;
            }*/

            public void StartGearMode()
            {
                MotionMode = MotionModeType.Gear_Ind;
                OperationMode = OperationModeType.Position;
                this.MotorOn();
                this.StartMotion();
            }

            #endregion //Essentium_Methods

        }
    }
    
}
