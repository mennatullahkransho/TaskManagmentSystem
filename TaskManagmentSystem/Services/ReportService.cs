using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagmentSystem.Models;

using ModelsTaskStatus = TaskManagmentSystem.Models.TaskStatus;
namespace TaskManagerApp.Services
{
    public class ReportService
    {
        private readonly AppDbContext _db;

        public ReportService(AppDbContext db) => _db = db;

        // عدد المهام حسب الحالة
        public Dictionary<ModelsTaskStatus, int> StatusCounts()
            => _db.TaskItems
                  .GroupBy(t => t.Status)
                  .ToDictionary(g => g.Key, g => g.Count());

        // متوسط وقت إكمال المهام
        public TimeSpan? AverageCompletionTime()
        {
            var durations = _db.TaskItems
                .Where(t => t.Status == ModelsTaskStatus.Completed && t.CompletedAt != null)
                .Select(t => t.CompletedAt!.Value - t.CreatedAt)
                .ToList();

            if (durations.Count == 0) return null;

            var avgTicks = Convert.ToInt64(durations.Average(d => d.Ticks));
            return new TimeSpan(avgTicks);
        }
    }
}
