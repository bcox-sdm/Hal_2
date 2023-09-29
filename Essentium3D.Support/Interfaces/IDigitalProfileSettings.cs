using Common.Config;
using Essentium3D.Support.Models;
using System.Collections.Generic;

namespace Essentium3D.Support.Interfaces
{
    public interface IDigitalProfileSettings : ISerializableSettings
    {
        Dictionary<int, Cycle> DigitalProfiles { get; set; }
    }
}