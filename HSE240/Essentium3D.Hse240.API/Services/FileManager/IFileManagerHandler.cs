namespace Essentium3D.Hse240.API.Services.FileManager
{
    public interface IFileManagerHandler
    {
        List<FileManagersDetails> GetSources();
        Task<List<FileManagersDetails>> GetChilds(string ID,string Filter);
        Task ChangeName(string ID, string newName);
        Task Delete(string ID);

        Task DeleteMultiple(string[] IDs);
        Task Move(string OriginID, string DestinyID);
    }
}