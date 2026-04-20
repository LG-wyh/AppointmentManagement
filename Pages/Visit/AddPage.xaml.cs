using System;
using System.Xml.Linq;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppointmentManagement.Pages.Visit
{
    public sealed partial class AddPage : Page
    {
        // 用来接收传过来的数据
        private Patient _currentData;
        public AddPage()
        {
            InitializeComponent();
            dtVisitTime.Date = DateTime.Now;
        }
        // 页面导航完成后触发 → 接收数据
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // 3. 获取传递过来的数据
            if (e.Parameter != null && e.Parameter is Patient data)
            {
                _currentData = data;

                // 4. 自动填充到 TextBox
                txtName.Text = data.Name;
                txtPhone.Text = data.Phone;
                txtDoctor.Text = data.Doctor;

            }
            using var conn = SqliteContext.GetConnection();
            var medicalNo = conn.ExecuteScalar<int?>(
                "SELECT MedicalNo FROM Visits WHERE Name=@Name AND Phone=@Phone",
                new { Name = txtName.Text, Phone = txtPhone.Text });

            if (medicalNo.HasValue)
            {
                txtMedicalNo.Text = medicalNo.Value.ToString();
            }
            else
            {
                txtMedicalNo.Text = string.Empty; // 无病号时清空文本框
            }


        }
       
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var medicalNo = txtMedicalNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(medicalNo))
            {
                var dialog = new ContentDialog
                {
                    Title = "提示",
                    Content = "病历号为必填项，请填写！",
                    CloseButtonText = "确定",
                    XamlRoot = this.XamlRoot
                };
                _ = dialog.ShowAsync();
                return; // 终止保存操作
            }
            DateTime visitTime;
            if (dtVisitTime.Date.Year == 1601)
            {
                // 未选择 → 使用当前时间
                visitTime = DateTime.Now;
            }
            else
            {
                // 已选择 → 转换为 DateTime
                visitTime = dtVisitTime.Date.DateTime;
            }

            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var doctor = txtDoctor.Text.Trim();
            var type = (cboType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "线下";
            var prescriptionDays = int.TryParse(txtPrescriptionDays.Text, out int d) ? d : 0;
            var fee = decimal.TryParse(txtRegisterFee.Text, out decimal f) ? f : 0;
            var refund = (txtRefundStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "未退费";
            var visittime = visitTime;

            // 自动计算就诊次数
            using var conn = SqliteContext.GetConnection();
            var oldCount = conn.ExecuteScalar<int>(
                "SELECT IFNULL(COUNT(MedicalNo),0) FROM Visits WHERE MedicalNo=@MedicalNo",
                new { MedicalNo = medicalNo });

            var visit = new AppointmentManagement.Models.VisitRecord
            {
                MedicalNo = medicalNo,
                Name = name,
                Phone = phone,
                Doctor = doctor,
                Type = type,
                VisitCount = oldCount + 1,
                PrescriptionDays = prescriptionDays,
                RegisterFee = fee,
                RefundStatus = refund,
                VisitTime = visittime
            };

            // 保存就诊
            conn.Execute(@"INSERT INTO Visits 
                (MedicalNo,Name,Phone,Doctor,Type,VisitCount,PrescriptionDays,RegisterFee,RefundStatus,VisitTime) 
                VALUES (@MedicalNo,@Name,@Phone,@Doctor,@Type,@VisitCount,@PrescriptionDays,@RegisterFee,@RefundStatus,@VisitTime)", visit);

            // 自动回填预约表病历号
            conn.Execute(@"UPDATE Patients 
                SET MedicalNo=@MedicalNo WHERE Name=@Name AND Phone=@Phone AND MedicalNo =''",
                new { MedicalNo = visit.MedicalNo, Name = name, Phone = phone });
            // 保存成功提示
            var successDialog = new ContentDialog
            {
                Title = "成功",
                Content = "就诊记录保存完成！",
                CloseButtonText = "确定",
                XamlRoot = this.XamlRoot
            };
            _ = successDialog.ShowAsync();
            // 刷新
            Frame.Navigate(typeof(RecentPatient));
        }
    }
}