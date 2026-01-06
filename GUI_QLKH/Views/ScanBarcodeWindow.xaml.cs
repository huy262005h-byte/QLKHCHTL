using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;

namespace GUI_QLKH.Views
{
    public partial class ScanBarcodeWindow : Window
    {
        public string ScannedBarcode { get; private set; }
        private FilterInfoCollection _videoDevices;
        private VideoCaptureDevice _videoSource;
        private bool _isReadingResponse = false;

        public ScanBarcodeWindow()
        {
            InitializeComponent();
            Loaded += ScanBarcodeWindow_Loaded;
        }

        private void ScanBarcodeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (_videoDevices.Count > 0)
                {
                    foreach (FilterInfo device in _videoDevices)
                    {
                        cboCameras.Items.Add(device.Name);
                    }
                    cboCameras.SelectedIndex = 0;
                }
                else
                {
                    btnToggleCamera.IsEnabled = false;
                    MessageBox.Show("Không tìm thấy camera!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo camera: " + ex.Message);
            }
        }

        private void BtnToggleCamera_Click(object sender, RoutedEventArgs e)
        {
            if (_videoSource != null && _videoSource.IsRunning)
            {
                StopCamera();
                btnToggleCamera.Content = "Bật Camera";
            }
            else
            {
                StartCamera();
                btnToggleCamera.Content = "Tắt Camera";
            }
        }

        private void StartCamera()
        {
            if (cboCameras.SelectedIndex < 0) return;

            _videoSource = new VideoCaptureDevice(_videoDevices[cboCameras.SelectedIndex].MonikerString);
            _videoSource.NewFrame += VideoSource_NewFrame;
            _videoSource.Start();
        }

        private void StopCamera()
        {
            if (_videoSource != null && _videoSource.IsRunning)
            {
                _videoSource.SignalToStop();
                _videoSource.WaitForStop(); // Wait nicely
                _videoSource = null;
            }
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();
                
                // Decode barcode
                if (!_isReadingResponse)
                {
                    BarcodeReader reader = new BarcodeReader();
                    var result = reader.Decode(bitmap);
                    if (result != null)
                    {
                        _isReadingResponse = true; // Lock to prevent multiple reads
                        
                        // Because this is a background thread, dispatch to UI
                        // Use BeginInvoke to prevent blocking the video thread
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            txtBarcode.Text = result.Text;
                            System.Media.SystemSounds.Beep.Play(); // Feedback
                            Confirm(); // Auto-confirm, Close() will call StopCamera which waits for stop
                        }));
                        
                        // Signal stop immediately from background thread if possible, 
                        // but Close() (called via Confirm) will handle safe shutdown logic.
                        // We avoid calling _videoSource.WaitForStop() here directly on background thread 
                        // because NewFrame is running on it.
                        _videoSource.SignalToStop();
                        
                        bitmap.Dispose();
                        return; // <--- CRITICAL: Exit immediately to avoid hitting Dispatcher.Invoke below
                    }
                }

                // Show on UI
                if (!_isReadingResponse) // Double check
                {
                    Dispatcher.Invoke(() =>
                    {
                        imgVideo.Source = BitmapToImageSource(bitmap);
                    });
                }
                
                bitmap.Dispose();
            }
            catch { }
        }

        private BitmapImage BitmapToImageSource(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapimage = new BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();
                return bitmapimage;
            }
        }

        private void CboCameras_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StopCamera();
            btnToggleCamera.Content = "Bật Camera";
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            StopCamera();
        }

        // Manual Input Logic
        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            Confirm();
        }

        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Confirm();
            }
        }

        private void Confirm()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                // Only show warning if manually confirming without text
                if (IsActive) MessageBox.Show("Vui lòng nhập hoặc quét mã vạch!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ScannedBarcode = txtBarcode.Text.Trim();
            DialogResult = true;
            Close();
        }
    }
}
