namespace Essentium3D.Hse240.API.Services.SnapShot
{
    public class SnapshotHandler : ISnapshotHandler
    {
        public async Task DeleteSnapshot(string fileName)
        {
            string snapshotPath = $"C:\\Essentium\\LoggingData\\Snapshots\\{fileName}";

            if (!File.Exists(snapshotPath))
            {
                throw new InvalidOperationException($"Snapshot image for {fileName} does not exist");
            }


            File.Delete(snapshotPath);
            await Task.CompletedTask;
        }



        public async Task<SnapshotMetaData> SaveSnapshot(string base64, string gCode)
        {


            string loggingPath = "C:\\Essentium\\LoggingData\\";


            if (string.IsNullOrEmpty(base64))
            {
                return new SnapshotMetaData();
            }

            if (!Directory.Exists(loggingPath))
            {
                return new SnapshotMetaData();
            }


            string snapshotPath = "C:\\Essentium\\LoggingData\\Snapshots\\";


            if (!Directory.Exists(snapshotPath))
            {
                Directory.CreateDirectory(snapshotPath);
                await Task.Delay(500);

            }

            var date = DateTime.Now;
            var rand = new Random();

            var letters = new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k",
                                         "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"};


            var fileBase64 = SanitizeBase64(base64);
            var suffixIndex = rand.Next(letters.Length - 1);
            var suffix = $"{suffixIndex}{letters[suffixIndex]}";
            var snap = new SnapshotMetaData();
            var gCodeNoExtension = Path.GetFileNameWithoutExtension(gCode);
            snap.FileName = $"{date.Year}_{date.Month}_{date.Day}_{date.Hour}_{date.Month}_{date.Hour}_{date.Minute}_{date.Second}_{gCodeNoExtension}_{suffix}.jpg";
            snap.FilePath = $"{snapshotPath}{snap.FileName}";
            File.WriteAllBytes(snap.FilePath, Convert.FromBase64String(fileBase64));
            return snap;
        }

        private string SanitizeBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64))
            {
                return string.Empty;
            }

            //var endIndex = base64.IndexOf("is assigned");
            string searchText = "data:image/jpeg;base64,";
            int startIndex = base64.Trim().IndexOf(searchText) + searchText.Length;
            int endIndex = base64.Trim().Length;
            return base64.Substring(startIndex, endIndex - startIndex);
        }
    }
}
