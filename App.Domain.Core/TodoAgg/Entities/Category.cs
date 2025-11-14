using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Core.TodoAgg.Entities;

namespace TodoApp.Domain.Core.Todo.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<TodoItem> TodoItems { get; set; }
    }
}
