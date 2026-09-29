using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using PasswordGenerator.ViewModels;

namespace PasswordGenerator
{
    /// <summary>
    /// Logika interakcji dla okna głównego MainWindow.xaml
    /// Obsługuje skalowanie DPI, dopasowanie do obszaru roboczego,
    /// płynne przeciąganie i natywną zmianę rozmiaru okna.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            // Automatyczne dopasowanie do ekranu przy wysokim skalowaniu DPI (np. 125%, 150%)
            double workAreaHeight = SystemParameters.WorkArea.Height;
            if (Height > workAreaHeight - 30)
            {
                Height = Math.Max(MinHeight, workAreaHeight - 30);
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var handle = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle)?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_NCHITTEST = 0x0084;
            if (msg == WM_NCHITTEST && WindowState == WindowState.Normal)
            {
                int x = lParam.ToInt32() & 0xffff;
                int y = (lParam.ToInt32() >> 16) & 0xffff;
                if (x > 32767) x -= 65536;
                if (y > 32767) y -= 65536;

                Point pt = PointFromScreen(new Point(x, y));
                const double border = 12;

                bool isLeft = pt.X <= border;
                bool isRight = pt.X >= ActualWidth - border;
                bool isTop = pt.Y <= border;
                bool isBottom = pt.Y >= ActualHeight - border;

                if (isTop && isLeft) { handled = true; return (IntPtr)13; /* HTTOPLEFT */ }
                if (isTop && isRight) { handled = true; return (IntPtr)14; /* HTTOPRIGHT */ }
                if (isBottom && isLeft) { handled = true; return (IntPtr)16; /* HTBOTTOMLEFT */ }
                if (isBottom && isRight) { handled = true; return (IntPtr)17; /* HTBOTTOMRIGHT */ }
                if (isLeft) { handled = true; return (IntPtr)10; /* HTLEFT */ }
                if (isRight) { handled = true; return (IntPtr)11; /* HTRIGHT */ }
                if (isTop) { handled = true; return (IntPtr)12; /* HTTOP */ }
                if (isBottom) { handled = true; return (IntPtr)15; /* HTBOTTOM */ }
            }
            return IntPtr.Zero;
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                if (e.ClickCount == 2)
                {
                    ToggleMaximize();
                }
                else
                {
                    DragMove();
                }
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            ToggleMaximize();
        }

        private void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);
            if (WindowState == WindowState.Maximized)
            {
                RootBorder.CornerRadius = new CornerRadius(0);
                RootBorder.Margin = new Thickness(0);
                if (WindowShadow != null) WindowShadow.Opacity = 0.0;
                MaximizeIconText.Text = "❐";
                MaximizeButton.ToolTip = "Przywróć okno w dół";
            }
            else if (WindowState == WindowState.Normal)
            {
                RootBorder.CornerRadius = new CornerRadius(16);
                RootBorder.Margin = new Thickness(12);
                if (WindowShadow != null) WindowShadow.Opacity = 0.35;
                MaximizeIconText.Text = "▢";
                MaximizeButton.ToolTip = "Maksymalizuj / Przywróć okno";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}