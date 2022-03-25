using Essentium3D.Support.Models;

namespace Essentium3D.Support.Interfaces
{
    public interface ISerializableSettings
    {
        string FileName { get; set; }

        bool Backup();
        bool Backup(string file);
        void Save();
        void Save(string file);
    }
}
