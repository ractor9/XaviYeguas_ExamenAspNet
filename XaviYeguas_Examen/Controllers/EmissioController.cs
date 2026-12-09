using Microsoft.AspNetCore.Mvc;

namespace Examen;

[ApiController]
[Route("api/emissions")]
public class EmissioController: ControllerBase
{
    private readonly EmissioService _emissioService;
    
    public EmissioController(EmissioService emissioService)
    {
        _emissioService = emissioService;
    }

    [HttpGet("categoria/{categoria}/{minEspectadors}")]
    public async Task<IActionResult> GetEmissionsCategoriaMinEspectadors(string categoria, int minEspectadors)
    {
        return await _emissioService.GetEmissionsCategoriaMinEspectadors(categoria, minEspectadors);
    }
    
    [HttpPost]
    public async Task<IActionResult> CrearEmissio(EmissioDTO dto)
    {
        return await _emissioService.CrearEmissio(dto);
    } 
    
    [HttpPut("{id}/finalitza/{espectadors}")]                          // DELETE /api/animal/2
    public async Task<IActionResult> FinalitzarEspectadors(int id, int espectadors)
    {
        return await _emissioService.FinalitzarEspectadors(id, espectadors);
    }
    
    [HttpDelete("{id}")]                          // DELETE /api/animal/2
    public async Task<IActionResult> EsborrarEmissions(int id)
    {
        return await _emissioService.EsborrarEmissions(id);
    }
}