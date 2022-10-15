namespace Essentium3D.Hse240.Settings
{
    // JJF -- There may be an opportunity to consolidate with ToolheadT1Settings if we keep this parameter. Added 10.10.22
    public class ToolDeflectionSettingsT1 : ToolDeflectionSettingsBase<ToolDeflectionSettingsT1>
    {
        public override int ToolheadId { get; protected set; } = 1;
    }
}
