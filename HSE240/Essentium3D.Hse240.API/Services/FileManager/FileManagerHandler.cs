using Essentium3D.Hse240.Services.EventProcessors;
using Essentium3D.Internal.Domain.Interfaces.Utils;
using MathNet.Numerics.LinearAlgebra.Factorization;
using System.Management;
using static System.Formats.Asn1.AsnWriter;
using EnumerationOptions = System.Management.EnumerationOptions;

namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class FileManagerHandler : IFileManagerHandler
    {
        string m_ComputerName = string.Empty;
        private readonly IServiceProvider _serviceProvider;
        private readonly IObjectEncoder<FileInnerDetails> _encoder;

        public FileManagerHandler(IObjectEncoder<FileInnerDetails> encoder, IServiceProvider serviceProvider)
        {
            _encoder = encoder;
            this.m_ComputerName = Environment.MachineName;
            _serviceProvider = serviceProvider;
        }


        public List<FileManagersDetails> GetSources()
        {
            List<FileManagersDetails> result = new List<FileManagersDetails>();


            FileInnerDetails lastPrintInner = new FileInnerDetails()
            {
                isRoot = true,
                isFolder = true,
                Path = "",
                ClassHandler = "Essentium3D.Hse240.API.Services.FileManager.LastPrinHandler"
            };
            result.Add(new FileManagersDetails() { Name = "Last Print", Id = _encoder.EncodeToString(lastPrintInner), isFolder = true, Size = 0,specialType=2 });


            FileInnerDetails LocalPrintInner = new FileInnerDetails()
            {
                isRoot = true,
                isFolder = true,
                Path = "C:\\GcodeFiles\\",
                ClassHandler = "Essentium3D.Hse240.API.Services.FileManager.LocalFilesHandler"
            };
              
            result.Add(new FileManagersDetails() { Name = "Local Folders", Id = _encoder.EncodeToString(LocalPrintInner), isFolder = true, Size = 0, specialType = 1 });
            

            /* For Now We wont use USB only import
            List<string> usbDrives = GetUSBDrivesInfo("", "", "");

            foreach (string usbDrive in usbDrives)
            {

                FileInnerDetails usbPrintInner = new FileInnerDetails()
                {
                    isRoot = true,
                    isFolder = true,
                    Path = usbDrive,
                    ClassHandler = "Essentium3D.Hse240.API.Services.FileManager.LocalFilesHandler"
                };
                result.Add(new FileManagersDetails() { Name = "Usb Drive", Id = _encoder.EncodeToString(usbPrintInner), isFolder = true, Size = 0 });
            }

            List<string> networkDrives = GetNetworkDrivesInfo("", "", "");

            foreach (string networkDrive in networkDrives)
            {

                FileInnerDetails usbPrintInner = new FileInnerDetails()
                {
                    isRoot = true,
                    isFolder = true,
                    Path = networkDrive,
                    ClassHandler = "Essentium3D.Hse240.API.Services.FileManager.LocalFilesHandler"
                };
                result.Add(new FileManagersDetails() { Name = "Usb Drive", Id = _encoder.EncodeToString(usbPrintInner), isFolder = true, Size = 0 });
            }
            */
            
            return result;
        }

        public async Task<List<FileManagersDetails>> GetChilds(string ID,string Filter)
        {

            List<FileManagersDetails> result = new List<FileManagersDetails>();
            var parent = _encoder.DecodeFromString(ID);
            if (parent is null)
            {
                throw new Exception("Invalid Id");
            }

            if (!parent.isFolder)
            {
                throw new Exception("This Object dont have childs");
            }
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IGcodeHandler gcodeHandler = (IGcodeHandler)GetProcessor(parent.ClassHandler, scope);

                (await gcodeHandler.GetChilds(parent,Filter)).ForEach(itm =>
                {
                    result.Add(new FileManagersDetails() { Name = itm.Name, Id = _encoder.EncodeToString(itm), isFolder = itm.isFolder, Size = itm.Size, LastUpdate = itm.LastUpdate, path= itm.Path  });
                });

            }
            return result;
        }


        public async Task ChangeName(string ID, string newName)
        {
            var objectToUpdate = _encoder.DecodeFromString(ID);
            if (objectToUpdate is null)
            {
                throw new Exception("Invalid Id");
            }

            if (objectToUpdate.isRoot)
            {
                throw new Exception("This Object cant be renamed");
            }
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IGcodeHandler gcodeHandler = (IGcodeHandler)GetProcessor(objectToUpdate.ClassHandler, scope);
                await gcodeHandler.ChangeName(objectToUpdate, newName);
            }
        }

        public async Task Delete(string ID)
        {
            var objectToUpdate = _encoder.DecodeFromString(ID);
            if (objectToUpdate is null)
            {
                throw new Exception("Invalid Id");
            }

            if (objectToUpdate.isRoot)
            {
                throw new Exception("This Object cant be deleted");
            }

            

            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IGcodeHandler gcodeHandler = (IGcodeHandler)GetProcessor(objectToUpdate.ClassHandler, scope);
                await gcodeHandler.Delete(objectToUpdate);
            }
        }


        public async Task Move(string OriginID, string DestinyID)
        {
            var objectToOrigin = _encoder.DecodeFromString(OriginID);
            var objectToDestiny = _encoder.DecodeFromString(DestinyID);

            if (objectToOrigin is null)
            {
                throw new Exception("Invalid Id");
            }

            if (!objectToOrigin.isRoot)
            {
                throw new Exception("This Object cant be moved");
            }

            if (!objectToOrigin.isFolder)
            {
                throw new Exception("This Object cant be moved");
            }


            if (objectToDestiny is null)
            {
                throw new Exception("Invalid Destiny Id");
            }

            if (!objectToDestiny.isFolder)
            {
                throw new Exception("The destiny is not a folder");
            }

            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IGcodeHandler gcodeHandler = (IGcodeHandler)GetProcessor(objectToOrigin.ClassHandler, scope);

                Stream originStream = await gcodeHandler.Getstream(objectToOrigin);


                IGcodeHandler gcodeHandlerDestiny = (IGcodeHandler)GetProcessor(objectToDestiny.ClassHandler, scope);

                await gcodeHandlerDestiny.Move(objectToDestiny, originStream, objectToOrigin.Name);

            }


        }

        private object GetProcessor(string name,IServiceScope scope)
        {
            Type processorType = Type.GetType(name);

            if (processorType != null)
            {
               
                    List<object> objectArgs = new List<object>();
                    var contructorInfo = processorType.GetConstructors().FirstOrDefault();
                    var parameters = contructorInfo.GetParameters();

                    foreach (var param in parameters)
                    {
                        objectArgs.Add(scope.ServiceProvider.GetRequiredService(param.ParameterType));
                    }

                    return Activator.CreateInstance(processorType, objectArgs.ToArray());

                
            }
            return null;
        }




        private List<string> GetUSBDrivesInfo(string userName, string password, string domain)
        {
            var Usbs = new List<string>();
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo d in allDrives)
            {
                if (d.DriveType == DriveType.Removable)
                {
                    Usbs.Add("USB :"+d.RootDirectory.FullName);
                }

            }

            return Usbs;

        }


        private List<string> GetNetworkDrivesInfo(string userName, string password, string domain)
        {
            var Usbs = new List<string>();
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo d in allDrives)
            {
                if (d.DriveType == DriveType.Network)
                {
                    Usbs.Add("NETWORK :" + d.RootDirectory.FullName);
                }

            }

            return Usbs;

        }

        public Task DeleteMultiple(string[] IDs)
        {
            throw new NotImplementedException();
        }
    }
}

