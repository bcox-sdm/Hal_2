using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services.SnapShot;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.SnapShotService;

namespace Essentium3D.Hse240.API.Services
{
    public class SnapShotService : SnapShotServiceBase
    {
        private ISnapshotHandler _SnapshotHandler;

        public SnapShotService(ISnapshotHandler snapshotHandler)
        {
            _SnapshotHandler = snapshotHandler;
        }

        public override async Task<Empty> DeleteSnapshot(SnapshotDeleteRequest request, ServerCallContext context)
        {
            await _SnapshotHandler.DeleteSnapshot(request.FileName);
            return new Empty();
        }



        public override async Task<SnapshotFile> SaveSnapshot(SnapshotRequest request, ServerCallContext context)
        {
            var data = await _SnapshotHandler.SaveSnapshot(request.FileBase64, request.FileName);

            return new SnapshotFile()
            {
                FileName = data.FileName,
                Path = data.FilePath
            };
        }
    }
}
