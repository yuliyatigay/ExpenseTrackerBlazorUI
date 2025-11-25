using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Components;

namespace ExpenseTrackerUI.Components.Pages.CategoryPage;

public partial class EditCategory
{
    [Parameter] public Guid Id { get; set; }
    public Category category = new();
    public CategoryTypes CategoryTypes = new();
    [Inject] private ICategoryClient _categoryClient { get; set; } = default!;
    [Inject] private NavigationManager _navigationManager { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await GetById();
    }

    private async Task GetById()
    {
        category = await _categoryClient.GetById(Id);
    }

    private async Task UpdateCategory()
    {
        await _categoryClient.UpdateCategory(Id, category);
        _navigationManager.NavigateTo("/Categories");
    }
}