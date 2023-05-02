using System;

namespace Essentium3D.Support.Interfaces
{
    public interface IMonitorClient
    {
        Action Callback { get; set; }
        Action Stop { get; set; }
        TimeSpan Period { get; set; }
        int Id { get; }
    }
}