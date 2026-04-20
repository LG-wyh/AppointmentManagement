using System.Linq;
using AppointmentManagement.Common;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AppointmentManagement.Pages.Visit
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class RecentPatient : Page
    {
        public RecentPatient()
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
            var selectData = e.ClickedItem as Patient;
            Frame.Navigate(typeof(AddPage), selectData);
        }
    }
}
