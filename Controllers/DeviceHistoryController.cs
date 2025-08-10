using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeviceManagerAPI.Data;
using DeviceManagerAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DeviceManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceHistoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeviceHistoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeviceHistoryRecord>>> GetHistory()
        {
            return await _context.DeviceHistory
                .OrderByDescending(h => h.Time)
                .ToListAsync();
        }
    }
}
