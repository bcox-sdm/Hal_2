namespace Essentium3D.Hse240.API.Services.BedMappingGraph
{
    public interface IBedMappingGraph
    {
        Task GenerateSvg(int ToolHeadId, Stream stream);
    }
}