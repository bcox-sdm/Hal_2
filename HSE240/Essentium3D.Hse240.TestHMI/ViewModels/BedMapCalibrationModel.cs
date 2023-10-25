using Essentium3D.Internal.Domain.Enums;
using Google.Protobuf;
using Grpc.Net.Client;
using Svg;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Speech.Recognition.SrgsGrammar;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public class BedMapCalibrationModel : INotifyPropertyChanged
    {
        private readonly GrpcChannel _channel;
        private readonly MaintenanceServiceClient _maintenanceServiceClient;
        public BedMapCalibrationModel(GrpcChannel channel)
        {
            _channel = channel;
            _maintenanceServiceClient = new MaintenanceServiceClient(_channel);
            Task.Run(async () => { await RefreshGraph(); });
        }


        private ImageSource _PreviewImage;
        public ImageSource PreviewImage
        {
            get => _PreviewImage;
            set => SetProperty(ref _PreviewImage, value);
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                return true;
            }
            return false;
        }

        private async Task RefreshGraph()
        {
            try
            {
                var graph = await _maintenanceServiceClient.GetSvgBedMappingAsync(new API.gRPC.ToolHeadMessage() { ToolHead = 1 });
                var imageByte = graph.Svg.ToByteArray();
                var svgstring = graph.Svg.ToStringUtf8();


                var s = SvgDocument.FromSvg<SvgDocument>(svgstring); ;
                var bitmap = s.Draw();
                
                var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

                var bitmapData = bitmap.LockBits(
                    rect,
                    ImageLockMode.ReadWrite,
                    PixelFormat.Format32bppArgb);
                var size = (rect.Width * rect.Height) * 4;

              var source=  BitmapSource.Create(
                            bitmap.Width,
                            bitmap.Height,
                            bitmap.HorizontalResolution,
                            bitmap.VerticalResolution,
                            PixelFormats.Bgra32,
                                    null,
                                    bitmapData.Scan0,
                            size,
                            bitmapData.Stride);
                source.Freeze();
                Dispatcher.CurrentDispatcher.Invoke(() => PreviewImage = source);


            }
            catch (Exception ex) { }
        }
    }
}
