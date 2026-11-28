using Pharmacy.DAL;
using Pharmacy.Entities;

namespace Pharmacy.BL
{
    public class CategoryBl
    {
        private readonly CategoryDal dal = new CategoryDal();
        public List<Category> GetAll()
        {
            return dal.GetAll().OrderBy(c => c.CategoryName).ToList();
        }
        public Category? GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be a positive number");
            return dal.GetById(id);
        }
        public Category Add(Category category)
        {
            category.CategoryId = 0;
            Validate(category);
            return dal.Add(category);
        }
        public bool Update(int id, Category category)
        {
            if (id != category.CategoryId)
                throw new ArgumentException("The id in the address does not match the id in the body");
            Validate(category);
            return dal.Update(category);
        }
        public bool Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be a positive number");
            return dal.Delete(id);
        }
        private void Validate(Category category)
        {
            category.CategoryName = category.CategoryName.Trim();

            if (category.CategoryName == "")
                throw new ArgumentException("Category name is required");

            if (category.CategoryName.Length > 50)
                throw new ArgumentException("Category name can have at most 50 characters");

            if (dal.ExistsByName(category.CategoryName, category.CategoryId))
                throw new ArgumentException("A category with this name already exists");
        }
    }
}