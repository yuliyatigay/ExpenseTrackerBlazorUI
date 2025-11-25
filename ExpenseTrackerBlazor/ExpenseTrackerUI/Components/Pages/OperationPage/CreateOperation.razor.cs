using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.OperationPage;

public partial class CreateOperation
{
    public Operation operation = new() { Date = DateOnly.FromDateTime(DateTime.Now) };
    public List<Category> categories = new();
    public Category category = new();
    [Inject] private IOperationClient _operationClient { get; set; } = default!;
    [Inject] private ICategoryClient _categoryClient { get; set; } = default!;
    [Inject] private NavigationManager _navigationManager { get; set; } = default!;
    protected override async Task OnInitializedAsync()
    {
        categories = await _categoryClient.GetCategories();
    }

    private async Task CreateAsync()
    {
        if (operation.CategoryId == null)
        {
            category = await _categoryClient.CreateCategory(category);
            operation.CategoryId = category.Id; 
            await _operationClient.CreateOperation(operation);
        }
        else
        {
            await _operationClient.CreateOperation(operation);
        }
        _navigationManager.NavigateTo("/Operations");
    }
}