using Essentium3D.Agito;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Hse240;
using Essentium3D.Agito.Domain.Utilities;
using System.IO;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Net;
using System.Diagnostics;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.Framework.ModelLibrary.Printer.Client;


namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    /// <summary>
    /// Use for methods that are common to multiple machines but not necessary for representing a generic FDM machine
    /// We can treat this as a "helper" class. 
    /// </summary>
    public abstract class HseCommon : HseBase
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

        public override TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }
        public BedFindParametersType BedFindParameters { get; protected set; }

        #endregion Properties

        #region Constructor

        public HseCommon()
        {

        }

        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public

        public void TopoDataWrite(int toolHead = 0)
        {
            // All code is generic  except for the configFilePath and the HSEFileNames
            var ErrMapInptsXAxis = new ErrorMapInputs();
            var ErrMapInptsYAxis = new ErrorMapInputs();
            var ErrMapInptsZAxis = new ErrorMapInputs();

            // Deserialize Json to read any updated map values.
            BedFindParametersType currentBedFindParams = JsonConvert.DeserializeObject<BedFindParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.BEDFIND_PARAMS}"));

            ErrMapInptsXAxis.PortID = _toolHeads[toolHead]._x.PortId;
            ErrMapInptsXAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsXAxis.StartPos = _toolHeads[toolHead]._x.ConvertToCounts(_toolHeads[toolHead].MappingXStart);
            ErrMapInptsXAxis.NumberOfRows = BedFindParameters.GridN[0];
            ErrMapInptsXAxis.Increment = _toolHeads[toolHead]._x.ConvertToCounts(BedFindParameters.IncrementX);

            ErrMapInptsYAxis.PortID = _toolHeads[toolHead]._y.PortId;
            ErrMapInptsYAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsYAxis.StartPos = _toolHeads[toolHead]._y.ConvertToCounts(BedFindParameters.MappingGridStartY);
            ErrMapInptsYAxis.NumberOfRows = BedFindParameters.GridN[1];
            ErrMapInptsYAxis.Increment = _toolHeads[toolHead]._y.ConvertToCounts(BedFindParameters.IncrementY);

            ErrMapInptsZAxis.PortID = _toolHeads[toolHead]._z.PortId;
            ErrMapInptsZAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsZAxis.StartPos = 0;
            ErrMapInptsZAxis.NumberOfRows = 2;
            ErrMapInptsZAxis.Increment = _toolHeads[toolHead]._z.ConvertToCounts(BedFindParameters.ZTopoDisipationPos);

            List<float[]> headMap;

            // The trigger distance was already taken care of when storing the map in the Json, do not reapply. 
            if (toolHead == 0)
                headMap = currentBedFindParams.BedMapResultsH0;
            else if (toolHead == 1)
                headMap = currentBedFindParams.BedMapResultsH1;
            else
            {
                Logger.WriteLine("Invalid head chosen for Topo write.");
                return;
            }

            // Account for the second layer of the grid with the size of the array.
            double[] planarGrid = new double[headMap.Count];

            // Remember to TEST that how we store the matrix to the Json matches how we read it in and write to the controller. 
            int ii = 0;
            foreach (float[] point in headMap)
            {
                // Store only the Z value in the grid.
                planarGrid[ii] = point[2];
                ii++;
            }


            // Send the grid values to the controller. 
            // int errMapWriteState = _currentToolhead._z.ErrorMap.TwoD(ErrMapInptsXAxis, ErrMapInptsYAxis, planarGrid);
            int errMapWriteState = _currentToolhead._z.ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, planarGrid.ToList());
            if (errMapWriteState == 0)
                Logger.WriteLine("number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapWriteState == 1)
                Logger.WriteLine("All values for error map were not properly defined.");
            if (errMapWriteState == 2)
                Logger.WriteLine("Axis still in motion when trying to write parameters.");
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #region Private

        private TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(Controller101_Registers.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteLine("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }

        private void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 0);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 0);
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 1);
            }
        }

        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

    #region Types
    
    public class BedFindParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_X_Pos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_Y_Pos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_Z_Pos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouchMinZ { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelingErrorLimit { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MaxBedLevelingIterations { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelingZSpeed { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelingXYSpeed { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelingZSafeDistance { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MaxZOffsetLimit { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MaxPhaseLimit { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartY { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartZ { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double IncrementX { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double IncrementY { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int[] GridN { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double ZTopoDisipationPos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double MappingMinZ { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelMinZ { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool isT0_TopoEnabled { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool isT1_TopoEnabled { get; set; }
        [JsonProperty(Required = Required.Always)]
        public float[] z1ScrewCrdnts { get; set; }
        [JsonProperty(Required = Required.Always)]
        public float[] z2ScrewCrdnts { get; set; }
        [JsonProperty(Required = Required.Always)]
        public float[] z3ScrewCrdnts { get; set; }
        [JsonProperty(Required = Required.Always)]
        public float[] h0inScrewCrdnts { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<float[]> BedLevelPoints { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<float[]> BedLevelResults { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<float[]> BedMapResultsH0 { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<float[]> BedMapResultsH1 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double HozzleTemp { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
    new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
    {
    };
    }

    #endregion Types
}
