namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class FileManagersDetails
    {
        public FileManagersDetails() { 
        path= string.Empty;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string path { get; set; }
        public bool isFolder { get; set; }
        public double Size { get; set; }
        public DateTime LastUpdate { get; set; }

        public int specialType { get;set; }
    }
}
