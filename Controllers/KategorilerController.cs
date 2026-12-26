using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;
using StokSiparisYonetim.Api.Models;

namespace StokSiparisYonetim.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategorilerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KategorilerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Kategoriler
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kategori>>> GetKategoriler()
        {
            var kategoriler = await _context.Kategoriler
                .Select(k => new
                {
                    k.Id,
                    k.KategoriAdi
                })
                .ToListAsync();

            return Ok(kategoriler);
        }

        // GET: api/Kategoriler/1
        [HttpGet("{id}")]
        public async Task<ActionResult> GetKategori(int id)
        {
            var kategori = await _context.Kategoriler
                .Where(k => k.Id == id)
                .Select(k => new
                {
                    k.Id,
                    k.KategoriAdi
                })
                .FirstOrDefaultAsync();

            if (kategori == null)
            {
                return NotFound();
            }

            return Ok(kategori);
        }

        // POST: api/Kategoriler
        [HttpPost]
        public async Task<ActionResult<Kategori>> PostKategori(Kategori kategori)
        {
            _context.Kategoriler.Add(kategori);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetKategori),
                new { id = kategori.Id },
                kategori
            );
        }

        // PUT: api/Kategoriler/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKategori(int id, Kategori kategori)
        {
            if (id != kategori.Id)
            {
                return BadRequest();
            }

            _context.Entry(kategori).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KategoriExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/Kategoriler/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKategori(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori == null)
            {
                return NotFound();
            }

            _context.Kategoriler.Remove(kategori);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool KategoriExists(int id)
        {
            return _context.Kategoriler.Any(e => e.Id == id);
        }
    }
}