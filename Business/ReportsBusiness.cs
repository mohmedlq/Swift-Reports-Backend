using System;
using System.Collections.Generic;
using DataAccess;
using DTOs;

namespace Business
{
    public class ReportBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ReportID { get; set; }
        public int CustomerID { get; set; }
        public string ReportTitle { get; set; }
        public string ActivityGoals { get; set; }
        public enReportType ReportType { get; set; }
        public DateTime Date { get; set; }
        public string SchoolName { get; set; }
        public int TotalParticipateStudents { get; set; }
        public List<ReportImageDTO> Images { get; set; } = new List<ReportImageDTO>();

        public ReportDTO ReportDTO
        {
            get
            {
                return new ReportDTO(this.ReportID, this.CustomerID, this.ReportTitle, this.ActivityGoals, this.ReportType, this.Date, this.SchoolName, this.TotalParticipateStudents)
                {
                    Images = this.Images ?? new List<ReportImageDTO>()
                };
            }
        }

        public ReportBusiness()
        {
            this.ReportID = -1;
            this.CustomerID = -1;
            Mode = enMode.AddNew;
        }

        public ReportBusiness(ReportDTO dto, enMode cMode = enMode.Update)
        {
            this.ReportID = dto.ReportID;
            this.CustomerID = dto.CustomerID;
            this.ReportTitle = dto.ReportTitle;
            this.ActivityGoals = dto.ActivityGoals;
            this.ReportType = dto.ReportType;
            this.Date = dto.Date;
            this.SchoolName = dto.SchoolName;
            this.TotalParticipateStudents = dto.TotalParticipateStudents;
            this.Images = dto.Images ?? new List<ReportImageDTO>();
            Mode = cMode;
        }

        public static ReportBusiness Find(int reportID)
        {
            var dto = ReportData.GetReportById(reportID);
            if (dto != null)
                return new ReportBusiness(dto, enMode.Update);
            else
                return null;
        }

        public static List<ReportDTO> GetAllReports()
        {
            return ReportData.GetAllReports();
        }

        public static List<ReportDTO> GetReportsByCustomerID(int customerId)
        {
            return ReportData.GetReportsByCustomerID(customerId);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewReport())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateReport();
            }
            return false;
        }

        private bool _AddNewReport()
        {
            this.ReportID = ReportData.AddReport(this.ReportDTO);
            return (this.ReportID != -1);
        }

        private bool _UpdateReport()
        {
            return ReportData.UpdateReport(this.ReportDTO);
        }
    }
}