using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class LastPrinHandler : IGcodeHandler
    {

        private readonly IRepository<PrintJob> _repository;

        public LastPrinHandler(IRepository<PrintJob> repository)
        {
            _repository = repository;
        }

        public Task ChangeName(FileInnerDetails objectToUpdate, string NewName)
        {
            throw new Exception("Invalid operation for this source");
        }

        public Task Delete(FileInnerDetails objectToDelete)
        {
            throw new Exception("Invalid operation for this source");
        }

        public async Task<List<FileInnerDetails>> GetChilds(FileInnerDetails parent, string Filter)
        {
            List<FileInnerDetails> result = new List<FileInnerDetails>();
            var list = await _repository.All().Where(D => D.EndTime != null ).OrderByDescending(D => D.EndTime).Take(20).ToListAsync();
            list= list.Where(d=>d.Name.ToUpper().Contains(Filter.ToUpper())).ToList();
            foreach (PrintJob child in list)
            {

                result.Add(new FileInnerDetails()
                {
                    isFolder = false,
                    isRoot = false,
                    ClassHandler = parent.ClassHandler,
                    LastUpdate = child.EndTime.Value,
                    Name = child.Name,
                    Path = child.Path
                });
            }
            return result;
        }

        public async Task<Stream> Getstream(FileInnerDetails File)
        {
            if (!System.IO.File.Exists(File.Path))
            {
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

        public Task Move(FileInnerDetails DestinationFile, Stream file, string Name)
        {
            throw new Exception("Invalid operation for this source");
        }
    }
}
