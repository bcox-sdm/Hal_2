namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class LastPrinHandler : IGcodeHandler
    {
        public Task ChangeName(FileInnerDetails objectToUpdate, string NewName)
        {
            throw new NotImplementedException();
        }

        public Task Delete(FileInnerDetails objectToDelete)
        {
            throw new NotImplementedException();
        }

        public Task<List<FileInnerDetails>> GetChilds(FileInnerDetails parent)
        {
            throw new NotImplementedException();
        }

        public Task Move(FileInnerDetails DestinationFile, Stream file)
        {
            throw new NotImplementedException();
        }
    }
}
