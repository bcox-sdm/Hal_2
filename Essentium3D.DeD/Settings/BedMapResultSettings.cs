using Common.Config;
using Essentium3D.Hse.Settings.Features;
using System.Collections.Generic;

namespace Essentium3D.DeD.Settings
{
    public class BedMapResultSettings : BedMapResultSettingsBase<BedMapResultSettings>
    {
        /// <summary>
        /// Stores BedMap results for T0
        /// </summary>
        public override List<double[]> BedMapResultsT0 { get; set; } = GetBedMapResultsT0();

        #region Methods

        private static List<double[]> GetBedMapResultsT0()
        {
            return new List<double[]>()
            {
                new double[]{50.0, 30.0,  0  },
                new double[]{50.0, 120.0, 0  },
                new double[]{50.0, 210.0, 0  },
                new double[]{50.0, 300.0, 0  },
                new double[]{50.0, 390.0, 0  },
                new double[]{50.0, 480.0, 0  },
                new double[]{140.0, 30.0, 0  },
                new double[]{140.0, 120.0, 0  },
                new double[]{140.0, 210.0, 0  },
                new double[]{140.0, 300.0, 0  },
                new double[]{140.0, 390.0, 0  },
                new double[]{140.0, 480.0, 0  },
                new double[]{230.0, 30.0, 0  },
                new double[]{230.0, 120.0, 0  },
                new double[]{230.0, 210.0, 0  },
                new double[]{230.0, 300.0, 0  },
                new double[]{230.0, 390.0, 0  },
                new double[]{230.0, 480.0, 0  },
                new double[]{320.0, 30.0, 0  },
                new double[]{320.0, 120.0, 0  },
                new double[]{320.0, 210.0, 0  },
                new double[]{320.0, 300.0, 0  },
                new double[]{320.0, 390.0, 0  },
                new double[]{320.0, 480.0, 0  },
                new double[]{410.0, 30.0, 0  },
                new double[]{410.0, 120.0, 0  },
                new double[]{410.0, 210.0, 0  },
                new double[]{410.0, 300.0, 0  },
                new double[]{410.0, 390.0, 0  },
                new double[]{410.0, 480.0, 0  },
                new double[]{500.0, 30.0, 0  },
                new double[]{500.0, 120.0, 0  },
                new double[]{500.0, 210.0, 0  },
                new double[]{500.0, 300.0, 0  },
                new double[]{500.0, 390.0, 0  },
                new double[]{500.0, 480.0, 0  },
                new double[]{590.0, 30.0, 0  },
                new double[]{590.0, 120.0, 0  },
                new double[]{590.0, 210.0, 0  },
                new double[]{590.0, 300.0, 0  },
                new double[]{590.0, 390.0, 0  },
                new double[]{590.0, 480.0, 0  },
                new double[]{680.0, 30.0, 0  },
                new double[]{680.0, 120.0, 0  },
                new double[]{680.0, 210.0, 0  },
                new double[]{680.0, 300.0, 0  },
                new double[]{680.0, 390.0, 0  },
                new double[]{680.0, 480.0, 0  }
            };
        }

        #endregion Methods
    }
}
