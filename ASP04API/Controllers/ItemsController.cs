using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP04API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly ILogger<ItemsController> _logger;
        private readonly ItemsDbContext _db;

        public ItemsController(ILogger<ItemsController> logger, ItemsDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        [HttpGet]
        public IActionResult GetItems()
        {
            _logger.LogInformation("Fetching all items from the database.");
            var items = _db.Items.ToList();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public IActionResult GetItem(int id)
        {
            var item = _db.Items.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public IActionResult CreateItem(Item item)
        {
            _db.Items.Add(item);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
        }
    }
}
