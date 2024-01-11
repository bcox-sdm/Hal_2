namespace Model_Controller_Agito.Settings
{
    public class MonitorSettings
    {
        public Enum Name { get; set; }                              // Name of monitor (not name of controller), can be several monitors per controller
        public int Time { get; set; } = 1000;                       // milliseconds for timer period
    }
}
