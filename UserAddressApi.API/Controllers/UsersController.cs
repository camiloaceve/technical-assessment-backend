using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserAddressApi.Application.Features.Users.Commands;
using UserAddressApi.Application.Features.Users.Dtos;
using UserAddressApi.Application.Features.Users.Queries;

namespace UserAddressApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Obtener todos los usuarios
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            _logger.LogInformation("Obteniendo todos los usuarios");
            var users = await _mediator.Send(new GetAllUsersQuery());
            return Ok(users);
        }

        /// <summary>
        /// Obtener usuario por ID
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <returns>Detalles del usuario</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> GetById(Guid id)
        {
            _logger.LogInformation("Obteniendo usuario con ID: {UserId}", id);
            var user = await _mediator.Send(new GetUserByIdQuery(id));

            if (user == null)
            {
                _logger.LogWarning("Usuario con ID {UserId} no encontrado", id);
                return NotFound();
            }

            return Ok(user);
        }

        /// <summary>
        /// Crear un nuevo usuario
        /// </summary>
        /// <param name="createUserDto">Datos del usuario</param>
        /// <returns>Usuario creado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto createUserDto)
        {
            _logger.LogInformation("Creando nuevo usuario");

            try
            {
                var command = new CreateUserCommand(createUserDto);
                var user = await _mediator.Send(command);

                _logger.LogInformation("Usuario creado con ID: {UserId}", user.Id);

                return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Actualizar un usuario existente
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="updateUserDto">Datos actualizados del usuario</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto updateUserDto)
        {
            _logger.LogInformation("Actualizando usuario con ID: {UserId}", id);

            try
            {
                var command = new UpdateUserCommand(id, updateUserDto);
                await _mediator.Send(command);

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Usuario no encontrado");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar usuario");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Eliminar un usuario
        /// </summary>
        /// <param name="id">ID del usuario</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Eliminando usuario con ID: {UserId}", id);

            try
            {
                await _mediator.Send(new DeleteUserCommand(id));

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Usuario no encontrado");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario");
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}