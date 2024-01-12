using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models.Agito
{
    public abstract class ToolheadBase : BaseArgs, IToolhead, IDescribe
    {
        public int ID { get; }
        public IExtruder Extruder => _extruder;
        public IMainAxis X => _x;
        public IMainAxis Y => _y;
        public IMainAxis Z => _z;
        public double[] Offsets { get; set; } = new double[] { 0, 0, 0, 0 };
        public Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        public double Speed => Math.Sqrt(Math.Pow(_x.Velocity, 2) + Math.Pow(_y.Velocity, 2));
        public bool IsInMotion => _x.IsInMotion || _y.IsInMotion || _z.IsInMotion;
        public bool IsHoming => _x.IsHomeInProgress || _y.IsHomeInProgress || _z.IsHomeInProgress;
        public bool IsHomeSuccessful => _x.IsHomeSuccessful && _y.IsHomeSuccessful && _z.IsHomeSuccessful;
        public bool IsCommutating => _x.IsCommutating || _y.IsCommutating || _z.IsCommutating;

        public double G27_P0_1_Z { get; set; }

        protected AgitoExtruder _extruder;

        protected AgitoMainAxis _x;
        protected AgitoMainAxis _y;
        protected AgitoMainAxis _z;

        public double MaxExtruderErrorMMDefault { get; set; }
        public double MaxExtruderErrorMMPrinting { get; set; }
        public IToolheadSettings Settings { get; private set; }

        public ToolheadBase(List<Axis> axes, AgitoExtruder extruder, IToolheadSettings settings)
        {

            Offsets = settings.Offsets;
            Settings = settings ?? throw new Exception($@"Settings cannot be null");
 
            _x = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.X0 || (axis as AgitoMainAxis).ID == AxisId.X1) as AgitoMainAxis;
            _y = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.Y0 || (axis as AgitoMainAxis).ID == AxisId.Y1) as AgitoMainAxis;
            _z = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.Z1) as AgitoMainAxis;
            _extruder = extruder;

            Offsets = settings.Offsets;
            ParkParameters = settings.ParkParameters;
            G27_P0_1_Z = settings.G27_P0_1_Z;
            ID = settings.Id;
            MaxExtruderErrorMMDefault = settings.MaxExtruderErrorMMDefault;
            MaxExtruderErrorMMPrinting = settings.MaxExtruderErrorMMPrinting;
        }


        /// <summary>
        /// Returns Axis by CNC Letter
        /// </summary>
        /// <param name="cncLetter"></param>
        /// <returns></returns>
        protected Axis GetAxisByKey(char cncLetter)
        {
            switch (cncLetter)
            {
                case 'X':
                    return X as Axis;
                case 'Y':
                    return Y as Axis;
                case 'Z':
                    return Z as Axis;
                case 'E':
                    return Extruder as Axis;
                default:
                    return null;
            }
        }
        #region IDescribe

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public override string Describe(string Preface = "") { return $"{Preface} ToolheadBase"; }

        #endregion
    }
}
