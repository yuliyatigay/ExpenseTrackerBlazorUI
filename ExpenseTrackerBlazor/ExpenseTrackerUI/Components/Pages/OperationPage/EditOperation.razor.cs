using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.OperationPage;

public partial class EditOperation
{
    [Inject] private IOperationClient _operationClient { get; set; } = default!;
    [Inject] private ICategoryClient _categoryClient { get; set; } = default!;
    [Inject] private NavigationManager _navigationManager { get; set; } = default!;
    private Operation operation = new() { Date = DateOnly.FromDateTime(DateTime.Now) };
    [Parameter] public Guid Id { get; set; }
}