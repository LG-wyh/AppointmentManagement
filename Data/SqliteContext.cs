using System.IO;
using Dapper;
using Microsoft.Data.Sqlite;

namespace AppointmentManagement.Data
{
    public static class SqliteContext
    {
        private static string dbPath = Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, "Appointment.db");
        private static string connStr = $"Data Source={dbPath}";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection("Data Source=Appointment.db");
        }
        public static void InitDatabase()
        {
            using var conn = GetConnection();
            conn.Open();

            // 预约患者表
            conn.Execute(@"CREATE TABLE IF NOT EXISTS Patients (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UniqueNo TEXT, MedicalNo TEXT, Name TEXT, Phone TEXT, Wechat TEXT,
                AppointmentTime DATETIME, Source TEXT, Doctor TEXT, Platform TEXT, Content TEXT, CreateTime DATETIME)");

            // 就诊表
            conn.Execute(@"CREATE TABLE IF NOT EXISTS Visits (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MedicalNo TEXT, Name TEXT, Phone TEXT, Doctor TEXT, Type TEXT, VisitCount INTEGER,
                PrescriptionDays INTEGER, RegisterFee DECIMAL, RefundStatus TEXT, VisitTime DATETIME)");

            // 回访表
            conn.Execute(@"CREATE TABLE IF NOT EXISTS FollowUps (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MedicalNo TEXT, Name TEXT, Phone TEXT, Wechat TEXT, FollowUpCount INTEGER,
                FollowUpTime DATETIME, Content TEXT, IsFollowed BOOLEAN)");
        }
    }
}