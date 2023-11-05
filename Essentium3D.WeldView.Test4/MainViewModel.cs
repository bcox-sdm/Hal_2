using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView.Test
{
    public class MainViewModel : DeviceBase, IDescribe, INotifyPropertyChanged
    {
        WeldView4 WView;
        Dispatcher ThisDispatcher;

        public MainViewModel()
        {
            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateEnable, FrameRateEnableHandler);
            GatedEventBase.Subscribe(AppEvents.ShutterMode, ShutterModeHandler);
            GatedEventBase.Subscribe(AppEvents.ExposureTime, ExposureTimeHandler);
            GatedEventBase.Subscribe(AppEvents.FrameRateLimit, FrameRateLimitHandler);
            GatedEventBase.Subscribe(AppEvents.BitDepth, BitDepthHandler);
            GatedEventBase.Subscribe(AppEvents.TriggerMode, TriggerModeHandler);
            GatedEventBase.Subscribe(AppEvents.HardwareTriggerFPS, HardwareTriggerFPSHandler);
            GatedEventBase.Subscribe(AppEvents.BlobProcessAsType, BlobProcessAsTypeHandler);
            GatedEventBase.Subscribe(AppEvents.LowerThreshold, LowerThresholdHandler);
            GatedEventBase.Subscribe(AppEvents.HigherThreshold, HigherThresholdHandler);
            GatedEventBase.Subscribe(AppEvents.BlobFound, BlobFoundHandler);

            ThisDispatcher = Application.Current.Dispatcher;        // Save dispatcher for UI thread
        }

        #region Properties

        private bool _ShutterMode;
        public bool ShutterMode
        {
            get
            {
                return _ShutterMode;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.ShutterMode, new BoolArgs() {B = value}));
            }
        }

        private void ShutterModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _ShutterMode = Args.B;
            OnPropertyChanged(nameof(ShutterMode));
        }

        private double _ExposureTime;
        public double ExposureTime
        {
            get
            {
                return _ExposureTime;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.ExposureTime, new DoubleArgs() { D = value }));
            }
        }

        private void ExposureTimeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            _ExposureTime = Args.D;
            OnPropertyChanged(nameof(ExposureTime));
        }

        private bool _FrameRateEnable;
        public bool FrameRateEnable
        {
            get
            {
                return _FrameRateEnable;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.FrameRateEnable, new BoolArgs() { B = value }));
            }
        }

        private void FrameRateEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _FrameRateEnable = Args.B;
            OnPropertyChanged(nameof(FrameRateEnable));
        }

        private int _FrameRateLimit;
        public int FrameRateLimit
        {
            get
            {
                return _FrameRateLimit;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.FrameRateLimit, new IntArgs() { I = value }));
            }
        }

        private void FrameRateLimitHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            _FrameRateLimit = Args.I;
            OnPropertyChanged(nameof(FrameRateLimit));
        }

        private bool _BitDepth;
        public bool BitDepth
        {
            get
            {
                return _BitDepth;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.BitDepth, new BoolArgs() { B = value }));
            }
        }

        private void BitDepthHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _BitDepth = Args.B;
            OnPropertyChanged(nameof(BitDepth));
        }

        private bool _TriggerMode;
        public bool TriggerMode
        {
            get
            {
                return _TriggerMode;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.TriggerMode, new BoolArgs() { B = value }));
            }
        }

        private void TriggerModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _TriggerMode = Args.B;
            OnPropertyChanged(nameof(TriggerMode));
        }

        private int _HardwareTriggerFPS;
        public int HardwareTriggerFPS
        {
            get
            {
                return _HardwareTriggerFPS;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.HardwareTriggerFPS, new IntArgs() { I = value }));
            }
        }

        private void HardwareTriggerFPSHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            _HardwareTriggerFPS = Args.I;
            OnPropertyChanged(nameof(HardwareTriggerFPS));
        }

        private bool _BlobProcessAsType;
        public bool BlobProcessAsType
        {
            get
            {
                return _BlobProcessAsType;
            }
            set
            {
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.BlobProcessAsType, new BoolArgs() { B = value }));
            }
        }

        private void BlobProcessAsTypeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _BlobProcessAsType = Args.B;
            OnPropertyChanged(nameof(BlobProcessAsType));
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
            OnPropertyChanged(nameof(LowerThreshold));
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
            OnPropertyChanged(nameof(HigherThreshold));
        }

        private MBlob _LeftBlob;
        public MBlob LeftBlob
        {
            get { return _LeftBlob; }
            set
            {
                _LeftBlob = value;
                OnPropertyChanged();
            }
        }

        private string _LeftBlobCenter;
        public string LeftBlobCenter
        {
            get { return _LeftBlobCenter; }
            set
            {
                _LeftBlobCenter = value;
                OnPropertyChanged();
            }
        }

        private BitmapSource _LeftImage;
        public BitmapSource LeftImage
        {
            get { return _LeftImage; }
            set
            {
                _LeftImage = value;
                OnPropertyChanged();
            }
        }

        private BitmapSource _LeftBlobImage;
        public BitmapSource LeftBlobImage
        {
            get { return _LeftBlobImage; }
            set
            {
                _LeftBlobImage = value;
                OnPropertyChanged();
            }
        }

        private MBlob _RightBlob;
        public MBlob RightBlob
        {
            get { return _RightBlob; }
            set
            {
                _RightBlob = value;
                OnPropertyChanged();
            }
        }

        private string _RightBlobCenter;
        public string RightBlobCenter
        {
            get { return _RightBlobCenter; }
            set
            {
                _RightBlobCenter = value;
                OnPropertyChanged();
            }
        }

        private BitmapSource _RightImage;
        public BitmapSource RightImage
        {
            get { return _RightImage; }
            set
            {
                _RightImage = value;
                OnPropertyChanged();
            }
        }

        private BitmapSource _RightBlobImage;
        public BitmapSource RightBlobImage
        {
            get { return _RightBlobImage; }
            set
            {
                _RightBlobImage = value;
                OnPropertyChanged();
            }
        }

        #endregion Properties

        private readonly string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";
        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            var CameraConfig = CameraSettings.Load($"{_featuresPath}{FileNames.CAMERA_CONFIG}");
            WView = new WeldView4(CameraConfig);

            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.SendCameraImages, new BoolArgs() { B = true }));
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LeftCameraEnable, new BoolArgs() { B = true }));
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.RightCameraEnable, new BoolArgs() { B = false }));
        }

        private bool Processing = false;
        /// <summary>
        /// The callback handler for when the camera buffer is ready to begin video transfer
        /// </summary>
        /// <param name="sender">The camera whose buffer is ready.</param>
        /// <param name="e">Arguments describing the buffer and its contents.</param>
        private void BlobFoundHandler(IDescribe Sender, GatedEventBase ThisEvent, BlobArgs Args)
        {
            lock (this)
            {
                if (Processing)                                     // GUI may not keep up.  Skip images if necessary
                {
                    return;
                }
                Processing = true;
            }

                // Update UI using Dispatcher.Invoke()
            ThisDispatcher.Invoke(() =>
            {
                BitmapSource bitmapSource = ImageHelpers.ConvertBitmapToBitmapSource(Args.bitmap);
                // Convert the image to be compatible with a WPF Image control

                if (Args.Blob != null)
                {
                    var blobSource = ImageHelpers.ConvertBitmapToBitmapSource((Bitmap)(Args.Blob.Contour));

                    System.Drawing.Rectangle rect = (System.Drawing.Rectangle)Args.Blob.BoundingBox;
                    System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(Args.bitmap);
                    System.Drawing.Pen pen = new System.Drawing.Pen(Args.IsLeftCamera ? System.Drawing.Color.Red : System.Drawing.Color.Blue, 2);
                    g.DrawRectangle(pen, rect);

                    if (Args.IsLeftCamera)
                    {
                        LeftBlob = Args.Blob;
                        LeftBlobCenter = $"{Args.Blob.Cx}, {Args.Blob.Cy}";
                        LeftImage = bitmapSource;
                        LeftBlobImage = blobSource;
                    }
                    else
                    {
                        RightBlob = Args.Blob;
                        RightBlobCenter = $"{Args.Blob.Cx}, {Args.Blob.Cy}";
                        RightImage = bitmapSource;
                        RightBlobImage = blobSource;
                    }

                    g.Dispose();
                }
                else
                {
                    if (Args.IsLeftCamera)
                    {
                        LeftImage = bitmapSource;
                        LeftBlobImage = null;
                    }
                    else
                    {
                        RightImage = bitmapSource;
                        RightBlobImage = null;
                    }
                }
                Processing = false;
            });
        }

        #region IDescribe

        public string Describe(string Preface = "") { return "WeldViewTestVM"; }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
