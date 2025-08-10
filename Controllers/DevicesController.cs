using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeviceManagerAPI.Data;
using DeviceManagerAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace DeviceManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DevicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/devices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
        {
            return await _context.Devices.ToListAsync();
        }

        // GET: api/devices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Device>> GetDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound();

            return device;
        }

        // POST: api/devices
        [HttpPost]
        public async Task<ActionResult<Device>> CreateDevice(Device device)
        {
            device.LastUpdated = DateTime.UtcNow;
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            // Add history record
            _context.DeviceHistory.Add(new DeviceHistoryRecord
            {
                Name = device.Name,
                Type = device.Type,
                EventType = "Created",
                StatusChange = $"N/A → {device.Status}",
                Time = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDevice), new { id = device.Id }, device);
        }

        // PUT: api/devices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDevice(int id, Device device)
        {
            if (id != device.Id)
                return BadRequest();

            var existingDevice = await _context.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
            if (existingDevice == null)
                return NotFound();

            device.LastUpdated = DateTime.UtcNow;
            _context.Entry(device).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                // Add history record
                _context.DeviceHistory.Add(new DeviceHistoryRecord
                {
                    Name = device.Name,
                    Type = device.Type,
                    EventType = "Updated",
                    StatusChange = $"{existingDevice.Status} → {device.Status}",
                    Time = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Devices.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/devices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null)
                return NotFound();

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            // Add history record
            _context.DeviceHistory.Add(new DeviceHistoryRecord
            {
                Name = device.Name,
                Type = device.Type,
                EventType = "Deleted",
                StatusChange = $"{device.Status} → Deleted",
                Time = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
