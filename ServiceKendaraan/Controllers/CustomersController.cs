using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceKendaraan.Data;
using ServiceKendaraan.Models;

namespace ServiceKendaraan.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Customers.ToListAsync();
            return Ok(new { status = "success", data });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Customers.FindAsync(id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            return Ok(new { status = "success", data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = customer });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer customer)
        {
            var existing = await _context.Customers.FindAsync(id);

            if (existing == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            existing.Name = customer.Name;
            existing.Phone = customer.Phone;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = existing });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Customers.FindAsync(id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            _context.Customers.Remove(data);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", message = "Data berhasil dihapus" });
        }
    }
}