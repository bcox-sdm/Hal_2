using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Essentium3D.Agito.Core.Features
{
    public class ErrorMapping
    {
        Messenger _messenger;
        Axis _axis;
        int time4EnableDisable = 100;

        #region Properties
        public int currentHead { get; set; }
        /// <summary>
        /// Enable/Disable the error correction/mapping defines its mode (1D, 2D or 3D).
        /// </summary>
        public MapType Type
        {
            get
            {
                return (MapType)_messenger.GetParameter<int>($"MapType", _axis.PortIdChar);
            }
            private set
            {
                _messenger.SetParameter<int>($"MapType", (int)value, _axis.PortIdChar);
            }
        }
        public MapType storedMapType { get; set; }
        /// <summary>
        /// defines which encoder feedback is used as an entry value into the error correction/mapping table
        /// </summary>
        public EncoderFeedback EncoderFeedback_1
        {
            get
            {
                return (EncoderFeedback)_messenger.GetParameter<int>($"MapEncoder[1]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapEncoder[1]", (int)value, _axis.PortIdChar);
            }
        }

        /// <summary>
        /// defines which encoder feedback is used as an entry value into the error correction/mapping table
        /// </summary>
        public EncoderFeedback EncoderFeedback_2
        {
            get
            {
                return (EncoderFeedback)_messenger.GetParameter<int>($"MapEncoder[2]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapEncoder[2]", (int)value, _axis.PortIdChar);
            }
        }

        /// <summary>
        /// defines which encoder feedback is used as an entry value into the error correction/mapping table
        /// </summary>
        public EncoderFeedback EncoderFeedback_3
        {
            get
            {
                return (EncoderFeedback)_messenger.GetParameter<int>($"MapEncoder[3]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapEncoder[3]", (int)value, _axis.PortIdChar);
            }
        }

        /// <summary>
        /// Unit [Counts]. Sets the start position of the corresponding encoder for error mapping.
        /// </summary>
        public int StartPosition_1
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapStartPos[1]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapStartPos[1]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Unit [Counts]. Sets the start position of the corresponding encoder for error mapping.
        /// </summary>
        public int StartPosition_2
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapStartPos[2]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapStartPos[2]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Unit [Counts]. Sets the start position of the corresponding encoder for error mapping.
        /// </summary>
        public int StartPosition_3
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapStartPos[3]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapStartPos[3]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Sets the number of rows in the error map table of the corresponding encoder.
        /// </summary>
        public int NumberOfRows_1
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapLength[1]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapLength[1]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Sets the number of rows in the error map table of the corresponding encoder.
        /// </summary>
        public int NumberOfRows_2
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapLength[2]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapLength[2]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Sets the number of rows in the error map table of the corresponding encoder.
        /// </summary>
        public int NumberOfRows_3
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapLength[3]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapLength[3]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Unit [Counts]. Sets the distance between points for corresponding encoder.
        /// </summary>
        public int Increment_1
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapPosGap[1]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapPosGap[1]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Unit [Counts]. Sets the distance between points for corresponding encoder.
        /// </summary>
        public int Increment_2
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapPosGap[2]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapPosGap[2]", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Unit [Counts]. Sets the distance between points for corresponding encoder.
        /// </summary>
        public int Increment_3
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapPosGap[3]", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapPosGap[3]", (int)value, _axis.PortIdChar);
            }
        }
        public int TableStartIndex
        {
            get
            {
                return (int)_messenger.GetParameter<int>($"MapStartIndex", _axis.PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"MapStartIndex", (int)value, _axis.PortIdChar);
            }
        }
        /// <summary>
        /// Populates the Error map table.
        /// </summary>
        List<double> SetMapTable
        {
            set
            {
                int tableStartIndex = TableStartIndex;

                for (int i = 0; i < value.Count; i++)
                {
                    int tableVal = _axis.ConvertToCounts(value[i]);
                    int tableIndex = tableStartIndex + i;
                    _messenger.SetParameter<int>($"MapTable[" + tableIndex.ToString() + "]", tableVal, _axis.PortIdChar);
                }
            }
        }

        /// <summary>
        /// Takes in a relative value in axis units and adds it to the current value.
        /// Thicker is a negative value, thinner positive.
        /// It ramps changes based on a minumum step value.
        /// </summary>
        public double MapErrOffset
        {
            get
            {
                return _axis.ConvertToUserUnits(_messenger.GetParameter<int>($"MapErrOffset", _axis.PortIdChar));
            }
            set
            {
                // Max amount we can change in one instance.
                double maxErrOffset;
                if (value >= 0)
                    maxErrOffset = .002;
                else
                    maxErrOffset = -.002;

                // calculate the number of steps to get to the desired offset. 
                int iter = (int)Math.Abs(Math.Floor(value / maxErrOffset));

                // Start at current value.
                double errOffsetOutput = _axis.ConvertToUserUnits(_messenger.GetParameter<int>($"MapErrOffset", _axis.PortIdChar));

                for (int i = 0; i < iter; i++)
                {
                    errOffsetOutput += maxErrOffset;
                    _messenger.SetParameter<int>($"MapErrOffset", _axis.ConvertToCounts(errOffsetOutput), _axis.PortIdChar);
                    Thread.Sleep(1);
                }
            }
        }

        #endregion

        public ErrorMapping(Axis axis)
        {
            _axis = axis;
            _messenger = axis.Messenger;
        }


        #region Methods
        /// <summary>
        /// Use 1 for main and 2 for Aux
        /// </summary>
        /// <param name="PortId"></param>
        /// <param name="MainOrAux"></param>
        /// <returns></returns>
        public EncoderFeedback GetEncoderFeedback(PortId PortId, MainOrAux MainOrAux)
        {

            return (EncoderFeedback)((int)PortId * 2 + MainOrAux);

        }

        public void NoErrorMap()
        {
            storedMapType = MapType.NoMapping;

        }
        public int OneD(ErrorMapInputs ErrMapEncoder1, List<double> RowMajorArr)
        {
            if (RowMajorArr.Count != ErrMapEncoder1.NumberOfRows)
                return 0;
            else if (!ErrMapEncoder1.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                Type = MapType.NoMapping;
                Thread.Sleep(time4EnableDisable);

                storedMapType = MapType.Mapping_1D;
                EncoderFeedback_1 = GetEncoderFeedback(ErrMapEncoder1.PortID, ErrMapEncoder1.MainorAux);//ErrMapEncoder1.MapEncoder;
                StartPosition_1 = ErrMapEncoder1.StartPos;
                NumberOfRows_1 = ErrMapEncoder1.NumberOfRows;
                Increment_1 = ErrMapEncoder1.Increment;

                SetMapTable = RowMajorArr;

                //Type = storedMapType; // Enables the map

                return 3;
            }
        }

        /// <summary>
        /// Writes Error Map parameters to controller. Pparameters are expected to be in user units.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="RowMajorArr"></param>
        /// <param name="convertGridtoCnts"></param>
        /// <returns></returns>
        public int TwoD(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> RowMajorArr)
        {
            if (RowMajorArr.Count != (ErrMapEncoder1.NumberOfRows * ErrMapEncoder2.NumberOfRows))
                return 0;
            else if (!ErrMapEncoder1.allValuesSet && !ErrMapEncoder2.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                Type = MapType.NoMapping;
                Thread.Sleep(time4EnableDisable);

                storedMapType = MapType.Mapping_2D;
                EncoderFeedback_1 = GetEncoderFeedback(ErrMapEncoder1.PortID, ErrMapEncoder1.MainorAux);
                StartPosition_1 = ErrMapEncoder1.StartPos;
                NumberOfRows_1 = ErrMapEncoder1.NumberOfRows;
                Increment_1 = ErrMapEncoder1.Increment;

                EncoderFeedback_2 = GetEncoderFeedback(ErrMapEncoder2.PortID, ErrMapEncoder2.MainorAux);
                StartPosition_2 = ErrMapEncoder2.StartPos;
                NumberOfRows_2 = ErrMapEncoder2.NumberOfRows;
                Increment_2 = ErrMapEncoder2.Increment;

                SetMapTable = RowMajorArr;

                //Type = storedMapType; // Enables the map

                return 3;
            }
        }

        /// <summary>
        /// Input in 3D map parameters. If decayThirdDim is true, the third dimension is automatically 
        /// added inside the function based on the ErrMapEncoder3 values.
        /// If decayThirdDim is false, you must pass in the full row major error map table array.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="ErrMapEncoder3"></param>
        /// <param name="RowMajorArr"></param>
        /// <returns></returns>
        public int ThreeD(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, ErrorMapInputs ErrMapEncoder3, List<double> RowMajorArr, int tableStartIndex = 1, bool decayThirdDim = true, bool forTopo = false)
        {
            int enc3RowNum = 1;
            // Take into account if we are recieving the entire 3D error map or just the 2D protion of it. 
            if (!decayThirdDim)
                enc3RowNum = ErrMapEncoder3.NumberOfRows;

            if (!ErrMapEncoder1.allValuesSet && !ErrMapEncoder2.allValuesSet && !ErrMapEncoder3.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                // JJF -- We may need to disable error mapping, set map table, then re-enable mapping to avoid a controller error while switching error maps. See end of routine as well. 
                // JJF -- Disable axis:
                //_axis.Disable();
                //Thread.Sleep(time4EnableDisable);

                Type = MapType.NoMapping;
                Thread.Sleep(time4EnableDisable);

                // If called for topo dont overwrie the storedErrorMap otherwise topo will get turned on anytime we home or prepare machine. 
                if (!forTopo)
                    storedMapType = MapType.Mapping_3D;

                EncoderFeedback_1 = GetEncoderFeedback(ErrMapEncoder1.PortID, ErrMapEncoder1.MainorAux);
                StartPosition_1 = ErrMapEncoder1.StartPos;
                NumberOfRows_1 = ErrMapEncoder1.NumberOfRows;
                Increment_1 = ErrMapEncoder1.Increment;

                EncoderFeedback_2 = GetEncoderFeedback(ErrMapEncoder2.PortID, ErrMapEncoder2.MainorAux);
                StartPosition_2 = ErrMapEncoder2.StartPos;
                NumberOfRows_2 = ErrMapEncoder2.NumberOfRows;
                Increment_2 = ErrMapEncoder2.Increment;

                EncoderFeedback_3 = GetEncoderFeedback(ErrMapEncoder3.PortID, ErrMapEncoder3.MainorAux);
                StartPosition_3 = ErrMapEncoder3.StartPos;
                NumberOfRows_3 = ErrMapEncoder3.NumberOfRows;
                Increment_3 = ErrMapEncoder3.Increment;

                TableStartIndex = tableStartIndex;

                SetMapTable = RowMajorArr;

                // JJF -- Re-Enable
                //_axis.Enable();

                return 3;
            }
        }

        public void Enable()
        {
            _axis.Disable();
            Thread.Sleep(1);
            Type = storedMapType;
            Thread.Sleep(1);
            _axis.Enable();
        }

        public void Disable()
        {
            Disable(1);
        }

        public void Disable(int sleepMs)
        {
            _axis.Disable();
            Thread.Sleep(sleepMs);
            Type = MapType.NoMapping;
            Thread.Sleep(sleepMs);
            _axis.Enable();
        }

        #endregion

    }
}
