using Microsoft.AspNetCore.Mvc;

namespace Examen;

[ApiController]
[Route("api/canals")]
public class CanalController : ControllerBase
{
    private readonly CanalService _canalService;

    // El servei arriba pel constructor perquè està registrat al Program amb AddScoped.
    // Si no està registrat: "Unable to resolve service for type 'AnimalService'"
    public CanalController(CanalService canalService)
    {
        _canalService = canalService;
    }

    // a · GET /api/animals
    [HttpGet]
    public async Task<IActionResult> GetTots()
    {
        return await _canalService.GetTots();
    }
    
    [HttpGet("{id:int}/emissions")]
    public async Task<IActionResult> GetEmissions(int id)
    {
        return await _canalService.GetEmissions(id);
    }
}