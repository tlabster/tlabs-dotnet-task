using Microsoft.AspNetCore.Mvc;
using TestApp.ToDoList.Entity;
using TestApp.ToDoList.Module;

namespace TestApp.Server.Controllers
{
  [ApiController]
  [Route("api/tasks")]
  public class ToDoTasksController : ControllerBase
  {
    private readonly IToDoListTracker toDoListTracker;

    public ToDoTasksController(IToDoListTracker toDoListTracker)
    {
      this.toDoListTracker = toDoListTracker;
    }
    


    
    [HttpGet()]
    public PagedResult<ToDoItem> GetTasksPaged([FromQuery] bool? isCompleted, [FromQuery] string q, [FromQuery] string tag, [FromQuery] string sortBy, [FromQuery] string sortDir, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
      var tasks = toDoListTracker.QueryItems(isCompleted, q, tag, sortBy, sortDir).ToList();
      if (page < 1) page = 1;
      if (pageSize < 1) pageSize = 10;
      var total = tasks.Count;
      var items = tasks.Skip((page - 1) * pageSize).Take(pageSize).ToList();
      return new PagedResult<ToDoItem> { Items = items, Total = total };
    }

    [HttpPost]
    public ToDoItem CreateTask([FromBody] ToDoItem newTask)
    {

      var task = toDoListTracker.AddItem(newTask.Title);
      return task;
    }

    [HttpPut("{id}")]
    public ToDoItem EditTask(int id, [FromBody] ToDoItem updatedTask)
    {
      var task = toDoListTracker.EditItem(id, updatedTask);
      return task;
    }

    [HttpDelete("{id}")]
    public ToDoItem DeleteTask(int id)
    {
      var task = toDoListTracker.RemoveItem(id);
      return task;
    }

    [HttpGet("{id}/tags")]
    public IList<Tag> GetTags(int id)
    {
      var tags = toDoListTracker.GetTags(id);
      return tags.ToList();
    }

    public class CreateTagRequest { public string Name { get; set; } }

    [HttpPost("{id}/tags")]
    public Tag AddTag(int id, [FromBody] CreateTagRequest req)
    {
      var tag = toDoListTracker.AddTagToItem(id, req?.Name);
      return tag;
    }

    [HttpDelete("{id}/tags/{tagId}")]
    public IActionResult RemoveTag(int id, int tagId)
    {
      toDoListTracker.RemoveTagFromItem(id, tagId);
      return NoContent();
    }
  }
}