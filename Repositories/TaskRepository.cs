using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _ctx;
        public TaskRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<TaskItem>> GetAll() => await _ctx.Tasks.ToListAsync();
        public async Task<TaskItem?> Get(int id) => await _ctx.Tasks.FindAsync(id);

        public async Task<TaskItem> Create(TaskItem task)
        {
            _ctx.Tasks.Add(task);
            await _ctx.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> Update(int id, TaskItem task)
        {
            var existing = await _ctx.Tasks.FindAsync(id);
            if(existing==null) return null;
            existing.Title = task.Title;
            existing.Description=task.Description;
            existing.DueDate=task.DueDate;
            existing.Status=task.Status;
            existing.Remarks=task.Remarks;
            existing.UpdatedOn=DateTime.UtcNow;
            existing.UpdatedBy=task.UpdatedBy;
            await _ctx.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> Delete(int id)
        {
            var task = await _ctx.Tasks.FindAsync(id);
            if(task==null) return false;
            _ctx.Tasks.Remove(task);
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskItem>> Search(string keyword)
        {
            return await _ctx.Tasks.Where(t=>t.Title.Contains(keyword) || (t.Description ?? "").Contains(keyword)).ToListAsync();
        }
    }
}
