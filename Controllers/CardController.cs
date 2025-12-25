using AccountsAPI.Database;
using AccountsAPI.Models;
using AccountsAPI.Models.DAO;
using Microsoft.AspNetCore.Mvc;

namespace AccountsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private readonly AccountsDBContext _dbContext;
        public CardController(AccountsDBContext dBContext)
        {
            _dbContext = dBContext;
        }
        [HttpGet]
        public ActionResult<IEnumerable<CardDTO>> GetAll()
        {
            var cards = _dbContext.Cards.ToList();
            var cardsDTO = new List<CardDTO>();
            foreach (var card in cards)
            {
                cardsDTO.Add(new CardDTO()
                {
                    Id = card.Id,
                    Name = card.Name,
                    Bank = card.Bank
                });
            }
            return Ok(cardsDTO);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Card? card = _dbContext.Cards.Where(c => c.Id == id).FirstOrDefault();
            if (card == null)
            {
                return NotFound();
            }
            else
            {
                var cardDTO = new CardDTO()
                {
                    Id = card.Id,
                    Name = card.Name,
                    Bank = card.Bank
                };
                return Ok(cardDTO);
            }

        }

        [HttpPost]
        public ActionResult<CardDTO> Post([FromBody] CardRequestDTO cardRequestDTO)
        {
            var card = new Card()
            {
                Name = cardRequestDTO.Name,
                Bank = cardRequestDTO.Bank
            };
            _dbContext.Cards.Add(card);
            _dbContext.SaveChanges();

            var cardDTO = new CardDTO()
            {
                Id = card.Id,
                Name = card.Name,
                Bank = card.Bank
            };
            return CreatedAtAction(nameof(GetById), new { id = card.Id }, cardDTO);
        }

        [HttpPut("{id}")]
        public ActionResult<CardDTO> Update(int id, CardRequestDTO card)
        {
            Card? cardToUpdate = _dbContext.Cards.Where(c => c.Id == id).FirstOrDefault();
            if (cardToUpdate == null)
            {
                return NotFound();
            }
            cardToUpdate.Name = card.Name;
            _dbContext.SaveChanges();
            var cardDTO = new CardDTO()
            {
                Id = cardToUpdate.Id,
                Name = cardToUpdate.Name,
                Bank = cardToUpdate.Bank
            };
            return Ok(cardDTO);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            Card? cardToUpdate = _dbContext.Cards.Where(c => c.Id == id).FirstOrDefault();
            if (cardToUpdate == null)
            {
                return NotFound();
            }
            _dbContext.Cards.Remove(cardToUpdate);
            _dbContext.SaveChanges();
            return Ok();
        }
    }
}
