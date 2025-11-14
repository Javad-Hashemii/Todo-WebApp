using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Core.Todo.Entities;
using TodoApp.Domain.Core.TodoAgg.Enums;
using TodoApp.Domain.Core.UserAgg.Entities;


namespace TodoApp.Domain.Core.TodoAgg.Entities
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public TaskStatusEnum Status { get; set; }
        public DateTime DueTime { get; set; }
        public DateTime CreatedAt { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

    }
}
