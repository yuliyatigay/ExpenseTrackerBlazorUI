using Domain.Models;

namespace Domain.Interfaces;

public interface ICategoryClient
{
    Task<List<Category>> GetCategories();
    Task<Category> CreateCategory(Category category);
    Task DeleteCategory(Guid Id);
    Task UpdateCategory(Guid Id, Category category);
    Task<Category> GetById(Guid id);
}