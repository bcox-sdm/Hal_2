using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using XirisWeldSDK;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView.Test
{
    public class MainViewModel : DeviceBase, IDescribe, INotifyPropertyChanged
    {
        Dispatcher ThisDispatcher;

        public MainViewModel()
        {
            GatedEventBase.Subscribe(AppEvents.LeftCameraEnable, LeftCameraEnableHandler);
            GatedEventBase.Subscribe(AppEvents.RightCameraEnable, RightCameraEnableHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimitEnable, FrameRateLimitEnableHandler);
            GatedEventBase.Subscribe(AppEvents.ShutterMode, ShutterModeHandler);
            GatedEventBase.Subscribe(AppEvents.ExposureTime, ExposureTimeHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimit, FrameRateLimitHandler);
            GatedEventBase.Subscribe(AppEvents.PixelDepth, PixelDepthHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerType, TriggerTypeHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerMode, TriggerModeHandler);
            GatedEventBase.Subscribe(AppEvents.VideoFile, VideoFileHandler);
            GatedEventBase.Subscribe(AppEvents.RecordVideo, RecordVideoHandler);
            GatedEventBase.Subscribe(AppEvents.LeftAOI, LeftAOIHandler);
            GatedEventBase.Subscribe(AppEvents.RightAOI, RightAOIHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerFPS, TriggerFPSHandler);
            GatedEventBase.Subscribe(AppEvents.BlobImageType, BlobImageTypeHandler);
            GatedEventBase.Subscribe(AppEvents.LowerThreshold, LowerThresholdHandler);
            GatedEventBase.Subscribe(AppEvents.HigherThreshold, HigherThresholdHandler);

            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(AppEvents.DesiredDiameter, DesiredDiameterHandler);
            GatedEventBase.Subscribe(AppEvents.CorrectionFactor, CorrectionFactorHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFoundLeft, BlobFoundLeftHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFoundRight, BlobFoundRightHandler);

            ThisDispatcher = Application.Current.Dispatcher;        // Save dispatcher for UI thread
        }

        #region Properties

        private bool _LeftCameraEnable;
        public bool LeftCameraEnable
        {
            get { return _LeftCameraEnable; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LeftCameraEnable, new BoolArgs() { B = value }));
            }
        }

        private void LeftCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _LeftCameraEnable = Args.B;
            NotifyPropertyChanged(nameof(LeftCameraEnable));
        }

        private bool _RightCameraEnable;
        public bool RightCameraEnable
        {
            get { return _RightCameraEnable; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.RightCameraEnable, new BoolArgs() { B = value }));
            }
        }

        private void RightCameraEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _RightCameraEnable = Args.B;
            NotifyPropertyChanged(nameof(RightCameraEnable));
        }

        private Camera.ShutterModes _ShutterMode;
        public bool ShutterMode
        {
            get { return _ShutterMode == Camera.ShutterModes.Rolling; }
            set
            {
                var NewMode = value ? Camera.ShutterModes.Rolling : Camera.ShutterModes.Global;
                CommonEvents.Processor.AddTask(new TaskEvent<ShutterModeArgs>(this, AppEvents.ShutterMode, new ShutterModeArgs(NewMode)));
            }
        }

        private void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, ShutterModeArgs Args)
        {
            _ShutterMode = Args.ShutterMode;
            NotifyPropertyChanged(nameof(ShutterMode));
        }

        private double _ExposureTime;
        public double ExposureTime
        {
            get { return _ExposureTime; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.ExposureTime, new DoubleArgs() { D = value }));
            }
        }

        private void ExposureTimeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _ExposureTime = Args.D;
            NotifyPropertyChanged(nameof(ExposureTime));
        }

        private bool _FrameRateLimitEnable;
        public bool FrameRateLimitEnable
        {
            get { return _FrameRateLimitEnable; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.FrameRateLimitEnable, new BoolArgs() { B = value }));
            }
        }

        private void FrameRateLimitEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _FrameRateLimitEnable = Args.B;
            NotifyPropertyChanged(nameof(FrameRateLimitEnable));
        }

        private int _FrameRateLimit;
        public int FrameRateLimit
        {
            get { return _FrameRateLimit; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.FrameRateLimit, new IntArgs() { I = value }));
            }
        }

        private void FrameRateLimitHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            _FrameRateLimit = Args.I;
            NotifyPropertyChanged(nameof(FrameRateLimit));
        }

        private Camera.PixelDepths _BitDepth;
        public bool BitDepth
        {
            get { return _BitDepth == Camera.PixelDepths.Bpp8; }
            set
            {
                var NewValue = value ? Camera.PixelDepths.Bpp8 : Camera.PixelDepths.Bpp12;
                CommonEvents.Processor.AddTask(new TaskEvent<PixelDepthArgs>(this, AppEvents.PixelDepth, new PixelDepthArgs(NewValue)));
            }
        }

        private void PixelDepthHandler(IDescribe Sender, GatedEventBase ThisEvent, PixelDepthArgs Args)
        {
            _BitDepth = Args.PixelDepth;
            NotifyPropertyChanged(nameof(BitDepth));
        }

        private bool _TriggerType;
        public bool TriggerType
        {
            get { return _TriggerType; }
            set
            {
                if (value != _TriggerType)
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerType, new BoolArgs() { B = value }));
            }
        }

        private void TriggerTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _TriggerType = Args.B;
            NotifyPropertyChanged(nameof(TriggerType));
        }

        private Camera.TriggerModes _TriggerMode;
        public bool TriggerMode
        {
            get { return _TriggerMode == Camera.TriggerModes.FreeRunning; }
            set
            {
                var NewValue = value ? Camera.TriggerModes.FreeRunning : Camera.TriggerModes.FixedExposure;
                CommonEvents.Processor.AddTask(new TaskEvent<TriggerModeArgs>(this, AppEvents.TriggerMode, new TriggerModeArgs(NewValue)));
            }
        }

        private void TriggerModeHandler(IDescribe Sender, GatedEventBase ThisEvent, TriggerModeArgs Args)
        {
            _TriggerMode = Args.TriggerMode;
            NotifyPropertyChanged(nameof(TriggerMode));
        }

        private bool _VideoAutomatic = false;
        public bool VideoAutomatic
        {
            get { return _VideoAutomatic; }
            set
            {
                if (VideoAutomatic != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<RecordVideoArgs>(this, AppEvents.RecordVideo, new RecordVideoArgs(value, false)));
            }
        }

        private bool _VideoRecordingOn = false;
        public bool VideoRecordingOn
        {
            get { return _VideoRecordingOn; }
            set
            {
                if (_VideoRecordingOn != value)
                    CommonEvents.Processor.AddTask(new TaskEvent<RecordVideoArgs>(this, AppEvents.RecordVideo, new RecordVideoArgs(VideoAutomatic, value)));
            }
        }

        private void RecordVideoHandler(IDescribe Sender, GatedEventBase ThisEvent, RecordVideoArgs Args)
        {
            ThisDispatcher.Invoke(() =>
            {
                _VideoAutomatic = Args.Automatic;
                NotifyPropertyChanged(nameof(VideoAutomatic));
                _VideoRecordingOn = Args.RecordingOn;
                NotifyPropertyChanged(nameof(VideoRecordingOn));
                ManualVideoControlsEnabled = !VideoAutomatic;
            });
        }

        public string LeftVideoFilename { get; set; }
        public string RightVideoFilename { get; set; }
        private void VideoFileHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolStringArgs Args)
        {
            ThisDispatcher.Invoke(() =>                              // Normally can just use NotifyPropertyChanged, but checkboxes have a race condition if you don't use Invoke
            {
                if (Args.B)
                {
                    LeftVideoFilename = Args.S;
                    NotifyPropertyChanged(nameof(LeftVideoFilename));
                }
                else
                {
                    RightVideoFilename = Args.S;
                    NotifyPropertyChanged(nameof(RightVideoFilename));
                }
            });
        }

        private bool _ManualVideoControlsEnabled = false;
        public bool ManualVideoControlsEnabled
        {
            get { return _ManualVideoControlsEnabled; }
            set
            {
                _ManualVideoControlsEnabled = value;
                NotifyPropertyChanged();
            }
        }

        private AOIArgs LeftAOI = new AOIArgs(0, 0, 0, 0);
        public int LeftCamAOITop 
        { 
            get { return LeftAOI.Top; }
            set
            {
                LeftAOI.Top = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.LeftAOI, LeftAOI));
            }
        }
        public int LeftCamAOIRight
        {
            get { return LeftAOI.Right; }
            set 
            { 
                LeftAOI.Right = value; 
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.LeftAOI, LeftAOI));
            }
        }

        public int LeftCamAOIBottom 
        {  
            get { return LeftAOI.Bottom; } 
            set 
            { 
                LeftAOI.Bottom = value; 
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.LeftAOI, LeftAOI));
            }
        }
        public int LeftCamAOILeft 
        {  
            get { return LeftAOI.Left; } 
            set 
            {
                LeftAOI.Left = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.LeftAOI, LeftAOI));
            }
        }

        private void LeftAOIHandler(IDescribe Sender, GatedEventBase ThisEvent, AOIArgs Args)
        {
            LeftAOI = Args;
            NotifyPropertyChanged(nameof(LeftCamAOITop));
            NotifyPropertyChanged(nameof(LeftCamAOIRight));
            NotifyPropertyChanged(nameof(LeftCamAOIBottom));
            NotifyPropertyChanged(nameof(LeftCamAOILeft));
        }

        private AOIArgs RightAOI = new AOIArgs(0, 0, 0, 0);
        public int RightCamAOITop
        {
            get { return RightAOI.Top; }
            set
            {
                RightAOI.Top = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.RightAOI, RightAOI));
            }
        }
        public int RightCamAOIRight
        {
            get { return RightAOI.Right; }
            set
            {
                RightAOI.Right = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.RightAOI, RightAOI));
            }
        }

        public int RightCamAOIBottom
        {
            get { return RightAOI.Bottom; }
            set
            {
                RightAOI.Bottom = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.RightAOI, RightAOI));
            }
        }
        public int RightCamAOILeft
        {
            get { return RightAOI.Left; }
            set
            {
                RightAOI.Left = value;
                CommonEvents.Processor.AddTask(new TaskEvent<AOIArgs>(this, AppEvents.RightAOI, RightAOI));
            }
        }

        private void RightAOIHandler(IDescribe Sender, GatedEventBase ThisEvent, AOIArgs Args)
        {
            RightAOI = Args;
            NotifyPropertyChanged(nameof(RightCamAOITop));
            NotifyPropertyChanged(nameof(RightCamAOIRight));
            NotifyPropertyChanged(nameof(RightCamAOIBottom));
            NotifyPropertyChanged(nameof(RightCamAOILeft));
        }

        private int _TriggerFPS;
        public int TriggerFPS
        {
            get { return _TriggerFPS; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.TriggerFPS, new IntArgs() { I = value }));
            }
        }

        private void TriggerFPSHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            _TriggerFPS = Args.I;
            NotifyPropertyChanged(nameof(TriggerFPS));
        }

        private MVImageType _BlobProcessAsType;
        public bool BlobProcessAsType
        {
            get { return _BlobProcessAsType == MVImageType.Unpacked; }
            set
            {
                var NewValue = value ? MVImageType.Unpacked : MVImageType.ToneMapped;
                CommonEvents.Processor.AddTask(new TaskEvent<BlobImageTypeArgs>(this, AppEvents.BlobImageType, new BlobImageTypeArgs(NewValue)));
            }
        }

        private void BlobImageTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobImageTypeArgs Args)
        {
            _BlobProcessAsType = Args.ImageType;
            NotifyPropertyChanged(nameof(BlobProcessAsType));
        }

        private double _LowerThreshold;
        public double LowerThreshold
        {
            get
            {
                return _LowerThreshold;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.LowerThreshold, new DoubleArgs() { D = value }));
            }
        }

        private void LowerThresholdHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _LowerThreshold = Args.D;
            NotifyPropertyChanged(nameof(LowerThreshold));
        }

        private double _HigherThreshold;
        public double HigherThreshold
        {
            get
            {
                return _HigherThreshold;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.HigherThreshold, new DoubleArgs() { D = value }));
            }
        }

        private void HigherThresholdHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _HigherThreshold = Args.D;
            NotifyPropertyChanged(nameof(HigherThreshold));
        }

        private MBlob _LeftBlob;
        public MBlob LeftBlob
        {
            get { return _LeftBlob; }
            set
            {
                _LeftBlob = value;
                NotifyPropertyChanged();
            }
        }

        private string _LeftBlobCenter;
        public string LeftBlobCenter
        {
            get { return _LeftBlobCenter; }
            set
            {
                _LeftBlobCenter = value;
                NotifyPropertyChanged();
            }
        }

        private BitmapSource _LeftImage;
        public BitmapSource LeftImage
        {
            get { return _LeftImage; }
            set
            {
                _LeftImage = value;
                NotifyPropertyChanged();
            }
        }

        private BitmapSource _LeftBlobImage;
        public BitmapSource LeftBlobImage
        {
            get { return _LeftBlobImage; }
            set
            {
                _LeftBlobImage = value;
                NotifyPropertyChanged();
            }
        }

        private MBlob _RightBlob;
        public MBlob RightBlob
        {
            get { return _RightBlob; }
            set
            {
                _RightBlob = value;
                NotifyPropertyChanged();
            }
        }

        private string _RightBlobCenter;
        public string RightBlobCenter
        {
            get { return _RightBlobCenter; }
            set
            {
                _RightBlobCenter = value;
                NotifyPropertyChanged();
            }
        }

        private BitmapSource _RightImage;
        public BitmapSource RightImage
        {
            get { return _RightImage; }
            set
            {
                _RightImage = value;
                NotifyPropertyChanged();
            }
        }

        private BitmapSource _RightBlobImage;
        public BitmapSource RightBlobImage
        {
            get { return _RightBlobImage; }
            set
            {
                _RightBlobImage = value;
                NotifyPropertyChanged();
            }
        }

        #endregion Properties

        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";
        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.SendCameraImages, new BoolArgs() { B = true }));
        }

        private double _DesiredDiameter;
        public double DesiredDiameter
        {
            get { return _DesiredDiameter; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.DesiredDiameter, new DoubleArgs() { D = value }));
            }
        }

        private void DesiredDiameterHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            ThisDispatcher.Invoke(() =>
            {
                _DesiredDiameter = Args.D;
                NotifyPropertyChanged(nameof(DesiredDiameter));
            });
        }

        private double _CorrectionFactor;
        public double CorrectionFactor
        {
            get { return _CorrectionFactor; }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.CorrectionFactor, new DoubleArgs() { D = value }));
            }
        }

        private void CorrectionFactorHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            ThisDispatcher.Invoke(() =>
            {
                _CorrectionFactor = Args.D;
                NotifyPropertyChanged(nameof(CorrectionFactor));
            });
        }

        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void BlobFoundLeftHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            ThisDispatcher.Invoke(() =>
            {
                if (Args.Blob != null)
                {
                    var blobSource = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)(Args.Blob.Contour));

                    System.Drawing.Rectangle rect = (System.Drawing.Rectangle)Args.Blob.BoundingBox;
                    System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(Args.bitmap);
                    System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Red, 2);
                    g.DrawRectangle(pen, rect);

                    BitmapSource bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                                                                    // Convert the image to be compatible with a WPF Image control

                    LeftBlob = Args.Blob;
                    LeftBlobCenter = $"{Args.CentroidX:F3}, {Args.CentroidY:F3}";
                    LeftImage = bitmapSource;
                    LeftBlobImage = blobSource;

                    g.Dispose();
                }
                else
                {
                    BitmapSource bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                                                                    // Convert the image to be compatible with a WPF Image control
                    LeftImage = bitmapSource;
                    LeftBlobImage = null;
                }
            });
        }

        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void BlobFoundRightHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            ThisDispatcher.Invoke(() =>
            {
                if (Args.Blob != null)
                {
                    var blobSource = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)(Args.Blob.Contour));

                    System.Drawing.Rectangle rect = (System.Drawing.Rectangle)Args.Blob.BoundingBox;
                    System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(Args.bitmap);
                    System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Blue, 2);
                    g.DrawRectangle(pen, rect);

                    BitmapSource bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                                                                    // Convert the image to be compatible with a WPF Image control

                    RightBlob = Args.Blob;
                    RightBlobCenter = $"{Args.CentroidX:F3}, {Args.CentroidY:F3}";
                    RightImage = bitmapSource;
                    RightBlobImage = blobSource;

                    g.Dispose();
                }
                else
                {
                    BitmapSource bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                                                                    // Convert the image to be compatible with a WPF Image control
                    RightImage = bitmapSource;
                    RightBlobImage = null;
                }
            });
        }

        #region IDescribe

        public string Describe() { return "WeldViewTestVM"; }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
