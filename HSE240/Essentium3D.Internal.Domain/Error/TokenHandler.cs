using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Essentium3D.Internal.Domain.Error
{
    public  class TokenHandler
    {
        public TokenHandler()
        {
            TokenSource = new CancellationTokenSource();
        }
        public CancellationTokenSource TokenSource { get; set; }

        public CancellationTokenSource GetValidToken()
        {
            if (TokenSource.IsCancellationRequested)
            {
                TokenSource = new CancellationTokenSource();
            }
            return TokenSource;
        }
    }
}
