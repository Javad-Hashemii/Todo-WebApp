using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Core.TodoAgg.Entities;
using TodoApp.Domain.Core.TodoAgg.Enums;

namespace TodoApp.Infra.Data.Db.SqlServer.Ef.EntitiesConfigs
{
    public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
    {
        public void Configure(EntityTypeBuilder<TodoItem> builder)
        {
            builder.HasKey(t=> t.Id);

            builder.Property(t => t.Status).IsRequired().HasMaxLength(20).HasConversion<string>();
            builder.Property(t => t.Title).IsRequired().HasMaxLength(50);
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasData(
                new TodoItem { Id = 1, Status = TaskStatusEnum.InProgress, CategoryId = 1, Title = "Finish the project", UserId = 1, DueTime = new DateTime(2026, 12, 31, 23, 59, 59),},
                new TodoItem { Id = 2, Status = TaskStatusEnum.Finished, CategoryId = 2, Title = "Buy Groceries", UserId = 1, DueTime = new DateTime(2026, 12, 31, 23, 59, 59) },
                new TodoItem { Id = 3, Status = TaskStatusEnum.InProgress, CategoryId = 3, Title = "Check on mother", UserId = 1, DueTime = new DateTime(2026, 12, 31, 23, 59, 59) },
                new TodoItem { Id = 4, Status = TaskStatusEnum.InProgress, CategoryId = 1, Title = "Fix the server", UserId = 1, DueTime = new DateTime(2024, 12, 31, 23, 59, 59) }
                );
        }
    }
}
