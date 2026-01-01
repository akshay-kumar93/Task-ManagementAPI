using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagement.Api.Models;
using TaskManagement.Api.Repositories;

namespace TaskManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;
        public TasksController(ITaskRepository repo)=>_repo=repo;

        [HttpGet]
        public async Task<IActionResult> GetAll()=>Ok(await _repo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _repo.Get(id);
            return data==null?NotFound():Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)=>Ok(await _repo.Create(task));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskItem task)
        {
            var data = await _repo.Update(id, task);
            return data==null?NotFound():Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var done = await _repo.Delete(id);
            return done?Ok():NotFound();
        }

        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> Search(string keyword)=>Ok(await _repo.Search(keyword));
    }
}
