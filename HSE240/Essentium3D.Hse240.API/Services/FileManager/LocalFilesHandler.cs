using System;
using System.IO;

namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class LocalFilesHandler : IGcodeHandler
    {
        public async Task<List<FileInnerDetails>> GetChilds(FileInnerDetails parent)
        {
            List<FileInnerDetails> result = new List<FileInnerDetails>();
            DirectoryInfo parentInfo = new DirectoryInfo(parent.Path);
            foreach (DirectoryInfo child in parentInfo.GetDirectories())
            {
                if (parentInfo.Attributes != FileAttributes.Hidden && parentInfo.Attributes != FileAttributes.System)
                    result.Add(new FileInnerDetails()
                    {
                        isFolder = true,
                        isRoot = false,
                        ClassHandler = parent.ClassHandler,
                        LastUpdate = child.LastWriteTime,
                        Name = child.Name,
                        Path = child.FullName,
                    });
            }


            foreach (FileInfo child in parentInfo.GetFiles())
            {
                if (parentInfo.Attributes != FileAttributes.Hidden && parentInfo.Attributes != FileAttributes.System)
                    result.Add(new FileInnerDetails()
                    {
                        isFolder = false,
                        isRoot = false,
                        ClassHandler = parent.ClassHandler,
                        LastUpdate = child.LastWriteTime,
                        Name = child.Name,
                        Path = child.FullName,
                        Size = child.Length
                    });
            }

            return result;
        }

        public async Task  ChangeName(FileInnerDetails objectToUpdate, string NewName) {
            if (objectToUpdate.isFolder)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(objectToUpdate.Path);
                System.IO.Directory.Move(objectToUpdate.Path, Path.Combine(directoryInfo.Parent.FullName, NewName));
            }
            else {
                FileInfo filInfo = new FileInfo(objectToUpdate.Path);
                System.IO.File.Move(objectToUpdate.Path, Path.Combine(filInfo.Directory.FullName, NewName));
            }
        }

        public async Task Delete(FileInnerDetails objectToDelete)
        {
            System.IO.File.Delete(objectToDelete.Path);
        }

        public async Task Move(FileInnerDetails DestinationFile, Stream file, string Name)
        {
            string destination = Path.Combine(DestinationFile.Path, Name);
            using (FileStream fs = System.IO.File.OpenRead(destination))
            {
                file.CopyTo(fs);
            }
        }

        public async Task<Stream> Getstream(FileInnerDetails File)
        {
            if (!System.IO.File.Exists(File.Path)) {
                throw new Exception("File not found");
            }
            MemoryStream memoryStream = new MemoryStream();
            using (FileStream fs = System.IO.File.OpenRead(File.Path))
            {
                fs.CopyTo(memoryStream);
                memoryStream.Position = 0;
            }

            return memoryStream;
        }
    }
}
