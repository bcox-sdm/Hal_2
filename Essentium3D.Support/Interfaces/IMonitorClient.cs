using System;

namespace Essentium3D.Support.Interfaces
{
    public interface IMonitorClient
    {
        Action Callback { get; set; }
        int Id { get; }
        TimeSpan Period { get; set; }
        Action Stop { get; set; }
    }
}
