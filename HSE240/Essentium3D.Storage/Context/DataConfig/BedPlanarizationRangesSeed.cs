using Essentium3D.Storage.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Context.DataConfig
{
    public static class BedPlanarizationRangesSeed
    {
        public static void AddBedPlanarizationRanges(this ModelBuilder builder)
        {
            builder.Entity<BedPlanarizationRanges>().HasData(
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("0ec16799-d5fd-44bd-aad8-4a070effe73c"),
                      MinValue=-1,
                      MaxValue=-0.80000001,
                      R=135,
                      G=10,
                      B=36
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("3b4a1096-62d4-49e2-9d7e-97b8036a6c7a"),
                      MinValue = -0.8,
                      MaxValue = -0.60000001,
                      R = 190,
                      G = 48,
                      B = 54
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("e53c03ba-9bd3-4721-8373-2aa5d4559e66"),
                      MinValue = -0.6,
                      MaxValue = -0.40000001,
                      R = 222,
                      G = 115,
                      B = 92
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("7896316e-6b5d-4cb3-af5f-56969a585340"),
                      MinValue = -0.4,
                      MaxValue = -0.20000001,
                      R = 246,
                      G = 175,
                      B = 142
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"),
                      MinValue = -0.2,
                      MaxValue = -0.0000001,
                      R = 253,
                      G = 221,
                      B = 230
                  },

                   new BedPlanarizationRanges()
                   {
                       Id = new Guid("2d36ceb1-6b85-4f9d-8d22-8097910697c0"),
                       MinValue = 0,
                       MaxValue = 0,
                       R = 247,
                       G = 246,
                       B = 246
                   },

                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("1d36ceb1-6b85-4f9d-8d22-8097910697c0"),
                      MinValue = 0.0000001,
                      MaxValue = .2,
                      R = 212,
                      G = 230,
                      B = 241
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("c8c94dae-e9ce-4a9b-bada-290a8408532b"),
                      MinValue = .20000001,
                      MaxValue = .4,
                      R = 157,
                      G = 203,
                      B = 225
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("c945bd3b-fde9-439d-ab7b-058fd444cff8"),
                      MinValue = 0.40000001,
                      MaxValue = .6,
                      R = 89,
                      G = 161,
                      B = 202
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("923322ed-441c-41fb-8836-d77157d32f62"),
                      MinValue = 0.60000001,
                      MaxValue = .8,
                      R = 44,
                      G = 117,
                      B = 180
                  },
                  new BedPlanarizationRanges()
                  {
                      Id = new Guid("7a26fa7b-3d10-4b16-96fa-dc43b8a2628f"),
                      MinValue = 0.80000001,
                      MaxValue = 1,
                      R = 17,
                      G = 71,
                      B = 129
                  }

           );
        }
      }
}
