using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagmentSystem.Models;

using ModelsTaskStatus = TaskManagmentSystem.Models.TaskStatus;

namespace TaskManagerApp.Services
{
    public class TaskQuery
    {
        public string? Search { get; set; }
        public ModelsTaskStatus? Status { get; set; }
        public int? CategoryId { get; set; }
        public string? Priority { get; set; }
        public bool SortDueDateAsc { get; set; } = true;
    }

    public class TaskService
    {
        private readonly AppDbContext _db;

        public TaskService(AppDbContext db) => _db = db;

        // جلب المهام مع فلترة اختيارية
        public List<TaskItem> GetTasks(TaskQuery q)
        {
            var query = _db.TaskItems
                .Include(t => t.Category)
                .Include(t => t.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var s = q.Search.ToLower();
                query = query.Where(t => t.Title.ToLower().Contains(s) || t.Description.ToLower().Contains(s));
            }

            if (q.Status.HasValue)
                query = query.Where(t => t.Status == q.Status.Value);

            if (q.CategoryId.HasValue && q.CategoryId.Value > 0)
                query = query.Where(t => t.CategoryId == q.CategoryId.Value);

            if (!string.IsNullOrWhiteSpace(q.Priority) && q.Priority != "All")
                query = query.Where(t => t.Priority == q.Priority);

            query = q.SortDueDateAsc
                ? query.OrderBy(t => t.DueDate)
                : query.OrderByDescending(t => t.DueDate);

            return query.ToList();
        }

        // إضافة مهمة
        public TaskItem Add(TaskItem item)
        {
            if (item.Status == ModelsTaskStatus.Completed && item.CompletedAt is null)
                item.CompletedAt = DateTime.Now;

            _db.TaskItems.Add(item);
            _db.SaveChanges();
            return item;
        }

        // تحديث مهمة
        public void Update(TaskItem item)
        {
            if (item.Status == ModelsTaskStatus.Completed && item.CompletedAt is null)
                item.CompletedAt = DateTime.Now;

            if (item.Status != ModelsTaskStatus.Completed)
                item.CompletedAt = null;

            _db.TaskItems.Update(item);
            _db.SaveChanges();
        }

        // حذف مهمة
        public void Delete(int taskId)
        {
            var task = _db.TaskItems.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                _db.TaskItems.Remove(task);
                _db.SaveChanges(); // هنا EF Core هيحاول يطبق القوانين على العلاقات
            }
        }


        // إرجاع الأولويات المختلفة
        public List<string> GetDistinctPriorities()
            => _db.TaskItems.Select(t => t.Priority).Distinct().OrderBy(p => p).ToList();

        // تجميع حسب الأولوية
        public Dictionary<string, int> GroupByPriority()
            => _db.TaskItems
                .GroupBy(t => t.Priority)
                .ToDictionary(g => g.Key, g => g.Count());
    }
}
