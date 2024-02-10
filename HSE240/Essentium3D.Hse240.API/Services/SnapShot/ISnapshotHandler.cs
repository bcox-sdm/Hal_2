namespace Essentium3D.Hse240.API.Services.SnapShot
{
    public interface ISnapshotHandler
    {
        Task DeleteSnapshot(string fileName);
        Task<SnapshotMetaData> SaveSnapshot(string base64, string gCode);
    }
}