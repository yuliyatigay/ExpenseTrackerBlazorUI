using Domain.Models;

namespace Domain.Interfaces;

public interface IReportClient
{
    Task<Report> GetDailyReport(string date);
    Task<Report> GetPeriodReport(string startDate, string endDate);
}