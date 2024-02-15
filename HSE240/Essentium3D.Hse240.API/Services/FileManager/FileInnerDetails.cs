namespace Essentium3D.Hse240.API.Services.FileManager
{
    public class FileInnerDetails
    {
        public string  Name { get; set; }
        public string Path { get; set; }
        public string Url { get; set; }
        public string ClassHandler { get; set; }

        public double Size { get; set; }
        public DateTime LastUpdate { get; set; }
        public bool isRoot { get; set; }
        public bool isFolder { get; set; }

        public int SpecialType { get; set; }
    }
}
