using Xunit;
using System;

namespace AdminStaff.Core.Tests
{
    public class AdminStaffTests
    {
        [Fact]
        public void Constructor_ShouldInitializeCorrectly()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            
            Assert.Equal("ADM001", admin.AdminID);
            Assert.Equal("Ahmed", admin.Name);
            Assert.Equal("ahmed@uni.edu", admin.Email);
        }

        [Fact]
        public void GenerateMap_ShouldReturnTrue_WhenValidData()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            bool result = admin.GenerateMap("ROOM101", 30);
            
            Assert.True(result);
            Assert.Equal(1, admin.GetGeneratedMapsCount());
        }

        [Fact]
        public void GenerateMap_ShouldThrowException_WhenRoomIdIsEmpty()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            
            Assert.Throws<ArgumentException>(() => admin.GenerateMap("", 30));
        }

        [Fact]
        public void GenerateMap_ShouldThrowException_WhenCapacityIsInvalid()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            
            Assert.Throws<ArgumentException>(() => admin.GenerateMap("ROOM101", 0));
        }

        [Fact]
        public void DistributeReport_ShouldReturnTrue_WhenValidData()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            bool result = admin.DistributeReport("AttendanceReport", "ExamsDept");
            
            Assert.True(result);
            Assert.Equal(1, admin.GetGeneratedReportsCount());
        }

        [Fact]
        public void DistributeReport_ShouldThrowException_WhenReportNameIsEmpty()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            
            Assert.Throws<ArgumentException>(() => admin.DistributeReport("", "ExamsDept"));
        }

        [Fact]
        public void ClearAllData_ShouldResetAllCounts()
        {
            var admin = new AdminStaff("ADM001", "Ahmed", "ahmed@uni.edu");
            admin.GenerateMap("ROOM101", 30);
            admin.DistributeReport("Report1", "Dept1");
            
            admin.ClearAllData();
            
            Assert.Equal(0, admin.GetGeneratedMapsCount());
            Assert.Equal(0, admin.GetGeneratedReportsCount());
        }
    }
}