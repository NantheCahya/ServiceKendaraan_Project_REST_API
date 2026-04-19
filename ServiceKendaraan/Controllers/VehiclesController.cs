using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceKendaraan.Data;
using ServiceKendaraan.Models;

namespace ServiceKendaraan.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Vehicles
                .Include(v => v.Customer)
                .ToListAsync();

            return Ok(new { status = "success", data });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Vehicles
                .Include(v => v.Customer)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            return Ok(new { status = "success", data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Vehicle vehicle)
        {
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == vehicle.CustomerId);

            if (!customerExists)
                return BadRequest(new { status = "error", message = "Customer tidak ditemukan" });

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = vehicle });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Vehicle vehicle)
        {
            var existing = await _context.Vehicles.FindAsync(id);

            if (existing == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            existing.Brand = vehicle.Brand;
            existing.Type = vehicle.Type;
            existing.PlateNumber = vehicle.PlateNumber;
            existing.CustomerId = vehicle.CustomerId;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { status = "success", data = existing });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Vehicles.FindAsync(id);

            if (data == null)
                return NotFound(new { status = "error", message = "Data tidak ditemukan" });

            _context.Vehicles.Remove(data);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", message = "Data berhasil dihapus" });
        }
    }
}