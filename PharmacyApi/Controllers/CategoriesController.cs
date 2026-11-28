using Microsoft.AspNetCore.Mvc;
using Pharmacy.BL;
using Pharmacy.Entities;

namespace PharmacyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryBl bl = new CategoryBl();

        [HttpGet]
        public ActionResult<List<Category>> GetAll()
        {
            try
            {
                return Ok(bl.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Category> GetById(int id)
        {
            try
            {
                Category? category = bl.GetById(id);
                if (category == null)
                    return NotFound();
                return Ok(category);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult<Category> Post(Category category)
        {
            try
            {
                Category created = bl.Add(category);
                return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Category category)
        {
            try
            {
                if (!bl.Update(id, category))
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!bl.Delete(id))
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}