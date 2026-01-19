using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using TestApp.ToDoList.Entity;
using TestApp.ToDoList.Store;

namespace TestApp.ToDoList.Repository
{
  /// <summary>
  /// Repository for managing to-do items.
  /// </summary>
  public class ToDoItemsRepository : IToDoItemsRepository
  {
    private readonly ToDoListDbContext context;
    private readonly IMemoryCache cache;
    /// <summary>
    /// Ctor. Seeds initial data.
    /// </summary>
    /// <param name="context"></param>
    public ToDoItemsRepository(ToDoListDbContext context, IMemoryCache cache)
    {
      this.context = context;
      this.cache = cache;

      if (!context.ToDoItems.Any())
      {
        context.ToDoItems.AddRange(
        new[] {
          new ToDoItem { Title = "Laundry"},
          new ToDoItem { Title = "Grocery Shopping", IsCompleted = true},
          new ToDoItem { Title = "Pay Bills"},
          new ToDoItem { Title = "Clean the House", IsCompleted = true},
        }
      );
        context.SaveChanges();
      }
    }
    /// <inheritdoc/>
    public ICollection<ToDoItem> GetAllItems()
    {
      var key = "tasks_all";
      if (!cache.TryGetValue(key, out ICollection<ToDoItem> items))
      {
         items = context.ToDoItems
          .AsNoTracking()
          .Include(i => i.Tags)
          .ToList();
        
        cache.Set(key, items, TimeSpan.FromSeconds(30));
      }
      return items;
    }

    

    /// <inheritdoc/>
    public ToDoItem GetItemById(int id)
    {
      var key = $"task_{id}";
      if (!cache.TryGetValue(key, out ToDoItem item))
      {
        item = context.ToDoItems
          .Include(i => i.Tags)
          .FirstOrDefault(i => i.Id == id);
        if (item != null)
          cache.Set(key, item, TimeSpan.FromSeconds(30));
      }
      return item;
    }
    /// <inheritdoc/>
    public ToDoItem Create(ToDoItem item)
    {
      context.ToDoItems.Add(item);
      context.SaveChanges();
      cache.Remove("tasks_all");
      cache.Remove($"task_{item.Id}");
      return item;
    }
    /// <inheritdoc/>
    public ToDoItem Update(ToDoItem item)
    {
      context.ToDoItems.Update(item);
      context.SaveChanges();
      cache.Remove("tasks_all");
      cache.Remove($"task_{item.Id}");
      return item;
    }
    /// <inheritdoc/>
    public void Delete(int id)
    {
      var item = context.ToDoItems.Find(id);
      if (item != null)
      {
        context.ToDoItems.Remove(item);
        context.SaveChanges();
        cache.Remove("tasks_all");
        cache.Remove($"task_{id}");
      }
    }

    public ICollection<Tag> GetTags(int itemId)
    {
      var key = $"tags_{itemId}";
      if (!cache.TryGetValue(key, out ICollection<Tag> tags))
      {
        var item = GetItemById(itemId);
        tags = item?.Tags?.ToList() ?? new List<Tag>();
        cache.Set(key, tags, TimeSpan.FromSeconds(30));
      }
      return tags;
    }

    public Tag AddTagToItem(int itemId, string tagName)
    {
      var item = GetItemById(itemId);
      if (item == null) return null;

      var tag = context.Tags.FirstOrDefault(t => t.Name == tagName);
      if (tag == null)
      {
        tag = new Tag { Name = tagName };
        context.Tags.Add(tag);
      }

      if (!item.Tags.Any(t => t.Id == tag.Id))
      {
        item.Tags.Add(tag);
      }
      context.SaveChanges();
      cache.Remove("tasks_all");
      cache.Remove($"task_{itemId}");
      cache.Remove($"tags_{itemId}");
      return tag;
    }

    public void RemoveTagFromItem(int itemId, int tagId)
    {
      var item = GetItemById(itemId);
      if (item == null) return;
      var tag = item.Tags.FirstOrDefault(t => t.Id == tagId);
      if (tag != null)
      {
        item.Tags.Remove(tag);
        context.SaveChanges();
        cache.Remove("tasks_all");
        cache.Remove($"task_{itemId}");
        cache.Remove($"tags_{itemId}");
      }
    }

  }
}