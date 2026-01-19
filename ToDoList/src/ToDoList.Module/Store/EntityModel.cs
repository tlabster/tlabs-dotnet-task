using Microsoft.EntityFrameworkCore;
using TestApp.ToDoList.Entity;

namespace TestApp.ToDoList.Store
{
    /// <summary>ToDoList's EF model.</summary>
    public class ToDoListEntityModel
    {
        /// <inheritdoc/>
        public void ConfigureModel(ModelBuilder modBuilder)
        {
            modBuilder.Entity<ToDoItem>(s =>
            {
                s.HasKey(d => d.Id);
                s.HasIndex(d => d.Title)
                    .IsUnique();
                s.HasMany(d => d.Tags)
                    .WithMany(t => t.Items)
                    .UsingEntity(j => j.ToTable("ToDoItemTags"));
            });

            modBuilder.Entity<Tag>(s =>
            {
                s.HasKey(t => t.Id);
                s.HasIndex(t => t.Name)
                    .IsUnique();
            });
        }
    }
}