namespace Essentium3D.Hse240.API.Services.FileManager
{
    public interface IFileManagerHandler
    {
        List<FileManagersDetails> GetSources();
        Task<List<FileManagersDetails>> GetChilds(string ID);
        Task ChangeName(string ID, string newName);
        Task Delete(string ID);

        Task Move(string OriginID, string DestinyID);
    }
}