using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using DTOs;

namespace DataAccess
{
    public static class ReportData
    {
        static string _connectionString = ClsConnectionstring.connectionString;

        public static ReportDTO GetReportById(int reportId)
        {
            ReportDTO report = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetReportById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReportId", SqlDbType.Int).Value = reportId;

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int customerId = reader["CustomerID"] != DBNull.Value ? Convert.ToInt32(reader["CustomerID"]) : -1;

                            report = new ReportDTO(
                                Convert.ToInt32(reader["ReportID"]),
                                customerId,
                                reader["ReportTitle"]?.ToString() ?? string.Empty,
                                reader["ActivityGoals"]?.ToString() ?? string.Empty,
                                (enReportType)Convert.ToInt32(reader["ReportTypeID"]),
                                Convert.ToDateTime(reader["Date"]),
                                reader["SchoolName"]?.ToString() ?? string.Empty,
                                Convert.ToInt32(reader["TotalParticipateStudents"])
                            );
                        }
                    }
                }

                if (report != null)
                {
                    report.Images = GetReportImages(reportId, conn);
                }
            }
            return report;
        }

        private static List<ReportImageDTO> GetReportImages(int reportId, SqlConnection conn)
        {
            var images = new List<ReportImageDTO>();
            using (SqlCommand cmd = new SqlCommand("SELECT ImageID, ImagePath FROM ReportImages WHERE ReportID = @ReportID", conn))
            {
                cmd.Parameters.Add("@ReportID", SqlDbType.Int).Value = reportId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        images.Add(new ReportImageDTO(
                            Convert.ToInt32(reader["ImageID"]),
                            reader["ImagePath"]?.ToString() ?? string.Empty
                        ));
                    }
                }
            }
            return images;
        }

        public static int AddReport(ReportDTO report)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SP_AddReport", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@CustomerID", report.CustomerID > 0 ? (object)report.CustomerID : DBNull.Value);
                            cmd.Parameters.AddWithValue("@ReportTitle", report.ReportTitle ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ActivityGoals", report.ActivityGoals ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ReportTypeID", (int)report.ReportType);
                            cmd.Parameters.AddWithValue("@Date", report.Date);
                            cmd.Parameters.AddWithValue("@SchoolName", report.SchoolName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TotalParticipateStudents", report.TotalParticipateStudents);

                            int newReportId = Convert.ToInt32(cmd.ExecuteScalar());

                            if (report.Images != null)
                            {
                                foreach (var img in report.Images)
                                {
                                    using (SqlCommand imgCmd = new SqlCommand("INSERT INTO ReportImages (ReportID, ImagePath) VALUES (@RID, @Path)", conn, transaction))
                                    {
                                        imgCmd.Parameters.AddWithValue("@RID", newReportId);
                                        imgCmd.Parameters.AddWithValue("@Path", img.ImagePath ?? string.Empty);
                                        imgCmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            transaction.Commit();
                            return newReportId;
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        return -1;
                    }
                }
            }
        }

        public static bool UpdateReport(ReportDTO report)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SP_UpdateReport", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@ReportID", report.ReportID);
                            cmd.Parameters.AddWithValue("@CustomerID", report.CustomerID > 0 ? (object)report.CustomerID : DBNull.Value);
                            cmd.Parameters.AddWithValue("@ReportTitle", report.ReportTitle ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ActivityGoals", report.ActivityGoals ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ReportTypeID", (int)report.ReportType);
                            cmd.Parameters.AddWithValue("@Date", report.Date);
                            cmd.Parameters.AddWithValue("@SchoolName", report.SchoolName ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TotalParticipateStudents", report.TotalParticipateStudents);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM ReportImages WHERE ReportID = @ReportID", conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@ReportID", report.ReportID);
                            deleteCmd.ExecuteNonQuery();
                        }

                        if (report.Images != null)
                        {
                            foreach (var img in report.Images)
                            {
                                using (SqlCommand imgCmd = new SqlCommand("INSERT INTO ReportImages (ReportID, ImagePath) VALUES (@RID, @Path)", conn, transaction))
                                {
                                    imgCmd.Parameters.AddWithValue("@RID", report.ReportID);
                                    imgCmd.Parameters.AddWithValue("@Path", img.ImagePath ?? string.Empty);
                                    imgCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public static List<ReportDTO> GetAllReports()
        {
            var reportsList = new List<ReportDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllReports", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int customerId = reader["CustomerID"] != DBNull.Value ? Convert.ToInt32(reader["CustomerID"]) : -1;

                            var report = new ReportDTO(
                                Convert.ToInt32(reader["ReportID"]),
                                customerId,
                                reader["ReportTitle"]?.ToString() ?? string.Empty,
                                reader["ActivityGoals"]?.ToString() ?? string.Empty,
                                (enReportType)Convert.ToInt32(reader["ReportTypeID"]),
                                Convert.ToDateTime(reader["Date"]),
                                reader["SchoolName"]?.ToString() ?? string.Empty,
                                Convert.ToInt32(reader["TotalParticipateStudents"])
                            );
                            reportsList.Add(report);
                        }
                    }
                }

                foreach (var report in reportsList)
                {
                    report.Images = GetReportImages(report.ReportID, conn);
                }
            }
            return reportsList;
        }

        public static List<ReportDTO> GetReportsByCustomerID(int customerId)
        {
            var reportsList = new List<ReportDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetReportsByCustomerID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int dbCustomerId = reader["CustomerID"] != DBNull.Value ? Convert.ToInt32(reader["CustomerID"]) : -1;

                            var report = new ReportDTO(
                                Convert.ToInt32(reader["ReportID"]),
                                dbCustomerId,
                                reader["ReportTitle"]?.ToString() ?? string.Empty,
                                reader["ActivityGoals"]?.ToString() ?? string.Empty,
                                (enReportType)Convert.ToInt32(reader["ReportTypeID"]),
                                Convert.ToDateTime(reader["Date"]),
                                reader["SchoolName"]?.ToString() ?? string.Empty,
                                Convert.ToInt32(reader["TotalParticipateStudents"])
                            );
                            reportsList.Add(report);
                        }
                    }
                }

                foreach (var report in reportsList)
                {
                    report.Images = GetReportImages(report.ReportID, conn);
                }
            }
            return reportsList;
        }
    }
}