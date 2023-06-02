using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading; 

namespace Essentium3D.Hse240.Error
{
    public static class EssentiumHSE350CancelationTokenExtension
    {

        public static void ThrowIfCancellationRequested(this CancellationToken token)
        {
            if (token.IsCancellationRequested)
            {
                throw new EssentiumHSE240Exception(99998);
            }
        }
    }
}
