using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using AppointmentManagement.Data;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT.Interop;

namespace AppointmentManagement
{
    public sealed partial class MainWindow : Window
    {
        private string? _tempIconPath;

        public MainWindow()
        {
            this.InitializeComponent();
            this.Title = "预约患者管理";  // ← 添加这一行
            SqliteContext.InitDatabase();

            // 设置窗口图标（从嵌入资源提取到临时文件）
            SetWindowIcon();

            // 默认首页
            MainFrame.Navigate(typeof(Pages.WaitFollowUp.WaitPatients));

            // 窗口关闭时删除临时图标文件
            this.Closed += (s, e) =>
            {
                if (_tempIconPath != null && File.Exists(_tempIconPath))
                    File.Delete(_tempIconPath);
            };
        }

        private void SetWindowIcon()
        {
            try
            {
                // 方法：从当前正在运行的 exe 的资源中提取图标并保存到临时文件
                // 注意：System.Drawing.Icon.ExtractAssociatedIcon 在单文件模式下可能失败，改用以下方式更可靠

                // 1. 获取当前 exe 的路径（单文件模式下是临时解压的路径，但图标资源仍存在）
                string exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
                    return;

                // 2. 使用 ExtractAssociatedIcon（仍然尝试，但可能失败）
                using (var appIcon = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                {
                    if (appIcon != null)
                    {
                        _tempIconPath = Path.Combine(Path.GetTempPath(), $"app_icon_{Guid.NewGuid()}.ico");
                        using (var fs = new FileStream(_tempIconPath, FileMode.Create))
                        {
                            appIcon.Save(fs);
                        }

                        // 获取 AppWindow 并设置图标
                        IntPtr hwnd = WindowNative.GetWindowHandle(this);
                        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
                        var appWindow = AppWindow.GetFromWindowId(windowId);
                        appWindow.SetIcon(_tempIconPath);
                        return; // 成功则退出
                    }
                }

                // 3. 如果 ExtractAssociatedIcon 失败，尝试从嵌入资源直接加载（备用方案）
                // 这需要你手动将 .ico 文件作为嵌入资源，这里不展开，因为一般上一步能成功
                Debug.WriteLine("ExtractAssociatedIcon 失败，无法设置窗口图标。");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"设置图标失败: {ex.Message}");
            }
        }

        private void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            var item = args.InvokedItemContainer as NavigationViewItem;
            if (item == null || string.IsNullOrEmpty(item.Tag?.ToString()))
                return;

            string tag = item.Tag.ToString();
            var currentPageType = MainFrame.Content?.GetType();
            Type targetPageType = null;

            switch (tag)
            {
                case "AppointmentAdd":
                    targetPageType = typeof(Pages.Appointment.AddPage);
                    break;
                case "AppointmentQuery":
                    targetPageType = typeof(Pages.Appointment.QueryPage);
                    break;
                case "VisitAdd":
                    targetPageType = typeof(Pages.Visit.RecentPatient);
                    break;
                case "VisitQuery":
                    targetPageType = typeof(Pages.Visit.QueryPage);
                    break;
                case "FollowUpAdd":
                    targetPageType = typeof(Pages.WaitFollowUp.WaitPatients);
                    break;
                case "FollowUpQuery":
                    targetPageType = typeof(Pages.FollowUp.QueryPage);
                    break;
                default:
                    return;
            }

            if (targetPageType != null && currentPageType != targetPageType)
            {
                MainFrame.Navigate(targetPageType);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(typeof(Pages.WaitFollowUp.WaitPatients));
        }
    }
}