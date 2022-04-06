namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// Demonstrates serializing/deserializing settings throughout the application. 
    /// </summary>
    public static class ExampleSettingsDemo
    {
        static ExampleSettingsDemo()
        {
            var file = $@"path\to\file.json";
            var bootstrap = SpecificSettings1.Create(file);
            var settings1 = SpecificSettings1.Load(bootstrap.File);

            settings1.AbstractValue3 = "updated value";
            settings1.Value3 = "15";
            settings1.Save();

            var settings2 = new SpecificSettings2($@"path\to\file.json")
            {
                // Assign values or omit to use defaults
                SpecificSetting1 = double.NegativeInfinity,
                SpecificSetting2 = double.PositiveInfinity,
                AbstractValue1 = 3,
                Value1 = 1,
                Value2 = 2,
            }.Save().Backup();
        }
    }
}
