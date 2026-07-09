using System.Collections.Generic;
using Business;
using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Swift_Reports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllReports")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ReportDTO>> GetAllReports()
        {
            var reports = ReportBusiness.GetAllReports();

            if (reports == null || reports.Count == 0)
            {
                return NotFound("لا توجد تقارير في النظام.");
            }

            return Ok(reports);
        }

        [HttpGet("{reportId}", Name = "GetReportById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ReportDTO> GetReportById(int reportId)
        {
            var report = ReportBusiness.Find(reportId);

            if (report == null)
            {
                return NotFound($"التقرير رقم {reportId} غير موجود.");
            }

            return Ok(report.ReportDTO);
        }

        [HttpGet("Customer/{customerId}", Name = "GetReportsByCustomerId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ReportDTO>> GetReportsByCustomerId(int customerId)
        {
            var reports = ReportBusiness.GetReportsByCustomerID(customerId);

            if (reports == null || reports.Count == 0)
            {
                return NotFound($"لا توجد تقارير للعميل رقم {customerId}.");
            }

            return Ok(reports);
        }

        [HttpPost("Add", Name = "AddReport")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ReportDTO> AddReport([FromBody] ReportDTO newReportDto)
        {
            if (newReportDto == null)
            {
                return BadRequest("بيانات التقرير غير صالحة.");
            }

            ReportBusiness report = new ReportBusiness();
            report.CustomerID = newReportDto.CustomerID;
            report.ReportTitle = newReportDto.ReportTitle;
            report.ActivityGoals = newReportDto.ActivityGoals;
            report.ReportType = newReportDto.ReportType;
            report.Date = newReportDto.Date;
            report.SchoolName = newReportDto.SchoolName;
            report.TotalParticipateStudents = newReportDto.TotalParticipateStudents;
            report.Images = newReportDto.Images ?? new List<ReportImageDTO>();

            if (report.Save())
            {
                return CreatedAtRoute("GetReportById", new { reportId = report.ReportID }, report.ReportDTO);
            }

            return BadRequest("حدث خطأ أثناء حفظ التقرير.");
        }

        [HttpPut("Update/{reportId}", Name = "UpdateReport")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ReportDTO> UpdateReport(int reportId, [FromBody] ReportDTO updatedReportDto)
        {
            if (updatedReportDto == null || reportId != updatedReportDto.ReportID)
            {
                return BadRequest("بيانات التقرير غير متطابقة أو غير صالحة.");
            }

            var report = ReportBusiness.Find(reportId);

            if (report == null)
            {
                return NotFound($"التقرير رقم {reportId} غير موجود.");
            }

            report.CustomerID = updatedReportDto.CustomerID;
            report.ReportTitle = updatedReportDto.ReportTitle;
            report.ActivityGoals = updatedReportDto.ActivityGoals;
            report.ReportType = updatedReportDto.ReportType;
            report.Date = updatedReportDto.Date;
            report.SchoolName = updatedReportDto.SchoolName;
            report.TotalParticipateStudents = updatedReportDto.TotalParticipateStudents;
            report.Images = updatedReportDto.Images ?? new List<ReportImageDTO>();

            if (report.Save())
            {
                return Ok(report.ReportDTO);
            }

            return BadRequest("حدث خطأ أثناء تحديث التقرير.");
        }
    }
}