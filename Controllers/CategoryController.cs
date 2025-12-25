using AccountsAPI.Database;
using AccountsAPI.Models;
using AccountsAPI.Models.DAO;
using Microsoft.AspNetCore.Mvc;

namespace AccountsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AccountsDBContext _dbContext;
        public CategoryController(AccountsDBContext dBContext)
        {
            _dbContext = dBContext;
        }
        [HttpGet]
        public ActionResult<IEnumerable<CategoryDTO>> GetAll()
        {
            var categories = _dbContext.Categories.ToList();
            var categoriesDTO = new List<CategoryDTO>();
            foreach (var category in categories)
            {
                categoriesDTO.Add(new CategoryDTO()
                {
                    Id = category.Id,
                    Name = category.Name
                });
            }
            return Ok(categoriesDTO);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Category? category = _dbContext.Categories.Where(c => c.Id == id).FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                var categoryDTO = new CategoryDTO()
                {
                    Id = category.Id,
                    Name = category.Name
                };
                return Ok(categoryDTO);
            }

        }

        [HttpPost]
        public ActionResult<CategoryDTO> Post([FromBody] CategoryRequestDTO categoryRequestDTO)
        {
            var category = new Category()
            {
                Name = categoryRequestDTO.Name
            };
            _dbContext.Categories.Add(category);
            _dbContext.SaveChanges();

            var categoryDTO = new CategoryDTO()
            {
                Id = category.Id,
                Name = category.Name
            };
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, categoryDTO);
        }

        [HttpPut("{id}")]
        public ActionResult<CategoryDTO> Update(int id, CategoryRequestDTO category)
        {
            Category? categoryToUpdate = _dbContext.Categories.Where(c => c.Id == id).FirstOrDefault();
            if (categoryToUpdate == null)
            {
                return NotFound();
            }
            categoryToUpdate.Name = category.Name;
            _dbContext.SaveChanges();
            var categoryDTO = new CategoryDTO()
            {
                Id = categoryToUpdate.Id,
                Name = categoryToUpdate.Name
            };
            return Ok(categoryDTO);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            Category? categoryToUpdate = _dbContext.Categories.Where(c => c.Id == id).FirstOrDefault();
            if (categoryToUpdate == null)
            {
                return NotFound();
            }
            _dbContext.Categories.Remove(categoryToUpdate);
            _dbContext.SaveChanges();
            return Ok();
        }
    }
}
