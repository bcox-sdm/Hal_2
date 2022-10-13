namespace Essentium3D.Hse240.Settings
{
    // JJF -- There may be an opportunity to consolidate with ToolheadT0Settings if we keep this parameter. Added 10.10.22
    public class ToolDeflectionSettingsT0 : ToolDeflectionSettingsBase<ToolDeflectionSettingsT0>
    {
        public override int ToolheadId { get; protected set; } = 0;
    }
}
