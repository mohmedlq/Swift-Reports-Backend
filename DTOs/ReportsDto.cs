using System;
using System.Collections.Generic;

namespace DTOs
{
    public enum enReportType
    {
        Type1 = 1, Type2 = 2, Type3 = 3,
        Type4 = 4, Type5 = 5, Type6 = 6,
        Type7 = 7, Type8 = 8, Type9 = 9
    }

    public class ReportDTO
    {
        public int CustomerID { get; set; }
        public int ReportID { get; set; }
        public string ReportTitle { get; set; }
        public string ActivityGoals { get; set; }
        public enReportType ReportType { get; set; }
        public DateTime Date { get; set; }
        public string SchoolName { get; set; }
        public int TotalParticipateStudents { get; set; }
        public List<ReportImageDTO> Images { get; set; } = new List<ReportImageDTO>();

        public ReportDTO() { }

        public ReportDTO(int reportID, int customerID, string reportTitle, string activityGoals, enReportType reportType,
                          DateTime date, string schoolName, int totalParticipateStudents)
        {
            ReportID = reportID;
            CustomerID = customerID;
            ReportTitle = reportTitle;
            ActivityGoals = activityGoals;
            ReportType = reportType;
            Date = date;
            SchoolName = schoolName;
            TotalParticipateStudents = totalParticipateStudents;
        }
    }

    public class ReportImageDTO
    {
        public int ImageID { get; set; }
        public string ImagePath { get; set; }

        public ReportImageDTO() { }

        public ReportImageDTO(int imageID, string imagePath)
        {
            ImageID = imageID;
            ImagePath = imagePath;
        }
    }
}