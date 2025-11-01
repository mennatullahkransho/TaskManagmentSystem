using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagmentSystem.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public string Priority { get; set; } = "Medium"; // Low, Medium, High

        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        
        public int UserId { get; set; }
        public User? User { get; set; }

       

        public int? CategoryId { get; set; }  // بدل int خليها int? nullable
        public Category? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }

        public bool IsOverdue =>
            Status != TaskStatus.Completed && DueDate.Date < DateTime.Today;
    }
}
