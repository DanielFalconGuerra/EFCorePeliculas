using EFCorePeliculas.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EFCorePeliculas.Controllers
{
    [ApiController]
    [Route("api/generos")]
    public class GenerosController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        public GenerosController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Genero>> Get()
        {
            return await context.Generos.ToListAsync();
            //return await context.Generos.AsNoTracking().ToListAsync();
        }

        [HttpGet("primer")]
        public async Task<Genero> GetPrimerGenero()
        {
            return await context.Generos.FirstAsync();
        }

        [HttpGet("primeroConC")]
        public async Task<ActionResult<Genero>> GetPrimerGeneroC()
        {
            var genero = await context.Generos.FirstOrDefaultAsync(g => g.Nombre.StartsWith("C"));
            if (genero is null)
            {
                return NotFound();
            }
            return genero;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Genero>> GetGeneroPorId(int id)
        {
            var genero = await context.Generos.FirstOrDefaultAsync(g => g.Identificador == id);
            if (genero is null)
            {
                return NotFound();
            }
            return genero;
        }

        [HttpGet("filtrar")]
        public async Task<IEnumerable<Genero>> Filtrar(string nombre)
        {
            //return await context.Generos.Where(g => g.Nombre.StartsWith("C") || g.Nombre.StartsWith("A")).ToListAsync();
            return await context.Generos.Where(g => g.Nombre.Contains(nombre)).ToListAsync();
        }
    }
}
