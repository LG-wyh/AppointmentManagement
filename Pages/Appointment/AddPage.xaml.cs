using System;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AppointmentManagement.Pages.Appointment
{
    public sealed partial class AddPage : Page
    {

        public AddPage()
        {
            InitializeComponent();
            dtAppointment.Date = DateTime.Now;
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // ========== 必填项校验：姓名 + 电话 ==========
            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();

            // 1. 姓名不能为空
            if (string.IsNullOrWhiteSpace(name))
            {
                await new ContentDialog
                {
                    Title = "提示",
                    Content = "姓名为必填项，请填写！",
                    CloseButtonText = "确定",
                    XamlRoot = XamlRoot
                }.ShowAsync();
                return;
            }

            // 2. 电话不能为空
            if (string.IsNullOrWhiteSpace(phone))
            {
                await new ContentDialog
                {
                    Title = "提示",
                    Content = "电话为必填项，请填写！",
                    CloseButtonText = "确定",
                    XamlRoot = XamlRoot
                }.ShowAsync();
                return;
            }

            // 🔥 修复日期取值（正确写法）
            DateTime appointmentTime;
            if (dtAppointment.Date.Year == 1601)
            {
                // 未选择 → 使用当前时间
                appointmentTime = DateTime.Now;
            }
            else
            {
                // 已选择 → 转换为 DateTime
                appointmentTime = dtAppointment.Date.DateTime;
            }

            var patient = new Patient
            {
                MedicalNo = txtMedicalNo.Text,
                Name = txtName.Text,
                Phone = txtPhone.Text,
                Wechat = txtWechat.Text,
                AppointmentTime = appointmentTime,
                Source = txtSource.Text,
                Doctor = txtDoctor.Text,
                Platform = txtPlatform.Text,
                Content = txtContent.Text
            };

            using var conn = SqliteContext.GetConnection();
            conn.Execute(@"INSERT INTO Patients 
                    (UniqueNo,MedicalNo,Name,Phone,Wechat,AppointmentTime,Source,Doctor,Platform,Content,CreateTime) 
                    VALUES (@UniqueNo,@MedicalNo,@Name,@Phone,@Wechat,@AppointmentTime,@Source,@Doctor,@Platform,@Content,@CreateTime)", patient);

            // 成功提示
            await new ContentDialog
            {
                Title = "成功",
                Content = "预约信息保存成功！",
                CloseButtonText = "确定",
                XamlRoot = XamlRoot
            }.ShowAsync();
            Frame.Navigate(typeof(AddPage));// 刷新
        }


    }

}
