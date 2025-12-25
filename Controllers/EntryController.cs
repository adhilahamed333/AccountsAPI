using AccountsAPI.Database;
using AccountsAPI.Models;
using AccountsAPI.Models.DAO;
using Microsoft.AspNetCore.Mvc;

namespace AccountsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntryController : ControllerBase
    {
        private readonly AccountsDBContext _dbContext;
        public EntryController(AccountsDBContext dBContext)
        {
            _dbContext = dBContext;
        }
        [HttpGet]
        public ActionResult<IEnumerable<EntryDTO>> GetAll()
        {
            var entries = _dbContext.Entries.ToList();
            var entriesDTO = new List<EntryDTO>();
            foreach (var entry in entries)
            {
                entriesDTO.Add(new EntryDTO()
                {
                    Id = entry.Id,
                    Amount = entry.Amount,
                    CardId = entry.CardId,
                    CategoryId = entry.CategoryId,
                    Date = entry.Date,
                    Remarks = entry.Remarks
                });
            }
            return Ok(entriesDTO);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Entry? entry = _dbContext.Entries.Where(c => c.Id == id).FirstOrDefault();
            if (entry == null)
            {
                return NotFound();
            }
            else
            {
                var entryDTO = new EntryDTO()
                {
                    Id = entry.Id,
                    Amount = entry.Amount,
                    CardId = entry.CardId,
                    CategoryId = entry.CategoryId,
                    Date = entry.Date,
                    Remarks = entry.Remarks
                };
                return Ok(entryDTO);
            }

        }

        [HttpPost]
        public ActionResult<EntryDTO> Post([FromBody] EntryRequestDTO entryRequestDTO)
        {
            var card = _dbContext.Cards.Where(c => c.Id == entryRequestDTO.CardId).FirstOrDefault();

            if (card == null)
            {
                return BadRequest($"Card with ID {entryRequestDTO.CardId} does not exist");
            }

            var categroy = _dbContext.Categories.Where(c => c.Id == entryRequestDTO.CategoryId).FirstOrDefault();
            if (categroy == null)
            {
                return BadRequest($"Category with ID {entryRequestDTO.CategoryId} does not exist");
            }

            var entry = new Entry()
            {
                Amount = entryRequestDTO.Amount,
                CardId = entryRequestDTO.CardId,
                Card = card,
                CategoryId = entryRequestDTO.CategoryId,
                Category = categroy,
                Date = entryRequestDTO.Date,
                Remarks = entryRequestDTO.Remarks
            };
            _dbContext.Entries.Add(entry);
            _dbContext.SaveChanges();

            var entryDTO = new EntryDTO()
            {
                Id = entry.Id,
                Amount = entry.Amount,
                CardId = entry.CardId,
                CategoryId = entry.CategoryId,
                Date = entry.Date,
                Remarks = entry.Remarks
            };
            return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entryDTO);
        }

        [HttpPut("{id}")]
        public ActionResult<EntryDTO> Update(int id, EntryRequestDTO entry)
        {
            Entry? entryToUpdate = _dbContext.Entries.Where(c => c.Id == id).FirstOrDefault();
            if (entryToUpdate == null)
            {
                return NotFound();
            }

            entryToUpdate.Amount = entry.Amount;
            entryToUpdate.CardId = entry.CardId;
            entryToUpdate.CategoryId = entry.CategoryId;
            entryToUpdate.Date = entry.Date;
            entryToUpdate.Remarks = entry.Remarks;

            _dbContext.SaveChanges();
            var entryDTO = new EntryDTO()
            {
                Id = entryToUpdate.Id,
                Amount = entryToUpdate.Amount,
                CardId = entryToUpdate.CardId,
                CategoryId = entryToUpdate.CategoryId,
                Date = entryToUpdate.Date,
                Remarks = entryToUpdate.Remarks
            };
            return Ok(entryDTO);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            Entry? entryToUpdate = _dbContext.Entries.Where(c => c.Id == id).FirstOrDefault();
            if (entryToUpdate == null)
            {
                return NotFound();
            }
            _dbContext.Entries.Remove(entryToUpdate);
            _dbContext.SaveChanges();
            return Ok();
        }
    }
}
