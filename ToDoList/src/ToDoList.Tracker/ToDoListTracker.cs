using System;
using System.Collections.Generic;
using System.Linq;
using TestApp.ToDoList.Entity;
using TestApp.ToDoList.Module;
using TestApp.ToDoList.Repository;

namespace TestApp.ToDoList.Tracker
{
    /// <summary>
    /// Implementation of the to-do list tracking.
    /// </summary>
    public class ToDoListTracker : IToDoListTracker
    {
        private readonly IToDoItemsRepository repository;

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="repository"></param>
        public ToDoListTracker(IToDoItemsRepository repository)
        {
            this.repository = repository;
        }

        /// <inheritdoc/>
        public ToDoItem AddItem(string title)
        {
            // Implementation for adding a to-do item
            var newItem = new ToDoItem { Title = title, IsCompleted = false, CreatedAt = DateTime.UtcNow };
            newItem = repository.Create(newItem);
            return newItem;
        }

        /// <inheritdoc/>
        public ToDoItem RemoveItem(int id)
        {
            var item = repository.GetItemById(id);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {id} not found");

            repository.Delete(id);
            return item;
        }

        /// <inheritdoc/>
        public ToDoItem GetItem(int id)
        {
            // Implementation for getting a specific to-do item
            var item = repository.GetItemById(id);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {id} not found");

            return item;
        }
        
        /// <inheritdoc/>
        public ToDoItem EditItem(int id, ToDoItem updatedTask)
        {
            var item = repository.GetItemById(id);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {id} not found");

            item.Title = updatedTask.Title;
            item.IsCompleted = updatedTask.IsCompleted;
            item.CompletedAt = updatedTask.IsCompleted ? DateTime.UtcNow : null;
            repository.Update(item);
            return item;
        }

        public IEnumerable<Tag> GetTags(int itemId)
        {
            var item = repository.GetItemById(itemId);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {itemId} not found");
            return repository.GetTags(itemId);
        }

        public Tag AddTagToItem(int itemId, string tagName)
        {
            var item = repository.GetItemById(itemId);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {itemId} not found");
            if (string.IsNullOrWhiteSpace(tagName))
                throw new ArgumentException("Tag name must be provided");
            return repository.AddTagToItem(itemId, tagName.Trim());
        }

        public void RemoveTagFromItem(int itemId, int tagId)
        {
            var item = repository.GetItemById(itemId);
            if (null == item)
                throw new KeyNotFoundException($"Item with id {itemId} not found");
            repository.RemoveTagFromItem(itemId, tagId);
        }

        public IEnumerable<ToDoItem> QueryItems(bool? isCompleted, string q, string tag, string sortBy, string sortDir)
        {
            var items = repository.GetAllItems();
            IEnumerable<ToDoItem> query = items;

            if (isCompleted.HasValue)
                query = query.Where(i => i.IsCompleted == isCompleted.Value);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(i => (i.Title ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(tag))
                query = query.Where(i =>
                    (i.Tags ?? new List<Tag>()).Any(t =>
                        string.Equals(t.Name, tag, StringComparison.OrdinalIgnoreCase)));

            var dir = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";
            switch ((sortBy ?? "title").ToLowerInvariant())
            {
                case "createdat":
                    query = dir == "asc" ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt);
                    break;
                case "completedat":
                    query = dir == "asc" ? query.OrderBy(i => i.CompletedAt) : query.OrderByDescending(i => i.CompletedAt);
                    break;
                case "iscompleted":
                    query = dir == "asc" ? query.OrderBy(i => i.IsCompleted) : query.OrderByDescending(i => i.IsCompleted);
                    break;
                case "title":
                default:
                    query = dir == "asc" ? query.OrderBy(i => i.Title) : query.OrderByDescending(i => i.Title);
                    break;
            }

            return query.ToList();
        }
    }
}