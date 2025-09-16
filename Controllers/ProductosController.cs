using Microsoft.AspNetCore.Mvc;
using Lab4UlisesSoto.DTOs;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductosController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductosController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene todos los productos con información de categoría
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
        {
            var productos = await _unitOfWork.Productos.GetProductosConCategoriaAsync();
            
            var productoDtos = productos.Select(p => new ProductoDto
            {
                ProductoId = p.ProductoId,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre
            });

            return Ok(productoDtos);
        }

        /// <summary>
        /// Obtiene un producto por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDto>> GetProducto(int id)
        {
            var productos = await _unitOfWork.Productos.GetProductosConCategoriaAsync();
            var producto = productos.FirstOrDefault(p => p.ProductoId == id);
            
            if (producto == null)
                return NotFound();

            var productoDto = new ProductoDto
            {
                ProductoId = producto.ProductoId,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock,
                CategoriaId = producto.CategoriaId,
                CategoriaNombre = producto.Categoria?.Nombre
            };

            return Ok(productoDto);
        }

        /// <summary>
        /// Obtiene productos por categoría
        /// </summary>
        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductosPorCategoria(int categoriaId)
        {
            var productos = await _unitOfWork.Productos.GetProductosPorCategoriaAsync(categoriaId);
            
            var productoDtos = productos.Select(p => new ProductoDto
            {
                ProductoId = p.ProductoId,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre
            });

            return Ok(productoDtos);
        }

        /// <summary>
        /// Obtiene productos con stock disponible
        /// </summary>
        [HttpGet("con-stock")]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductosConStock()
        {
            var productos = await _unitOfWork.Productos.GetProductosConStockAsync();
            
            var productoDtos = productos.Select(p => new ProductoDto
            {
                ProductoId = p.ProductoId,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre
            });

            return Ok(productoDtos);
        }

        /// <summary>
        /// Crea un nuevo producto
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProductoDto>> CreateProducto(CreateProductoDto createDto)
        {
            try
            {
                // Verificar que la categoría existe
                var categoria = await _unitOfWork.Categorias.GetByIdAsync(createDto.CategoriaId);
                if (categoria == null)
                {
                    return BadRequest("La categoría especificada no existe");
                }

                var producto = new Producto
                {
                    Nombre = createDto.Nombre,
                    Descripcion = createDto.Descripcion,
                    Precio = createDto.Precio,
                    Stock = createDto.Stock,
                    CategoriaId = createDto.CategoriaId
                };

                await _unitOfWork.Productos.AddAsync(producto);
                await _unitOfWork.SaveChangesAsync();

                var productoDto = new ProductoDto
                {
                    ProductoId = producto.ProductoId,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Stock = producto.Stock,
                    CategoriaId = producto.CategoriaId,
                    CategoriaNombre = categoria.Nombre
                };

                return CreatedAtAction(nameof(GetProducto), new { id = producto.ProductoId }, productoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza un producto existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductoDto>> UpdateProducto(int id, UpdateProductoDto updateDto)
        {
            try
            {
                var producto = await _unitOfWork.Productos.GetByIdAsync(id);
                if (producto == null)
                    return NotFound();

                // Verificar que la categoría existe
                var categoria = await _unitOfWork.Categorias.GetByIdAsync(updateDto.CategoriaId);
                if (categoria == null)
                {
                    return BadRequest("La categoría especificada no existe");
                }

                producto.Nombre = updateDto.Nombre;
                producto.Descripcion = updateDto.Descripcion;
                producto.Precio = updateDto.Precio;
                producto.Stock = updateDto.Stock;
                producto.CategoriaId = updateDto.CategoriaId;

                _unitOfWork.Productos.Update(producto);
                await _unitOfWork.SaveChangesAsync();

                var productoDto = new ProductoDto
                {
                    ProductoId = producto.ProductoId,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Stock = producto.Stock,
                    CategoriaId = producto.CategoriaId,
                    CategoriaNombre = categoria.Nombre
                };

                return Ok(productoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un producto
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                var producto = await _unitOfWork.Productos.GetByIdAsync(id);
                if (producto == null)
                    return NotFound();

                _unitOfWork.Productos.Delete(producto);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza el stock de un producto
        /// </summary>
        [HttpPatch("{id}/stock")]
        public async Task<ActionResult<ProductoDto>> UpdateStock(int id, [FromBody] int nuevoStock)
        {
            try
            {
                if (nuevoStock < 0)
                {
                    return BadRequest("El stock no puede ser negativo");
                }

                var producto = await _unitOfWork.Productos.GetByIdAsync(id);
                if (producto == null)
                    return NotFound();

                producto.Stock = nuevoStock;
                _unitOfWork.Productos.Update(producto);
                await _unitOfWork.SaveChangesAsync();

                // Recargar con categoría
                var productos = await _unitOfWork.Productos.GetProductosConCategoriaAsync();
                producto = productos.FirstOrDefault(p => p.ProductoId == id);

                var productoDto = new ProductoDto
                {
                    ProductoId = producto.ProductoId,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Stock = producto.Stock,
                    CategoriaId = producto.CategoriaId,
                    CategoriaNombre = producto.Categoria?.Nombre
                };

                return Ok(productoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}