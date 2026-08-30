using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using Microsoft.Web.WebView2.Core;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ui_avalonia.Controls
{
    /// <summary>
    /// Nhúng WebView2 vào Avalonia bằng CoreWebView2Controller (không dùng WinForms wrapper).
    /// CoreWebView2 dùng Win32 message pump của Avalonia nên không bị deadlock.
    /// </summary>
    public class WebView2Host : NativeControlHost
    {
        private IntPtr _hwnd = IntPtr.Zero;
        private CoreWebView2Controller? _controller;
        private string _pendingSource = string.Empty;
        private bool _isInitialized = false;

        #region Win32 interop

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateWindowEx(
            uint dwExStyle, string lpClassName, string lpWindowName,
            uint dwStyle, int X, int Y, int nWidth, int nHeight,
            IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        private const uint WS_CHILD       = 0x40000000;
        private const uint WS_VISIBLE     = 0x10000000;
        private const uint WS_CLIPCHILDREN = 0x02000000;
        private const uint WS_CLIPSIBLINGS = 0x04000000;
        private const uint SWP_NOZORDER   = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        #endregion

        public static readonly StyledProperty<string> SourceProperty =
            AvaloniaProperty.Register<WebView2Host, string>(nameof(Source), defaultValue: string.Empty);

        public string Source
        {
            get => GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return base.CreateNativeControlCore(parent);

            // Tạo Win32 window con để làm host cho CoreWebView2Controller.
            _hwnd = CreateWindowEx(
                0,
                "STATIC",
                "",
                WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN | WS_CLIPSIBLINGS,
                0, 0, 100, 100,
                parent.Handle,
                IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            if (_hwnd == IntPtr.Zero)
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] CreateWindowEx failed: {Marshal.GetLastWin32Error()}");
                return base.CreateNativeControlCore(parent);
            }

            _pendingSource = Source;

            // Khởi tạo không đồng bộ — KHÔNG block UI thread
            _ = InitializeCoreAsync();

            return new PlatformHandle(_hwnd, "HWND");
        }

        private async Task InitializeCoreAsync()
        {
            if (_hwnd == IntPtr.Zero) return;
            try
            {
                var userDataFolder = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AuraLink", "WebView2Cache");

                // Tạo môi trường WebView2
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);

                // Tạo controller gắn thẳng vào HWND
                _controller = await env.CreateCoreWebView2ControllerAsync(_hwnd);

                _controller.CoreWebView2.Settings.IsStatusBarEnabled = false;
                _controller.CoreWebView2.Settings.IsSwipeNavigationEnabled = false;
                _controller.IsVisible = true;

                _isInitialized = true;

                // Sau khi init xong async, control đã được layout xong và có kích thước thực.
                // Cần cập nhật bounds trên UI thread rồi mới điều hướng.
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    // Đồng bộ kích thước Win32 window (sử dụng physical pixels)
                    if (_hwnd != IntPtr.Zero)
                    {
                        var b = Bounds;
                        var topLevel = TopLevel.GetTopLevel(this);
                        double scaling = topLevel?.RenderScaling ?? 1.0;
                        int w = (int)(b.Width * scaling);
                        int h = (int)(b.Height * scaling);
                        if (w > 0 && h > 0)
                            SetWindowPos(_hwnd, IntPtr.Zero, 0, 0, w, h, SWP_NOZORDER | SWP_NOACTIVATE);
                    }

                    // Đồng bộ bounds cho CoreWebView2Controller
                    UpdateControllerBounds();

                    // Điều hướng đến URL
                    if (!string.IsNullOrEmpty(_pendingSource))
                        NavigateSafe(_pendingSource);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] Init error: {ex.Message}");
            }
        }

        private void NavigateSafe(string url)
        {
            if (_controller?.CoreWebView2 == null) return;
            try
            {
                if (Uri.TryCreate(url, UriKind.Absolute, out _))
                    _controller.CoreWebView2.Navigate(url);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] Navigate error: {ex.Message}");
            }
        }

        private void UpdateControllerBounds()
        {
            if (_controller == null || _hwnd == IntPtr.Zero) return;
            var b = Bounds;
            if (b.Width > 0 && b.Height > 0)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                double scaling = topLevel?.RenderScaling ?? 1.0;

                _controller.RasterizationScale = scaling;
                _controller.Bounds = new System.Drawing.Rectangle(
                    0, 0, (int)(b.Width * scaling), (int)(b.Height * scaling));
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null)
            {
                topLevel.ScalingChanged += OnScalingChanged;
            }
            UpdateControllerBounds();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null)
            {
                topLevel.ScalingChanged -= OnScalingChanged;
            }
        }

        private void OnScalingChanged(object? sender, EventArgs e)
        {
            if (_hwnd != IntPtr.Zero)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                double scaling = topLevel?.RenderScaling ?? 1.0;
                var b = Bounds;
                int w = (int)(b.Width * scaling);
                int h = (int)(b.Height * scaling);
                if (w > 0 && h > 0)
                {
                    SetWindowPos(_hwnd, IntPtr.Zero, 0, 0, w, h, SWP_NOZORDER | SWP_NOACTIVATE);
                }
            }
            UpdateControllerBounds();
        }

        protected override void OnSizeChanged(SizeChangedEventArgs e)
        {
            base.OnSizeChanged(e);

            if (_hwnd != IntPtr.Zero)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                double scaling = topLevel?.RenderScaling ?? 1.0;
                SetWindowPos(_hwnd, IntPtr.Zero,
                    0, 0, (int)(e.NewSize.Width * scaling), (int)(e.NewSize.Height * scaling),
                    SWP_NOZORDER | SWP_NOACTIVATE);
            }

            UpdateControllerBounds();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            // Lắng nghe Bounds thay đổi (sau layout pass) để cập nhật controller
            if (change.Property == BoundsProperty)
            {
                UpdateControllerBounds();
                return;
            }

            if (change.Property != SourceProperty) return;

            var url = Source;
            if (string.IsNullOrEmpty(url)) return;

            if (_isInitialized)
                NavigateSafe(url);
            else
                _pendingSource = url;
        }

        protected override void DestroyNativeControlCore(IPlatformHandle control)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                _controller?.Close();
                _controller = null;
                _isInitialized = false;

                if (_hwnd != IntPtr.Zero)
                {
                    DestroyWindow(_hwnd);
                    _hwnd = IntPtr.Zero;
                }
            }
            else
            {
                base.DestroyNativeControlCore(control);
            }
        }
    }
}
