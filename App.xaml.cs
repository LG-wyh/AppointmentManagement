using System;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppointmentManagement
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            
            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            SQLitePCL.Batteries.Init();
            _window = new MainWindow();
            _window.Activate();
            // 1. 获取当前窗口的句柄 (HWND)
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(_window);

            // 2. 通过句柄获取对应的 WindowId (这是修正的关键点)
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);

            // 3. 通过 WindowId 获取 AppWindow 对象，以进行窗口设置
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

            // 设置窗口的初始大小
            appWindow.Resize(new Windows.Graphics.SizeInt32(1700, 850));

            /** ✅ 修复：这里加上 System.IO. 就不报错了！
            string iconPath = System.IO.Path.Combine(
                AppContext.BaseDirectory,
                "Assets",
                "AppIcon.ico"
            );
           
            appWindow.SetIcon(iconPath);
            **/
            // 设置窗口的最小大小
            if (appWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
            {
                presenter.PreferredMinimumWidth = 1300;
                presenter.PreferredMinimumHeight = 800;
            }
        }


    }
}
