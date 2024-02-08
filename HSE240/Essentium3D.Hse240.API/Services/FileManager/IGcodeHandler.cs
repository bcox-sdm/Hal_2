namespace Essentium3D.Hse240.API.Services.FileManager
{
    public interface IGcodeHandler
    {
        Task<List<FileInnerDetails>> GetChilds(FileInnerDetails parent, string Filter);
        Task ChangeName(FileInnerDetails objectToUpdate, string NewName);
        Task Delete(FileInnerDetails objectToDelete);
        Task Move(FileInnerDetails DestinationFile, Stream file,string Name);

        Task<Stream> Getstream(FileInnerDetails File);
    }
}