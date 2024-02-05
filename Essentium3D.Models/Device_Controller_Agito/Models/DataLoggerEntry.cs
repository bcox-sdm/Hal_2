namespace Device_Controller_Agito.Models
{
    public class DataLoggerEntry
    {
        public string ColumnName { get; set; }
        public string Port { get; set; }
        public string Mneumonic { get; set; }
        public bool IsArray { get; set; }
        public int Index { get; set; }
    }
}

