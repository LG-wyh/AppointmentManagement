using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AppointmentManagement.Data;
using AppointmentManagement.Models;
using Dapper;
using OfficeOpenXml;
using Windows.Storage;

namespace AppointmentManagement.Common
{
    public static class AppHelper
    {
        public static List<Patient> GetRecentPatientList()
        {
            using var conn = SqliteContext.GetConnection();
            return conn.Query<Patient>(@"
                SELECT p.* 
                FROM Patients p
                INNER JOIN (
                    SELECT MedicalNo, MAX(AppointmentTime) AS LatestTime
                    FROM Patients
                    WHERE AppointmentTime >= datetime('now', '-7 days')
                    GROUP BY MedicalNo
                ) latest ON p.MedicalNo = latest.MedicalNo AND p.AppointmentTime = latest.LatestTime
                ORDER BY p.AppointmentTime DESC
            ").AsList();

        }
        #region 【核心】回访提醒规则：获取待回访患者
        public static List<VisitRecord> GetNeedFollowUpList()
        {
            using var conn = SqliteContext.GetConnection();
            return conn.Query<VisitRecord>(@"
                SELECT v.* ,
                    FLOOR(julianday(datetime(v.VisitTime, '+' || IFNULL(v.PrescriptionDays, 0) || ' days'), 'localtime') - julianday('now', 'localtime') ) AS FollowUpDays 
                    FROM Visits v
                INNER JOIN (
                    SELECT MedicalNo, MAX(VisitTime) AS LatestTime
                    FROM Visits
                    GROUP BY MedicalNo
                ) latest ON v.MedicalNo = latest.MedicalNo AND v.VisitTime = latest.LatestTime
                LEFT JOIN (
                    SELECT MedicalNo, COUNT(*) as cnt 
                    FROM FollowUps 
                    GROUP BY MedicalNo
                ) f ON v.MedicalNo = f.MedicalNo
                WHERE
                    v.VisitCount - IFNULL(f.cnt,0) >= 1 
                    AND datetime(v.VisitTime,'+'||IFNULL(v.PrescriptionDays, 0)||' days','-3 days') <= datetime('now')
                ORDER BY datetime(v.VisitTime,'+'||IFNULL(v.PrescriptionDays, 0)||' days','-3 days') ASC
            ").AsList();
        }
        #endregion

        #region 【通用】Excel导出（所有页面共用）
        public static async void ExportToExcel<T>(List<T> dataList, string sheetName)
        {
            ExcelPackage.License.SetNonCommercialPersonal("WYH");

            var fileName = $"{sheetName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            // 获取存储文件夹（自动回退）
            var folder = await GetWritableFolderAsync();
            var file = await folder.CreateFileAsync(fileName, CreationCollisionOption.ReplaceExisting);

            using var fs = new FileStream(file.Path, FileMode.Create);
            using var package = new ExcelPackage();

            var sheet = package.Workbook.Worksheets.Add(sheetName);
            sheet.Cells["A1"].LoadFromCollection(dataList, true);
            package.SaveAs(fs);

            // 导出后自动打开文件
            await Windows.System.Launcher.LaunchFileAsync(file);
        }
        // 辅助方法：获取可写入的文件夹（兼容有无包标识）
        private static async Task<Windows.Storage.StorageFolder> GetWritableFolderAsync()
        {
            try
            {
                // 尝试使用应用自身的本地文件夹（需要包标识）
                return ApplicationData.Current.LocalFolder;
            }
            catch (System.InvalidOperationException ex) when (ex.HResult == unchecked((int)0x80073D54))
            {
                // 没有包标识时，回退到系统 %LOCALAPPDATA%\AppointmentManagement
                string fallbackPath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AppointmentManagement");

                // 确保目录存在
                System.IO.Directory.CreateDirectory(fallbackPath);

                // 将普通路径转换为 StorageFolder（以便后续 CreateFileAsync 使用）
                return await Windows.Storage.StorageFolder.GetFolderFromPathAsync(fallbackPath);
            }
        }
        #endregion
    }
}