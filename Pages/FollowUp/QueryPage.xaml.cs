using System.Collections.Generic;
using System.Linq;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppointmentManagement.Pages.FollowUp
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
            var list = conn.Query<FollowUpRecord>(@"
                SELECT * FROM FollowUps 
                WHERE FollowUpTime >= datetime('now','-7 days') 
                ORDER BY FollowUpTime DESC").ToList();
            listView.ItemsSource = list;
        }

        private void BtnQuery_Click(object sender, RoutedEventArgs e)
        {
            var name = txtName.Text.Trim();
            var medicalNo = txtMedicalNo.Text.Trim();

            using var conn = SqliteContext.GetConnection();
            var sql = @"SELECT * FROM FollowUps WHERE 1=1";
            if (!string.IsNullOrEmpty(name)) sql += " AND Name LIKE @Name";
            if (!string.IsNullOrEmpty(medicalNo)) sql += " AND MedicalNo = @MedicalNo";
            sql += " ORDER BY FollowUpTime DESC";

            var list = conn.Query<FollowUpRecord>(sql, new
            {
                Name = $"%{name}%",
                MedicalNo = medicalNo
            }).ToList();
            listView.ItemsSource = list;
        }

        private async void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var list = listView.ItemsSource as List<FollowUpRecord> ?? new List<FollowUpRecord>();
            // 调用通用导出方法
            AppointmentManagement.Common.AppHelper.ExportToExcel(list, "回访记录");
        }
        private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var follow = e.ClickedItem as FollowUpRecord;
            if (follow == null) return;

            string info = $"【患者完整信息】\n\n" +
                          $"病历号：{follow.MedicalNo}\n" +
                          $"姓名：{follow.Name}\n" +
                          $"电话：{follow.Phone}\n" +
                          $"微信：{follow.Wechat}\n" +
                          $"回访次数：{follow.FollowUpCount}\n" +
                          $"回访时间：{follow.FollowUpTime:yyyy-MM-dd HH:mm}\n" +
                          $"状态：{(follow.IsFollowed ? "已回访" : "未回访")}\n\n" +
                          $"回访内容：{follow.Content}";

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