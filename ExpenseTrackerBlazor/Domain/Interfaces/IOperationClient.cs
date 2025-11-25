using Domain.Models;

namespace Domain.Interfaces;

public interface IOperationClient
{
    Task<List<Operation>> GetOperations();
    Task CreateOperation(Operation operation);
    Task DeleteOperation(Guid Id);
    Task UpdateOperation(Guid Id, Operation operation);
    Task<Operation> GetById(Guid id);
}