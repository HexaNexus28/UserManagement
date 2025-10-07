using Microsoft.AspNetCore.Mvc;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.API.Controllers
{
    /// <summary> 
        /// Controller pour gérer les utilisateurs 
        /// Version simple pour comprendre les bases 
        /// </summary> 
        [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            private readonly IUserService _userService;

            public UsersController(IUserService userService)
            {
                _userService = userService;
            }

            /// <summary> 
            /// Récupère tous les utilisateurs 
            /// GET: api/users 
            /// </summary> 
            [HttpGet]
            public async Task<IActionResult> GetAllUsers()
            {
                // 1. Appeler le service 
                var result = await _userService.GetAllUsersAsync();

                // 2. Retourner la réponse appropriée 
                if (result.Success)
                {
                    return Ok(result);
                }

                return StatusCode(result.StatusCode, result);
            }

            /// <summary> 
            /// Récupère un utilisateur par son ID 
            /// GET: api/users/5 
            /// </summary> 
            [HttpGet("{id}")]
            public async Task<IActionResult> GetUserById(int id)
            {
                // Validation simple 
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        message = "Invalid user ID"
                    });
                }

                // Appeler le service 
                var result = await _userService.GetUserByIdAsync(id);

                // Retourner selon le résultat 
                if (result.Success)
                {
                    return Ok(result);
                }

                if (result.StatusCode == 404)
                {
                    return NotFound(result);
                }

                return StatusCode(result.StatusCode, result);
            }

            /// <summary> 
            /// Crée un nouvel utilisateur 
            /// POST: api/users 
            /// </summary> 
            [HttpPost]
            public async Task<IActionResult> CreateUser([FromBody]
RegisterRequestDto dto)
            {
                // 1. Vérifier que le modèle est valide (grâce aux  annotations) 
            if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // 2. Appeler le service pour créer l'utilisateur 
                var result = await _userService.CreateUserAsync(dto);

                // 3. Retourner la réponse appropriée 
                if (result.Success)
                {
                    // 201 Created avec l'URL de la nouvelle ressource 
                    return CreatedAtAction(
                        nameof(GetUserById),
                        new { id = result.Data?.Id },
                        result);
                }

                return StatusCode(result.StatusCode, result);
            }

            /// <summary> 
            /// Met à jour un utilisateur existant 
            /// PUT: api/users/5 
            /// </summary> 
            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateUser(int id,
    [FromBody] UpdateUserDto dto)
            {
                // Validation 
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        message = "Invalid user ID"
                    });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Appeler le service 
                var result = await _userService.UpdateUserAsync(id, dto);

                // Retourner la réponse 
                if (result.Success)
                {
                    return Ok(result);
                }

                if (result.StatusCode == 404)
                {
                    return NotFound(result);
                }

                return StatusCode(result.StatusCode, result);
            }

            /// <summary> 
            /// Supprime un utilisateur 
            /// DELETE: api/users/5 
            /// </summary> 
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteUser(int id)
            {
                // Validation 
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        message = "Invalid user ID"
                    });
                }

                // Appeler le service 
                var result = await _userService.DeleteUserAsync(id);

                // Retourner la réponse 
                if (result.Success)
                {
                    return Ok(result);
                }

                if (result.StatusCode == 404)
                {
                    return NotFound(result);
                }

                return StatusCode(result.StatusCode, result);
            }

            /// <summary> 
            /// Recherche des utilisateurs 
            /// GET: api/users/search?term=john 
            /// </summary> 
            [HttpGet("search")]
            public async Task<IActionResult> SearchUsers([FromQuery]
string term)
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest(new
                    {
                        message = "Search term is    required" }); 
                    }
    

                var result = await _userService.SearchUsersAsync(term);

                    if (result.Success)
                    {
                        return Ok(result);
                    }

                    return StatusCode(result.StatusCode, result);
                }
            }
        
}
