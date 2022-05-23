using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public abstract class BedMapResultSettingsBase<T> : HseSerializableSettings<T>, IBedMapResultSettingsHse where T : class, ISerializableSettings, new()
    {
        /// <summary>
        /// Stores BedMap results for T0
        /// </summary>
        public abstract List<double[]> BedMapResultsT0 { get; set; }

        /// <summary>
        /// Stores BedMap results for T1
        /// </summary>
        public abstract List<double[]> BedMapResultsT1 { get; set; }

        #region Methods

        //private static List<double[]> GetBedMapResultsT0()
        //{
        //    return new List<double[]>()
        //    {
        //        new double[]{50.0, 30.0,  0  },
        //        new double[]{50.0, 120.0, 0  },
        //        new double[]{50.0, 210.0, 0  },
        //        new double[]{50.0, 300.0, 0  },
        //        new double[]{50.0, 390.0, 0  },
        //        new double[]{50.0, 480.0, 0  },
        //        new double[]{140.0, 30.0, 0  },
        //        new double[]{140.0, 120.0, 0  },
        //        new double[]{140.0, 210.0, 0  },
        //        new double[]{140.0, 300.0, 0  },
        //        new double[]{140.0, 390.0, 0  },
        //        new double[]{140.0, 480.0, 0  },
        //        new double[]{230.0, 30.0, 0  },
        //        new double[]{230.0, 120.0, 0  },
        //        new double[]{230.0, 210.0, 0  },
        //        new double[]{230.0, 300.0, 0  },
        //        new double[]{230.0, 390.0, 0  },
        //        new double[]{230.0, 480.0, 0  },
        //        new double[]{320.0, 30.0, 0  },
        //        new double[]{320.0, 120.0, 0  },
        //        new double[]{320.0, 210.0, 0  },
        //        new double[]{320.0, 300.0, 0  },
        //        new double[]{320.0, 390.0, 0  },
        //        new double[]{320.0, 480.0, 0  },
        //        new double[]{410.0, 30.0, 0  },
        //        new double[]{410.0, 120.0, 0  },
        //        new double[]{410.0, 210.0, 0  },
        //        new double[]{410.0, 300.0, 0  },
        //        new double[]{410.0, 390.0, 0  },
        //        new double[]{410.0, 480.0, 0  },
        //        new double[]{500.0, 30.0, 0  },
        //        new double[]{500.0, 120.0, 0  },
        //        new double[]{500.0, 210.0, 0  },
        //        new double[]{500.0, 300.0, 0  },
        //        new double[]{500.0, 390.0, 0  },
        //        new double[]{500.0, 480.0, 0  },
        //        new double[]{590.0, 30.0, 0  },
        //        new double[]{590.0, 120.0, 0  },
        //        new double[]{590.0, 210.0, 0  },
        //        new double[]{590.0, 300.0, 0  },
        //        new double[]{590.0, 390.0, 0  },
        //        new double[]{590.0, 480.0, 0  },
        //        new double[]{680.0, 30.0, 0  },
        //        new double[]{680.0, 120.0, 0  },
        //        new double[]{680.0, 210.0, 0  },
        //        new double[]{680.0, 300.0, 0  },
        //        new double[]{680.0, 390.0, 0  },
        //        new double[]{680.0, 480.0, 0  }
        //    };
        //}

        //private static List<double[]> GetBedMapResultsT1()
        //{
        //    return new List<double[]>() {
        //        new double[]{215.0, 30.0,  0 },
        //        new double[]{215.0, 120.0, 0 },
        //        new double[]{215.0, 210.0, 0 },
        //        new double[]{215.0, 300.0, 0 },
        //        new double[]{215.0, 390.0, 0 },
        //        new double[]{215.0, 480.0, 0 },
        //        new double[]{305.0, 30.0,  0 },
        //        new double[]{305.0, 120.0, 0 },
        //        new double[]{305.0, 210.0, 0 },
        //        new double[]{305.0, 300.0, 0 },
        //        new double[]{305.0, 390.0, 0 },
        //        new double[]{305.0, 480.0, 0 },
        //        new double[]{395.0, 30.0,  0 },
        //        new double[]{395.0, 120.0, 0 },
        //        new double[]{395.0, 210.0, 0 },
        //        new double[]{395.0, 300.0, 0 },
        //        new double[]{395.0, 390.0, 0 },
        //        new double[]{395.0, 480.0, 0 },
        //        new double[]{485.0, 30.0,  0 },
        //        new double[]{485.0, 120.0, 0 },
        //        new double[]{485.0, 210.0, 0 },
        //        new double[]{485.0, 300.0, 0 },
        //        new double[]{485.0, 390.0, 0 },
        //        new double[]{485.0, 480.0, 0 },
        //        new double[]{575.0, 30.0,  0 },
        //        new double[]{575.0, 120.0, 0 },
        //        new double[]{575.0, 210.0, 0 },
        //        new double[]{575.0, 300.0, 0 },
        //        new double[]{575.0, 390.0, 0 },
        //        new double[]{575.0, 480.0, 0 },
        //        new double[]{665.0, 30.0,  0 },
        //        new double[]{665.0, 120.0, 0 },
        //        new double[]{665.0, 210.0, 0 },
        //        new double[]{665.0, 300.0, 0 },
        //        new double[]{665.0, 390.0, 0 },
        //        new double[]{665.0, 480.0, 0 },
        //        new double[]{755.0, 30.0,  0 },
        //        new double[]{755.0, 120.0, 0 },
        //        new double[]{755.0, 210.0, 0 },
        //        new double[]{755.0, 300.0, 0 },
        //        new double[]{755.0, 390.0, 0 },
        //        new double[]{755.0, 480.0, 0 },
        //        new double[]{845.0, 30.0,  0 },
        //        new double[]{845.0, 120.0, 0 },
        //        new double[]{845.0, 210.0, 0 },
        //        new double[]{845.0, 300.0, 0 },
        //        new double[]{845.0, 390.0, 0 },
        //        new double[]{845.0, 480.0, 0 },
        //    };
        //}

        #endregion Methods
    }
}
