using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagmentSystem.Models;

namespace TaskManagerApp.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db) => _db = db;

        public List<Category> GetAll()
            => _db.Categories.OrderBy(c => c.Name).ToList();

        public Category Add(string name)
        {
            var c = new Category { Name = name };
            _db.Categories.Add(c);
            _db.SaveChanges();
            return c;
        }

        public void Delete(int id)
        {
            var c = _db.Categories.FirstOrDefault(x => x.Id == id);
            if (c != null)
            {
                _db.Categories.Remove(c);
                _db.SaveChanges();
            }
        }
    }
}
