using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TestApp.ToDoList.Entity
{
  public class Tag
  {
    public int Id { get; set; }
    public string Name { get; set; }

    [JsonIgnore]
    public ICollection<ToDoItem> Items { get; set; } = new List<ToDoItem>();
  }
}