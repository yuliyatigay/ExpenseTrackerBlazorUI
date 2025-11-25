using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.CategoryPage;

public partial class CreateCategory
{
    public Category category = new();
    [Inject] private ICategoryClient _categoryClient { get; set; } = default!;
    [Inject] private NavigationManager _navigationManager { get; set; } = default!;

    private async Task CreateCategoryAsync()
    {
        await _categoryClient.CreateCategory(category);
        _navigationManager.NavigateTo("/categories");
    }
}