using Microsoft.EntityFrameworkCore;
using Pharmacy.Entities;

namespace Pharmacy.DAL
{
    public class CategoryDal
    {
        public List<Category> GetAll()
        {
            using PharmacyContext db = new PharmacyContext();
            return db.Categories
                     .Include(c => c.Medicines)
                     .ToList();
        }
        public Category? GetById(int id)
        {
            using PharmacyContext db = new PharmacyContext();
            return db.Categories
                     .Include(c => c.Medicines)
                     .FirstOrDefault(c => c.CategoryId == id);
        }
        public bool ExistsByName(string name, int excludeId)
        {
            using PharmacyContext db = new PharmacyContext();
            return db.Categories.Any(c => c.CategoryName == name && c.CategoryId != excludeId);
        }
        public Category Add(Category category)
        {
            using PharmacyContext db = new PharmacyContext();
            db.Categories.Add(category);
            db.SaveChanges();
            return category;
        }
        public bool Update(Category category)
        {
            using PharmacyContext db = new PharmacyContext();
            if (!db.Categories.Any(c => c.CategoryId == category.CategoryId))
                return false;

            db.Categories.Attach(category);
            db.Entry(category).State = EntityState.Modified;
            db.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            using PharmacyContext db = new PharmacyContext();
            Category? category = db.Categories.Find(id);
            if (category == null)
                return false;

            db.Categories.Remove(category);
            db.SaveChanges();
            return true;
        }
    }
}