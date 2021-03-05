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
        MapType _desiredMapType;
        Axis _axis;
        int time4EnableDisable = 300;

        #region Properties
        /// <summary>
        /// Stores if Topo is enabled so we dont have to query the CNC every time. 
        /// </summary>
        public bool IsTopoEnabled { get; private set; }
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
        /// <summary>
        /// Populates the Error map table.
        /// </summary>
        double[] SetMapTable
        {
            //get
            //{
            //    for (int i = 0; i < value.Length; i++)
            //    {
            //        double tableVal = value[i];
            //        int tableIndex = i + 1;
            //        _messenger.SetParameter<int>($"MapTable[" + tableIndex.ToString() + "]", (int)tableVal, _axis.PortIdChar);
            //    }
            //    return
            //}
            set
            {
                int tableStartIndex = 0;
                // If setting map for tool head 1, strat writing to the 1000 index in the table.
                if (currentHead == 1)
                    tableStartIndex = 999;

                for (int i = 0; i < value.Length; i++)
                {
                    int tableVal = _axis.ConvertToCounts(value[i]);
                    int tableIndex = tableStartIndex + i + 1;
                    _messenger.SetParameter<int>($"MapTable[" + tableIndex.ToString() + "]", tableVal, _axis.PortIdChar);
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
            _desiredMapType = MapType.NoMapping;

        }
        public int OneD(ErrorMapInputs ErrMapEncoder1, double[] RowMajorArr)
        {
            if (RowMajorArr.Length != ErrMapEncoder1.NumberOfRows)
                return 0;
            else if (!ErrMapEncoder1.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                _axis.Disable();
                Thread.Sleep(time4EnableDisable);

                _desiredMapType = MapType.Mapping_1D;
                EncoderFeedback_1 = GetEncoderFeedback(ErrMapEncoder1.PortID, ErrMapEncoder1.MainorAux);//ErrMapEncoder1.MapEncoder;
                StartPosition_1 = ErrMapEncoder1.StartPos;
                NumberOfRows_1 = ErrMapEncoder1.NumberOfRows;
                Increment_1 = ErrMapEncoder1.Increment;

                SetMapTable = RowMajorArr;

                Type = _desiredMapType; // Enables the map

                _axis.Enable();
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
        public int TwoD(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, double[] RowMajorArr)
        {
            if (RowMajorArr.Length != (ErrMapEncoder1.NumberOfRows * ErrMapEncoder2.NumberOfRows))
                return 0;
            else if (!ErrMapEncoder1.allValuesSet && !ErrMapEncoder2.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                _axis.Disable();
                Thread.Sleep(time4EnableDisable);

                _desiredMapType = MapType.Mapping_2D;
                EncoderFeedback_1 = GetEncoderFeedback(ErrMapEncoder1.PortID, ErrMapEncoder1.MainorAux);
                StartPosition_1 = ErrMapEncoder1.StartPos;
                NumberOfRows_1 = ErrMapEncoder1.NumberOfRows;
                Increment_1 = ErrMapEncoder1.Increment;

                EncoderFeedback_2 = GetEncoderFeedback(ErrMapEncoder2.PortID, ErrMapEncoder2.MainorAux);
                StartPosition_2 = ErrMapEncoder2.StartPos;
                NumberOfRows_2 = ErrMapEncoder2.NumberOfRows;
                Increment_2 = ErrMapEncoder2.Increment;

                SetMapTable = RowMajorArr;
                
                Type = _desiredMapType; // Enables the map

                _axis.Enable();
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
        public int ThreeD(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, ErrorMapInputs ErrMapEncoder3, double[] RowMajorArr, bool decayThirdDim = true)
        {
            int enc3RowNum = 1;
            // Take into account if we are recieving the entire 3D error map or just the 2D protion of it. 
            if (!decayThirdDim)
                enc3RowNum = ErrMapEncoder3.NumberOfRows;

            if (RowMajorArr.Length != (ErrMapEncoder1.NumberOfRows * ErrMapEncoder2.NumberOfRows * enc3RowNum))
                return 0;
            else if (!ErrMapEncoder1.allValuesSet && !ErrMapEncoder2.allValuesSet && !ErrMapEncoder3.allValuesSet)
                return 1;
            else if (_axis.IsInMotion)
                return 2;
            else
            {
                _axis.Disable();
                Thread.Sleep(time4EnableDisable);

                _desiredMapType = MapType.Mapping_3D;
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

                if (decayThirdDim)
                {
                    // Currently, this assumes there is only two layers of the 3D map.
                    //  - First layer is the main 2D map.
                    //  - Second layer is all zeros.
                    //  - Any layer more than that will also be initialized t zeros.
                    double[] concatMapTableArr = new double[RowMajorArr.Length * NumberOfRows_3];
                    RowMajorArr.CopyTo(concatMapTableArr, 0);

                    SetMapTable = concatMapTableArr;
                }
                else
                {
                    SetMapTable = RowMajorArr;
                }

                Type = _desiredMapType; // Enables the map

                _axis.Enable();
                return 3;
            }
        }
        
        public void Enable()
        {
            _axis.Disable();
            Thread.Sleep(time4EnableDisable);
            Type = _desiredMapType;
            _axis.Enable();
            Thread.Sleep(time4EnableDisable);
            IsTopoEnabled = true;
        }

        public void Disable()
        {
            _axis.Disable();
            Thread.Sleep(time4EnableDisable);
            Type = MapType.NoMapping;
            _axis.Enable();
            Thread.Sleep(time4EnableDisable);
            IsTopoEnabled = false;
        }

        #endregion

    }
}
