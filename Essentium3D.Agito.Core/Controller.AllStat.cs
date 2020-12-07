using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {

        /// <summary>
        /// True if there is an user program error, useful to avoid multiple exceptions
        /// </summary>
        public bool UserProgramError { get; private set; }

        /// <summary>
        /// Reset all error flags to false:
        /// UserProgramError
        /// AxesError
        /// </summary>
        public void ResetLatchedErrors()
        {
            UserProgramError = false;
            AxesError = false;
            Messenger.ResetLatchedErrors();
        }


        /// <summary>
        /// Request AllStat to Agito controller 
        /// </summary>
        public void RequestAllStat()
        {
            if (this.IsConnected)
            {
                if (Messenger.MessageMode == SyncMode.SYNC & this.IsConnected)
                {
                    if (DefaultConfiguration.UseSingleAxesAllStat ?? false)
                    {
                        // All Axes AllStat
                        foreach (Axis axis in AxesList)
                        {
                            AACommEventArgs response = Messenger.SendMessage(new AACommMessage($"AAllStat[{GetSingleAxisMask(axis.PortId)}],{(int)GroupMask.All}", MessageType.Continuous, AAComm.Shared.TimeoutMs.Default));
                            // TODO AIdentity[25] gives the 127 hardcode 
                            AllStat = new AllStatInterpreter(127)
                            .ParseAllStatData(GetSingleAxisMask(axis.PortId),
                                Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                                (int)GroupMask.All,
                                response.MsgReceived);
                            switch (axis.PortId)
                            {
                                case PortId.A:
                                    LoadAxisData(AllStat.A, axis);
                                    break;
                                case PortId.B:
                                    LoadAxisData(AllStat.B, axis);
                                    break;
                                case PortId.C:
                                    LoadAxisData(AllStat.C, axis);
                                    break;
                                case PortId.D:
                                    LoadAxisData(AllStat.D, axis);
                                    break;
                                case PortId.E:
                                    LoadAxisData(AllStat.E, axis);
                                    break;
                                case PortId.F:
                                    LoadAxisData(AllStat.F, axis);
                                    break;
                                case PortId.G:
                                    LoadAxisData(AllStat.G, axis);
                                    break;
                                case PortId.H:
                                    LoadAxisData(AllStat.H, axis);
                                    break;
                                case PortId.None:
                                    break;
                                default:
                                    break;
                            }
                            if (this.AxesList[0].PortId == axis.PortId)
                                LoadControllerData(AllStat);
                        }
                    }
                    else
                    {
                        // Single Axes AllStat
                        AACommEventArgs response = Messenger.SendMessage(new AACommMessage($"AAllStat[{GetAxesMask()}],{(int)GroupMask.All}", MessageType.Continuous, AAComm.Shared.TimeoutMs.Default));
                        AllStat = new AllStatInterpreter(127)
                            .ParseAllStatData(GetAxesMask(),
                                Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                                (int)GroupMask.All,
                                response.MsgReceived); ;
                        DefragmentAllStat();
                    }

                    /*
                    if (!CheckAxesConnected() & !AxesError & this.IsConnected)
                    {
                        AxesError = true;
                        StringBuilder sb = new StringBuilder();
                        AxesList.FindAll(a => a.ConnectionStatus != CiStatus_1.CONNECTED).ForEach(a => sb.Append(a.CNCName + ", "));
                        OnAxesErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.AXES_CONNECTION_ERROR, $"{sb}"));
                        throw new AgitoException(AgitoWrapperErrorCodes.AXES_CONNECTION_ERROR, $"{ sb }");
                    }
                    */

                    if (CheckAxesErrors() & !AxesError & this.IsConnected)
                    {
                        AxesError = true;
                        StringBuilder sb = new StringBuilder();
                        AxesList.FindAll(a => a.StatusParams.ConFlt != ConFlt.NO_FAULT).ForEach(a => sb.Append($"{a.CNCName}.{a.StatusParams.ConFlt}, "));
                        OnAllStatErrorEvent($"{AgitoWrapperErrorCodes.AXES_ERRORS}\n {sb}");
                    }

                    IsAllStatValid = true;

                    // TODO: check Axis Limits
                }
                else
                {
                    IsAllStatValid = false;
                }
            }
            else
            {
                IsAllStatValid = false;
            }
        }

        /// <summary>
        /// Extract AllStat data
        /// </summary>
        public void DefragmentAllStat()
        {
            FieldInfo[] allStatFields = AllStat.GetType().GetFields();
            LoadControllerData(AllStat);
            //LoadCNCAData(AllStat, CNCA); Not Used
            
            foreach (Axis axis in AxesList)
            {
                var allStatAxisData = allStatFields.FirstOrDefault(data => data.Name.ToString() == axis.PortId.ToString());
                LoadAxisData((AllStatAxisData)allStatAxisData.GetValue(AllStat), axis);
            }

            //TODO: Get Controller Data
            //TODO: Error Management
        }

        private void LoadControllerData(AllStatData allStat)
        {
            AllStatAxisData controllerData;


            switch (this.AxesList[0].PortId)
            {
                case PortId.A:
                    controllerData = AllStat.A;
                    break;
                case PortId.B:
                    controllerData = AllStat.B;
                    break;
                case PortId.C:
                    controllerData = AllStat.C;
                    break;
                case PortId.D:
                    controllerData = AllStat.D;
                    break;
                case PortId.E:
                    controllerData = AllStat.E;
                    break;
                case PortId.F:
                    controllerData = AllStat.F;
                    break;
                case PortId.G:
                    controllerData = AllStat.G;
                    break;
                case PortId.H:
                    controllerData = AllStat.H;
                    break;
                case PortId.None:
                default:
                    throw new AgitoException(AgitoWrapperErrorCodes.NO_PORTS_CONNECTED, "Not possible to Extract Controller AllStat");

            }

            this.FIFOmanager.Status[0] = controllerData.FifoStatus_1;
            this.FIFOmanager.Status[1] = controllerData.FifoStatus_2;
            this.FIFOmanager.Status[2] = controllerData.FifoStatus_3;
            this.FIFOmanager.Status[3] = controllerData.FifoStatus_4;
            this.FIFOmanager.Status[4] = controllerData.FifoStatus_5;

            this.ProgError = new List<int>
            {
                controllerData.ProgErr_1,
                controllerData.ProgErr_2,
                controllerData.ProgErr_3,
                controllerData.ProgErr_4,
                controllerData.ProgErr_5,
                controllerData.ProgErr_6,
                controllerData.ProgErr_7,
                controllerData.ProgErr_8
            };

            if(this.ProgError.Any(pe => pe != 0) & this.UserProgramError == false)
            {
                this.UserProgramError = true;
                StringBuilder sb = new StringBuilder();
                var pair = ProgError.Select((Value, Index) => (Value, Index))
                 .Single(p => p.Value != 0);
                sb.AppendLine($"Error in Task {pair.Index-1}: {ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(pair.Value)}");
                OnAllStatErrorEvent(sb.ToString());
            }

            this.ProgStatus[0] = controllerData.ProgStat_1;
            this.ProgStatus[1] = controllerData.ProgStat_2;
            this.ProgStatus[2] = controllerData.ProgStat_3;
            this.ProgStatus[3] = controllerData.ProgStat_4;
            this.ProgStatus[4] = controllerData.ProgStat_5;
            this.ProgStatus[5] = controllerData.ProgStat_6;
            this.ProgStatus[6] = controllerData.ProgStat_7;
            this.ProgStatus[7] = controllerData.ProgStat_8;

            this.Time = controllerData.Time;

            LoadCNCAData(controllerData, this.CNCA);

        }

        /// <summary>
        /// Loads Allstat data from requested <paramref name="axis"/>
        /// </summary>
        /// <param name="axisData"></param>
        /// <param name="axis"></param>
        private void LoadAxisData(AllStatAxisData axisData, Axis axis)
        {


            if (axis != null)
            {
                // Stats Params
                axis.StatusParams.CIStatus[0] = axisData.CiStatus_1;
                axis.StatusParams.CIStatus[1] = axisData.CiStatus_2;
                axis.StatusParams.CIStatus[2] = axisData.CiStatus_3;
                axis.StatusParams.CIStatus[3] = axisData.CiStatus_4;
                axis.StatusParams.CIStatus[4] = axisData.CiStatus_5;
                axis.StatusParams.CIStatus[5] = axisData.CiStatus_6;
                axis.StatusParams.CIStatus[6] = axisData.CiStatus_7;
                axis.StatusParams.ComtStatus[0] = axisData.ComtStatus_1;
                axis.StatusParams.ConFlt = (ConFlt)axisData.ConFlt;
                axis.StatusParams.HomingStat = (HomingStatType)axisData.HomingStat;
                axis.StatusParams.InTargetStat = (InTargetStatType)axisData.InTargetStat;
                axis.StatusParams.LimitStat = (LimitStatType)axisData.LimitStat;
                axis.StatusParams.MotionReason = (MotionReasonType)axisData.MotionReason;
                axis.StatusParams.MotionSamples[0] = axisData.MotionSamples_1;
                axis.StatusParams.MotionSamples[1] = axisData.MotionSamples_2;
                axis.StatusParams.MotionSamples[2] = axisData.MotionSamples_3;
                axis.StatusParams.MotionStat = (MotionStatType)axisData.MotionStat;
                axis.StatusParams.MotorOn = (ON_OFF)axisData.MotorOn;
                axis.StatusParams.MotorTemp = axisData.MotorTemp;
                axis.StatusParams.PwrTemp = axisData.PwrTemp;
                axis.StatusParams.ScheduleSet = axisData.ScheduleSet;
                axis.StatusParams.StatReg = (StatReg)axisData.StatReg;

                //axisData.UserParam_1-5

                // Voltage Parameters
                axis.VoltageParams.Va = axisData.Va;
                axis.VoltageParams.Vb = axisData.Vb;
                axis.VoltageParams.Vc = axisData.Vc;
                axis.VoltageParams.VBus = axisData.VBus;
                axis.VoltageParams.VLogic = axisData.VLogic;

                // Current Params
                axis.CurrentParams.CurrRef = axisData.CurrRef;

                // IO Ports
                //axis.DInPort = axisData.DInPort;
                //axis.AInPort[0] = axisData.AInPort_1;
                //axis.AInPort[1] = axisData.AInPort_2;
                //axis.AInPort[2] = axisData.AInPort_3;
                //axis.AInPort[3] = axisData.AInPort_4;

                // Position Parameters
                axis.PositionParams.Pos = axis.ConvertToUserUnits(axisData.Pos);
                axis.PositionParams.PosError = axis.ConvertToUserUnits(axisData.PosErr);
                axis.PositionParams.PosRef = axis.ConvertToUserUnits(axisData.PosRef);

                // Velocity Parameters
                axis.VelocityParams.DPosRef = axis.ConvertToUserUnits(axisData.dPosRef);
                axis.VelocityParams.VelError = axis.ConvertToUserUnits(axisData.VelErr);
                axis.VelocityParams.VelRef = axis.ConvertToUserUnits(axisData.VelRef);
                axis.VelocityParams.Vel[0] = axis.ConvertToUserUnits(axisData.Vel_1);
                axis.VelocityParams.Vel[1] = axis.ConvertToUserUnits(axisData.Vel_2);
                axis.VelocityParams.Vel[2] = axis.ConvertToUserUnits(axisData.Vel_3);
                axis.VelocityParams.Vel[3] = axis.ConvertToUserUnits(axisData.Vel_4);

                // Current Parameters
                axis.CurrentParams.Ia = axisData.Ia;
                axis.CurrentParams.Ib = axisData.Ib;
                axis.CurrentParams.Id = axisData.Id;
                axis.CurrentParams.Iq = axisData.Iq;
                axis.CurrentParams.MotorCurr = axisData.MotorCurr;

                //axisData.LockCntr
                //axisData.LockEn
                //axisData.LockVal

            }
        }

        /// <summary>
        /// Function used on AllStat. Calculates the mask that represent the connected axes.
        /// </summary>
        /// <returns></returns>
        private int GetAxesMask()
        {
            int axesMask = 0;
            foreach (Axis axis in AxesList)
            {
                axesMask |= GetSingleAxisMask(axis.PortId);
            }
            return axesMask;
        }

        /// <summary>
        /// Returns the mask used for AllStat calls
        /// </summary>
        /// <param name="portId"></param>
        /// <returns></returns>
        private int GetSingleAxisMask(PortId portId)
        {
            return (0x1 << (int)(portId - PortId.A));
        }

        /// <summary>
        /// Loads AllStat data related to CNCA
        /// </summary>
        /// <param name="allStatData"></param>
        /// <param name="cncA"></param>
        private void LoadCNCAData(AllStatAxisData allStatData, CNC cncA)
        {
            if (cncA != null)
            {

                //Status 
                cncA.Parameters.Status_1 = allStatData.CNCAStatus_1;
                cncA.Parameters.Status_2 = allStatData.CNCAStatus_2;
                cncA.Parameters.Status_3 = allStatData.CNCAStatus_3;
                cncA.Parameters.Status_4 = allStatData.CNCAStatus_4;
                cncA.Parameters.Status_5 = allStatData.CNCAStatus_5;
                cncA.Parameters.Status_6 = allStatData.CNCAStatus_6;
                cncA.Parameters.Status_7 = allStatData.CNCAStatus_7;
                cncA.Parameters.Status_8 = allStatData.CNCAStatus_8;
                cncA.Parameters.Status_9 = allStatData.CNCAStatus_9;
                cncA.Parameters.Status_10 = allStatData.CNCAStatus_10;
                cncA.Parameters.Status_11 = allStatData.CNCAStatus_11;
                cncA.Parameters.Status_12 = allStatData.CNCAStatus_12;

                //Vector data
                cncA.Parameters.DPosRef = allStatData.CNCAdPosRef;
                cncA.Parameters.PosRef = allStatData.CNCAPosRef;
            }
        }
    }
}
