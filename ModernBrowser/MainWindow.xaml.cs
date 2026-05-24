using EmbedIO;
using EmbedIO.Files;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace ModernBrowser
{
    public partial class MainWindow : Window
    {
        private WebServer _server;
        private string _currentRootPath = null;

        private bool _isFullscreen = false;
        private Rect _normalBounds;
        private WindowState _normalState;

        // Native methods for handling maximise bounds
        private const int WM_GETMINMAXINFO = 0x0024;

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Add hook to restrict maximise to working area
            var handle = new WindowInteropHelper(this).Handle;
            var source = HwndSource.FromHwnd(handle);
            source.AddHook(WndProc);

            await InitializeWebView2Async();
            PromptFileSelection();
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_GETMINMAXINFO && !_isFullscreen)
            {
                var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);

                // Get work area in WPF units (independent of DPI)
                var workArea = SystemParameters.WorkArea;

                // Convert to screen pixels using the DPI scale
                var source = HwndSource.FromHwnd(hwnd);
                if (source?.CompositionTarget != null)
                {
                    var dpiX = source.CompositionTarget.TransformToDevice.M11;
                    var dpiY = source.CompositionTarget.TransformToDevice.M22;

                    mmi.ptMaxPosition.x = (int)(workArea.Left * dpiX);
                    mmi.ptMaxPosition.y = (int)(workArea.Top * dpiY);
                    mmi.ptMaxSize.x = (int)(workArea.Width * dpiX);
                    mmi.ptMaxSize.y = (int)(workArea.Height * dpiY);
                }

                Marshal.StructureToPtr(mmi, lParam, true);
                handled = true;
            }
            return IntPtr.Zero;
        }

        private async Task InitializeWebView2Async()
        {
            await WebView.EnsureCoreWebView2Async();
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            _server?.Dispose();
        }

        private void PromptFileSelection()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "HTML files (*.html;*.htm)|*.html;*.htm|All files (*.*)|*.*",
                Title = "Choose an HTML file to launch Pocket Server"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                StartServerForFolder(openFileDialog.FileName);
            }
            else if (WebView.Visibility != Visibility.Visible)
            {
                Application.Current.Shutdown();
            }
        }

        private void StartServerForFolder(string htmlFilePath)
        {
            if (_server != null)
            {
                _server.Dispose();
                _server = null;
                System.Threading.Thread.Sleep(500);
            }

            var directoryPath = Path.GetDirectoryName(htmlFilePath);
            _currentRootPath = directoryPath;

            try
            {
                _server = new WebServer(o => o
                        .WithUrlPrefix("http://localhost:8000")
                        .WithMode(HttpListenerMode.EmbedIO))
                    .WithModule(new FileModule("/",
                        new FileSystemProvider(directoryPath, true)));

                _server.RunAsync();
                System.Threading.Thread.Sleep(300);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server:\n{ex.Message}",
                                "Pocket Server", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (WebView.Visibility != Visibility.Visible)
            {
                WebView.Visibility = Visibility.Visible;
            }

            var relativeFilePath = htmlFilePath.Substring(directoryPath.Length)
                .TrimStart(Path.DirectorySeparatorChar)
                .Replace('\\', '/');

            WebView.Source = new Uri("http://localhost:8000/" + relativeFilePath);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F11)
            {
                e.Handled = true;
                ToggleFullscreen();
            }
        }

        private void ToggleFullscreen()
        {
            if (_isFullscreen)
            {
                // Restore normal bounds
                _isFullscreen = false;

                TitleBar.Visibility = Visibility.Visible;
                ResizeMode = ResizeMode.CanResizeWithGrip;

                Left = _normalBounds.Left;
                Top = _normalBounds.Top;
                Width = _normalBounds.Width;
                Height = _normalBounds.Height;
                WindowState = _normalState;

                BtnMaximize.Content = (_normalState == WindowState.Maximized) ? "❐" : "□";
            }
            else
            {
                // Save current bounds and enter full‑screen
                _normalBounds = new Rect(Left, Top, Width, Height);
                _normalState = WindowState;

                _isFullscreen = true;

                TitleBar.Visibility = Visibility.Collapsed;
                ResizeMode = ResizeMode.NoResize;

                WindowState = WindowState.Normal;   // allow manual bounds
                Left = 0;
                Top = 0;
                Width = SystemParameters.PrimaryScreenWidth;
                Height = SystemParameters.PrimaryScreenHeight;

                BtnMaximize.Content = "❐";
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            // Normal maximise/restore (respects taskbar thanks to the hook)
            if (_isFullscreen) return;

            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                BtnMaximize.Content = "□";
            }
            else
            {
                WindowState = WindowState.Maximized;
                BtnMaximize.Content = "❐";
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void FolderButton_Click(object sender, RoutedEventArgs e)
        {
            PromptFileSelection();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (WebView.CoreWebView2 != null)
                WebView.Reload();
        }
    }
}