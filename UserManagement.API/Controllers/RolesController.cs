using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Business.Services;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Services;
using UserManagement.Data.Context;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {

        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET: api/Roles
        [HttpGet]

        public async Task<IActionResult> GetRoles()
        {
            var result = await _roleService.GetRoles();

            if (result.Success)
            {
                return Ok(result);
            }

            return StatusCode(result.StatusCode, result);

        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid role ID" });
            }

            var result = await _roleService.GetRoleById(id);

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

        // PUT: api/Roles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
       

        // POST: api/Roles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> InsertRole( [FromBody] RoleResponseDto dto)
        {
           
            var result = await _roleService.CreateRole( dto);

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

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRole(id);
            return StatusCode(result.StatusCode, result);

        }

    }
}
