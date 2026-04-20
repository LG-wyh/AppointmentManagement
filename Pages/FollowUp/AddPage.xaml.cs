using System;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace AppointmentManagement.Pages.FollowUp
{
    public sealed partial class AddPage : Page
    {
        // 用来接收传过来的数据
        private VisitRecord _currentData;

        public AddPage()
        {
            InitializeComponent();
            dtFollowUp.Date = DateTime.Now;

        }

        // 加载待回访（核心规则）


        // 病历号自动回填
        // 页面导航完成后触发 → 接收数据
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // 3. 获取传递过来的数据
            if (e.Parameter != null && e.Parameter is VisitRecord data)
            {
                _currentData = data;

                // 4. 自动填充到 TextBox
                txtName.Text = data.Name;
                txtPhone.Text = data.Phone;
                txtMedicalNo.Text = data.MedicalNo;

            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {

            DateTime dtfollowupTime;
            if (dtFollowUp.Date.Year == 1601)
            {
                // 未选择 → 使用当前时间
                dtfollowupTime = DateTime.Now;
            }
            else
            {
                // 已选择 → 转换为 DateTime
                dtfollowupTime = dtFollowUp.Date.DateTime;
            }
            var medicalNo = txtMedicalNo.Text.Trim();
            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var wechat = txtWechat.Text.Trim();
            var followTime = dtfollowupTime;
            var content = txtContent.Text.Trim();
            var isFollowed = chkIsFollowed.IsChecked ?? false;

            using var conn = SqliteContext.GetConnection();
            var count = conn.ExecuteScalar<int>(
                "SELECT IFNULL(COUNT(*),0) FROM FollowUps WHERE MedicalNo=@MedicalNo",
                new { MedicalNo = medicalNo });

            var follow = new AppointmentManagement.Models.FollowUpRecord
            {
                MedicalNo = medicalNo,
                Name = name,
                Phone = phone,
                Wechat = wechat,
                FollowUpCount = count + 1,
                FollowUpTime = followTime,
                Content = content,
                IsFollowed = isFollowed
            };

            conn.Execute(@"INSERT INTO FollowUps 
                (MedicalNo,Name,Phone,Wechat,FollowUpCount,FollowUpTime,Content,IsFollowed) 
                VALUES (@MedicalNo,@Name,@Phone,@Wechat,@FollowUpCount,@FollowUpTime,@Content,@IsFollowed)", follow);

            // 刷新
            Frame.Navigate(typeof(Pages.WaitFollowUp.WaitPatients));
        }
    }
}