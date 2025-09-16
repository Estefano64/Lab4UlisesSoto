using Microsoft.AspNetCore.Mvc;
using Lab4UlisesSoto.DTOs;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoriasController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoriasController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene todas las categorías con la cantidad de productos
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategorias()
        {
            var categorias = await _unitOfWork.Categorias.GetCategoriasConProductosAsync();
            
            var categoriaDtos = categorias.Select(c => new CategoriaDto
            {
                CategoriaId = c.CategoriaId,
                Nombre = c.Nombre,
                CantidadProductos = c.Productos?.Count ?? 0
            });

            return Ok(categoriaDtos);
        }

        /// <summary>
        /// Obtiene una categoría por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDto>> GetCategoria(int id)
        {
            var categoria = await _unitOfWork.Categorias.GetCategoriaConProductosAsync(id);
            if (categoria == null)
                return NotFound();

            var categoriaDto = new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = categoria.Nombre,
                CantidadProductos = categoria.Productos?.Count ?? 0
            };

            return Ok(categoriaDto);
        }

        /// <summary>
        /// Crea una nueva categoría
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CategoriaDto>> CreateCategoria(CreateCategoriaDto createDto)
        {
            try
            {
                var categoria = new Categoria
                {
                    Nombre = createDto.Nombre
                };

                await _unitOfWork.Categorias.AddAsync(categoria);
                await _unitOfWork.SaveChangesAsync();

                var categoriaDto = new CategoriaDto
                {
                    CategoriaId = categoria.CategoriaId,
                    Nombre = categoria.Nombre,
                    CantidadProductos = 0
                };

                return CreatedAtAction(nameof(GetCategoria), new { id = categoria.CategoriaId }, categoriaDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza una categoría existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriaDto>> UpdateCategoria(int id, UpdateCategoriaDto updateDto)
        {
            var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();

            categoria.Nombre = updateDto.Nombre;

            _unitOfWork.Categorias.Update(categoria);
            await _unitOfWork.SaveChangesAsync();

            // Recargar con productos para obtener el conteo
            categoria = await _unitOfWork.Categorias.GetCategoriaConProductosAsync(id);

            var categoriaDto = new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = categoria.Nombre,
                CantidadProductos = categoria.Productos?.Count ?? 0
            };

            return Ok(categoriaDto);
        }

        /// <summary>
        /// Elimina una categoría
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            try
            {
                var categoria = await _unitOfWork.Categorias.GetCategoriaConProductosAsync(id);
                if (categoria == null)
                    return NotFound();

                // Verificar si tiene productos asociados
                if (categoria.Productos?.Any() == true)
                {
                    return BadRequest("No se puede eliminar la categoría porque tiene productos asociados");
                }

                _unitOfWork.Categorias.Delete(categoria);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}