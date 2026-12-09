using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen;

public class EmissioService
{
    private StreamingContext _context;

    public EmissioService(StreamingContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> GetEmissionsCategoriaMinEspectadors(string categoria, int minEspectadors)
    {
        if (!Enum.TryParse(categoria, true, out Categoria c) || !Enum.IsDefined(c))
        {
            return new BadRequestObjectResult($"La categoria {categoria} no existeix");    // 400
        }
        List<Emissio> llista = await _context.Emissions
            .Where(e => e.Categoria.Equals(categoria.ToUpper()) && e.Espectadors >= minEspectadors)
            .OrderByDescending(e => e.Espectadors)
            .ToListAsync();
        return new OkObjectResult(llista);      // 200 + JSON. Una llista buida també és 200, no 404
    }
    public async Task<IActionResult> CrearEmissio(EmissioDTO dto)
    {
        // si el DTO no compleix les anotacions, el controller ja retorna 400 sol
        if (!Enum.TryParse(dto.Categoria, true, out Categoria c)|| !Enum.IsDefined(c))
        {
            return new BadRequestObjectResult($"No existeix la categoria {dto.Categoria}");  // 400
        }
        Canal? canal = await _context.Canals.FindAsync(dto.CanalID);
        if (canal == null)
        {
            return new NotFoundObjectResult($"No existeix el canal {dto.CanalID}");     // 404
        }
        if (await _context.Emissions.AnyAsync(e => e.EnDirecte == true && e.Canal.CanalID == dto.CanalID))
        {
            return new ConflictObjectResult($"Ja hi es l'emissio {dto.Titol} en directe al canal {dto.CanalID}");  // 409
        }
        Emissio nou = new Emissio
        {
            Titol = dto.Titol,
            Categoria = c,
            DuradaMinuts = dto.DuradaMinuts,
            Canal = canal,
            EnDirecte = true,
        };
        _context.Emissions.Add(nou);
        await _context.SaveChangesAsync();
        return new ObjectResult(nou) { StatusCode = 201 };                        // 201
    }
    public async Task<IActionResult> FinalitzarEspectadors(int id, int espectadors)
    {
        // FindAsync busca per la clau primària
        Emissio? emissio = await _context.Emissions.FindAsync(id);
        if (emissio == null)
        {
            return new NotFoundObjectResult($"No existeix l'emissio {id}");     // 404
        }

        if (espectadors < 0)
        {
            return new BadRequestObjectResult($"No son valids els espectadors {espectadors}");
        }
        if (!emissio.EnDirecte)
        {
            return new ConflictObjectResult($"L'emissio no es en directe");  // 409
        }

        emissio.EnDirecte = false;
        emissio.Espectadors = espectadors;
        emissio.Canal.Seguidors += espectadors/10;
        _context.Update(emissio);
        await _context.SaveChangesAsync();
        return new ObjectResult($"Seguidors: {emissio.Canal.Seguidors}.") { StatusCode = 200 };    
    }
    public async Task<IActionResult> EsborrarEmissions(int id)
    {
        Emissio? e = await _context.Emissions.FindAsync(id);
        if (e == null)
        {
            return new NotFoundObjectResult($"No existeix cap emissio amb l'id {id}");  // 404
        }
        if (e.EnDirecte)
        {
            return new ConflictObjectResult("L'emissio es en directe: no es pot esborrar");  // 409
        }
        _context.Emissions.Remove(e);
        await _context.SaveChangesAsync();             // sense això retorna 204 però no esborra
        return new NoContentResult();                  // 204, sense body
    }
}