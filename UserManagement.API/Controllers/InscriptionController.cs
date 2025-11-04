using Microsoft.AspNetCore.Mvc;
using UserManagement.Business.Services;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.Interfaces.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscriptionController : ControllerBase
    {
        private readonly IInscriptionService _inscriptionService;

        public InscriptionController(IInscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }
        // GET: api/<InscriptionController>
        [HttpGet]
        public async Task<IActionResult> GetAllInscriptions()
        {
            var result = await _inscriptionService.GetAllAsync();

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);
        }

        // GET api/<InscriptionController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInscriptionById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inscription ID" });
            }

            var result = await _inscriptionService.GetByIdAsync(id);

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


        // POST api/<InscriptionController>
        [HttpPost]
        public async Task<IActionResult> CreateInscription([FromBody] CreateInscriptionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _inscriptionService.CreateAsync(dto);

            if (result.Success)
            {
                return CreatedAtAction(
                    nameof(GetInscriptionById),
                    new { date = result.Data?.DateInscription },
                    result);
            }

            return StatusCode(result.StatusCode, result);

        }


        // PUT api/<InscriptionController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInscription(int id, [FromBody] UpdateInscriptionDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inscription ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _inscriptionService.UpdateAsync(id, dto);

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
        /// DELETE: api/inscriptions/5
        /// </summary>


        // DELETE api/<InscriptionController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteinscription(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid inscription ID" });
            }

            var result = await _inscriptionService.DeleteAsync(id);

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

    }
}
