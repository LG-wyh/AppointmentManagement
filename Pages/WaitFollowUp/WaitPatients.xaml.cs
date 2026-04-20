using System;
using System.Linq;
using AppointmentManagement.Common;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppointmentManagement.Pages.WaitFollowUp
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class WaitPatients : Page
    {
        public WaitPatients()
        {
            InitializeComponent();
            LoadDefaultData();
        }
        private void LoadDefaultData()
        {

            listView.ItemsSource = AppHelper.GetNeedFollowUpList();
        }

        private void BtnQuery_Click(object sender, RoutedEventArgs e)
        {
            var name = txtName.Text.Trim();
            var txtmedicalno = txtMedicalNo.Text.Trim();

            using var conn = SqliteContext.GetConnection();
            var sql = @"SELECT * ,FLOOR(julianday(datetime(VisitTime, '+' || IFNULL(PrescriptionDays, 0) || ' days'), 'localtime') - julianday('now', 'localtime') ) AS FollowUpDays
                FROM Visits WHERE 1=1";
            if (!string.IsNullOrEmpty(name)) sql += " AND Name LIKE @Name";
            if (!string.IsNullOrEmpty(txtmedicalno)) sql += " AND MedicalNo = @MedicalNo";
            sql += " ORDER BY VisitTime DESC";

            var list = conn.Query<VisitRecord>(sql, new
            {
                Name = $"%{name}%",
                MedicalNo = txtmedicalno
            }).ToList();
            listView.ItemsSource = list;
        }

        private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectData = e.ClickedItem as VisitRecord;
            Frame.Navigate(typeof(FollowUp.AddPage), selectData);
        }
    }
}
