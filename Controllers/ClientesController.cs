using Microsoft.AspNetCore.Mvc;
using Lab4UlisesSoto.DTOs;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ClientesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDto>>> GetClientes()
        {
            var clientes = await _unitOfWork.Clientes.GetAllAsync();
            
            var clienteDtos = clientes.Select(c => new ClienteDto
            {
                ClienteId = c.ClienteId,
                Nombre = c.Nombre,
                Correo = c.Correo,
                FechaCreacion = c.FechaCreacion
            });

            return Ok(clienteDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteDto>> GetCliente(int id)
        {
            var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
            if (cliente == null)
                return NotFound();

            var clienteDto = new ClienteDto
            {
                ClienteId = cliente.ClienteId,
                Nombre = cliente.Nombre,
                Correo = cliente.Correo,
                FechaCreacion = cliente.FechaCreacion
            };

            return Ok(clienteDto);
        }

        [HttpPost]
        public async Task<ActionResult<ClienteDto>> CreateCliente(CreateClienteDto createDto)
        {
            try
            {
                // Usar Unit of Work para validaciones
                if (await _unitOfWork.Clientes.EmailExistsAsync(createDto.Correo))
                {
                    return BadRequest("El email ya existe");
                }

                var cliente = new Cliente
                {
                    Nombre = createDto.Nombre,
                    Correo = createDto.Correo,
                    FechaCreacion = DateTime.Now
                };

                await _unitOfWork.Clientes.AddAsync(cliente);
                await _unitOfWork.SaveChangesAsync();

                var clienteDto = new ClienteDto
                {
                    ClienteId = cliente.ClienteId,
                    Nombre = cliente.Nombre,
                    Correo = cliente.Correo,
                    FechaCreacion = cliente.FechaCreacion
                };

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.ClienteId }, clienteDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ClienteDto>> UpdateCliente(int id, UpdateClienteDto updateDto)
        {
            var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
            if (cliente == null)
                return NotFound();

            cliente.Nombre = updateDto.Nombre;
            cliente.Correo = updateDto.Correo;

            _unitOfWork.Clientes.Update(cliente);
            await _unitOfWork.SaveChangesAsync();

            var clienteDto = new ClienteDto
            {
                ClienteId = cliente.ClienteId,
                Nombre = cliente.Nombre,
                Correo = cliente.Correo,
                FechaCreacion = cliente.FechaCreacion
            };

            return Ok(clienteDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
            if (cliente == null)
                return NotFound();

            _unitOfWork.Clientes.Delete(cliente);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}