using System;
using System.Collections.Generic;

namespace AdminStaff.Core
{
    public class AdminStaff
    {
        public string AdminID { get; private set; }
        public string Name { get; set; }
        public string Email { get; set; }
        private List<string> GeneratedMaps { get; set; }
        private List<string> GeneratedReports { get; set; }

        public AdminStaff(string adminId, string name, string email)
        {
            AdminID = adminId;
            Name = name;
            Email = email;
            GeneratedMaps = new List<string>();
            GeneratedReports = new List<string>();
        }

        // دالة 1: توليد خريطة جلوس
        public bool GenerateMap(string roomId, int capacity)
        {
            if (string.IsNullOrEmpty(roomId))
                throw new ArgumentException("Room ID cannot be empty");

            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0");

            string mapId = $"MAP_{roomId}_{DateTime.Now:yyyyMMddHHmmss}";
            GeneratedMaps.Add(mapId);
            
            return true;
        }

        // دالة 2: توزيع التقرير
        public bool DistributeReport(string reportName, string targetDepartment)
        {
            if (string.IsNullOrEmpty(reportName))
                throw new ArgumentException("Report name cannot be empty");

            if (string.IsNullOrEmpty(targetDepartment))
                throw new ArgumentException("Target department cannot be empty");

            string reportId = $"RPT_{reportName}_{DateTime.Now:yyyyMMdd}";
            GeneratedReports.Add(reportId);
            
            return true;
        }

        // دالة 3: الحصول على عدد الخرائط المولدة
        public int GetGeneratedMapsCount()
        {
            return GeneratedMaps.Count;
        }

        // دالة 4: الحصول على عدد التقارير المولدة
        public int GetGeneratedReportsCount()
        {
            return GeneratedReports.Count;
        }

        // دالة 5: تنظيف البيانات
        public void ClearAllData()
        {
            GeneratedMaps.Clear();
            GeneratedReports.Clear();
        }
    }
}