using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAll();
        Task<TaskItem?> Get(int id);
        Task<TaskItem> Create(TaskItem task);
        Task<TaskItem?> Update(int id, TaskItem task);
        Task<bool> Delete(int id);
        Task<IEnumerable<TaskItem>> Search(string keyword);
    }
}
