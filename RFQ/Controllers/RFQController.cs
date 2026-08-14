using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RFQ.Entities;

namespace RFQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RFQsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RFQsController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpPost]
        public async Task<ActionResult<RFQEntity>> CreateRFQ(RFQEntity rfq)
        {
            _context.RFQs.Add(rfq); 
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRFQ), new { id = rfq.Id }, rfq);
        }

        // GET: api/RFQs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RFQEntity>>> GetRFQs()
        {
            return await _context.RFQs.ToListAsync();
        }

        // GET: api/RFQs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RFQEntity>> GetRFQ(int id)
        {
            var rfq = await _context.RFQs.FindAsync(id);

            if (rfq == null)
            {
                return NotFound();
            }

            return rfq;
        }

        // PUT: api/RFQs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRFQ(int id, RFQEntity rfq)
        {
            if (id != rfq.Id)
            {
                return BadRequest();
            }

            _context.Entry(rfq).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RFQExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/RFQs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRFQ(int id)
        {
            var rfq = await _context.RFQs.FindAsync(id);

            if (rfq == null)
            {
                return NotFound();
            }

            _context.RFQs.Remove(rfq);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RFQExists(int id)
        {
            return _context.RFQs.Any(e => e.Id == id);
        }
    }
}