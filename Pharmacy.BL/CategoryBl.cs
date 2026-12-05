using AutoMapper;
using Pharmacy.DAL;
using Pharmacy.DTO;
using Pharmacy.Entities;

namespace Pharmacy.BL
{
    public class CategoryBl
    {
        private static readonly IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<PharmacyProfile>()).CreateMapper();
        private readonly CategoryDal dal = new CategoryDal();
        public List<CategoryDTO> GetAll()
        {
            List<Category> categories = dal.GetAll();
            List<CategoryDTO> dtos = mapper.Map<List<CategoryDTO>>(categories);
            return dtos.OrderBy(c => c.Name).ToList();
        }
        public CategoryDTO? GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be a positive number");

            Category? category = dal.GetById(id);
            if (category == null)
                return null;

            return mapper.Map<CategoryDTO>(category);
        }
        public CategoryDTO Add(CategoryDTO dto)
        {
            dto.Id = 0;
            Validate(dto);

            Category category = mapper.Map<Category>(dto);
            Category saved = dal.Add(category);
            return mapper.Map<CategoryDTO>(saved);
        }
        public bool Update(int id, CategoryDTO dto)
        {
            if (id != dto.Id)
                throw new ArgumentException("The id in the address does not match the id in the body");
            Validate(dto);

            Category category = mapper.Map<Category>(dto);
            return dal.Update(category);
        }
        public bool Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be a positive number");
            return dal.Delete(id);
        }
        private void Validate(CategoryDTO dto)
        {
            dto.Name = dto.Name.Trim();

            if (dto.Name == "")
                throw new ArgumentException("Category name is required");

            if (dto.Name.Length > 50)
                throw new ArgumentException("Category name can have at most 50 characters");

            if (dal.ExistsByName(dto.Name, dto.Id))
                throw new ArgumentException("A category with this name already exists");
        }
    }
}