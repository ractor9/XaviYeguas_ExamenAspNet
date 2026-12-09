using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen;

public class CanalService
{
    private StreamingContext _context;

    public CanalService(StreamingContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> GetTots()
    {
        List<Canal> llista = await _context.Canals
            .ToListAsync();
        return new OkObjectResult(llista);      // 200 + JSON. Una llista buida també és 200, no 404
    }
    
    public async Task<IActionResult> GetEmissions(int id)
    {
        // FindAsync busca per la clau primària
        Canal? canal = await _context.Canals.FindAsync(id);
        if (canal == null)
        {
            return new NotFoundObjectResult($"No existeix el canal {id}");     // 404
        }
        return new OkObjectResult(canal.Emissions.OrderByDescending(e => e.DataInici));      // 200
    }
}