using System.Collections.Generic;
using System.Linq;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppointmentManagement.Pages.Visit
{
    public sealed partial class QueryPage : Page
    {
        public QueryPage()
        {
            InitializeComponent();
            LoadDefaultData();
        }

        private void LoadDefaultData()
        {
            using var conn = SqliteContext.GetConnection();
            var list = conn.Query<VisitRecord>(@"
                SELECT * FROM Visits 
                WHERE VisitTime >= datetime('now','-7 days') 
                ORDER BY VisitTime DESC").ToList();
            listView.ItemsSource = list;
        }

        private void BtnQuery_Click(object sender, RoutedEventArgs e)
        {
            var name = txtName.Text.Trim();
            var medicalNo = txtMedicalNo.Text.Trim();

            using var conn = SqliteContext.GetConnection();
            var sql = @"SELECT * FROM Visits WHERE 1=1";
            if (!string.IsNullOrEmpty(name)) sql += " AND Name LIKE @Name";
            if (!string.IsNullOrEmpty(medicalNo)) sql += " AND MedicalNo = @MedicalNo";
            sql += " ORDER BY VisitTime DESC";

            var list = conn.Query<VisitRecord>(sql, new
            {
                Name = $"%{name}%",
                MedicalNo = medicalNo
            }).ToList();
            listView.ItemsSource = list;
        }

        private async void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var list = listView.ItemsSource as List<VisitRecord> ?? new List<VisitRecord>();
            // 调用通用导出方法
            AppointmentManagement.Common.AppHelper.ExportToExcel(list, "就诊记录");
        }
        private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var record = e.ClickedItem as VisitRecord;
            if (record == null) return;

            string info = $"【患者完整信息】\n\n" +
                          $"病历号：{record.MedicalNo}\n" +
                          $"姓名：{record.Name}\n" +
                          $"电话：{record.Phone}\n" +
                          $"就诊医生：{record.Doctor}\n" +
                          $"就诊次数：{record.VisitCount}\n" +
                          $"就诊类型：{record.Type}\n" +
                          $"处方天数：{record.PrescriptionDays}\n" +
                          $"挂号费：{record.RegisterFee}\n" +
                          $"退费情况：{record.RefundStatus}\n\n" +
                          $"就诊时间：{record.VisitTime}";

            var dialog = new ContentDialog
            {
                Title = "患者详情",
                Content = info,
                CloseButtonText = "关闭",
                XamlRoot = this.XamlRoot
            };

            dialog.ShowAsync();
        }
    }
}