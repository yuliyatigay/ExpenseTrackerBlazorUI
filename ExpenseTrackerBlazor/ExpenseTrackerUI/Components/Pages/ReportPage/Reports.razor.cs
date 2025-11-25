using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ExpenseTrackerUI.Components.Pages.ReportPage;

public partial class Reports
{
    [Inject] public IReportClient _reportClient { get; set; } = default!;
    [Inject] public IJSRuntime _jsRuntime { get; set; } = default!;
    public Report Report = new();
    public DateOnly? date { get; set; } = null;
    public DateOnly? endDate { get; set; } = null;

    private async Task GetReportAsync()
    {
        try
        {
            if (endDate != null)
            {
                var start = date.Value.ToString("yyyy-MM-dd");
                var end = endDate.Value.ToString("yyyy-MM-dd");
                Report = await _reportClient.GetPeriodReport(start, end);
                StateHasChanged();
            }
            else
            {
                var dateString = date.Value.ToString("yyyy-MM-dd");
                Report = await _reportClient.GetDailyReport(dateString);
                StateHasChanged();
            }
        }
        catch (HttpRequestException e)
        {
            _jsRuntime.InvokeVoidAsync("alert", "No reports for given date");
        }
    }
}