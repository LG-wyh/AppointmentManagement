using System.Collections.Generic;
using System.Linq;
using AppointmentManagement.Common;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppointmentManagement.Pages.Appointment
{
    public sealed partial class QueryPage : Page
    {
        public QueryPage()
        {
            InitializeComponent();
            LoadDefaultData();
        }

        // 加载近一周数据
        private void LoadDefaultData()
        {

            listView.ItemsSource = AppHelper.GetRecentPatientList();
        }

        // 查询
        private void BtnQuery_Click(object sender, RoutedEventArgs e)
        {
            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();

            using var conn = SqliteContext.GetConnection();
            var sql = @"SELECT * FROM Patients WHERE 1=1";
            if (!string.IsNullOrEmpty(name)) sql += " AND Name LIKE @Name";
            if (!string.IsNullOrEmpty(phone)) sql += " AND Phone LIKE @Phone";
            sql += " ORDER BY AppointmentTime DESC";

            var list = conn.Query<Patient>(sql, new
            {
                Name = $"%{name}%",
                Phone = $"%{phone}%"
            }).ToList();
            listView.ItemsSource = list;
        }
        private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var patient = e.ClickedItem as Patient;
            if (patient == null) return;

            string info = $"【患者完整信息】\n\n" +
                          $"病历号：{patient.MedicalNo}\n" +
                          $"姓名：{patient.Name}\n" +
                          $"电话：{patient.Phone}\n" +
                          $"微信：{patient.Wechat}\n" +
                          $"预约时间：{patient.AppointmentTime:yyyy-MM-dd HH:mm}\n" +
                          $"来源：{patient.Source}\n" +
                          $"医生：{patient.Doctor}\n" +
                          $"平台：{patient.Platform}\n\n" +
                          $"预约内容：{patient.Content}";

            var dialog = new ContentDialog
            {
                Title = "患者详情",
                Content = info,
                CloseButtonText = "关闭",
                XamlRoot = this.XamlRoot
            };

            dialog.ShowAsync();
        }

        // 导出Excel
        private async void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var list = listView.ItemsSource as List<Patient> ?? new List<Patient>();
            // 调用通用导出方法
            AppointmentManagement.Common.AppHelper.ExportToExcel(list, "预约记录");
        }
    }
}