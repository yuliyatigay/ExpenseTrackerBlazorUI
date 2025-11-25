namespace Domain.Models;

public class Report
{
    public DateOnly Date { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal TotalIncomes { get; set; }
    public decimal TotalExpenses { get; set; }
    public List<Operation>  Operations { get; set; }
}