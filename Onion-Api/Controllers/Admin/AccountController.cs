using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Account;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.Admin
{
    public class AccountController : BaseController
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [ProducesResponseType(typeof(UserDto),StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _accountService.GetUsersAsync());
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost]
        public async Task<IActionResult> DeleteAllUsers()
        {
            await _accountService.DeleteUsersAsync();
            return Ok("Successfully Deleted");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] string id)
        {
            return Ok(await _accountService.GetUserByIdAsync(id));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserById([FromRoute]string id)
        {
            await _accountService.DeleteUserByIdAsync(id);
            return Ok("Successfully Deleted");
        }
        [HttpPost]
        public async Task<IActionResult> AddRoleToUser([FromRoute]string userId, [FromRoute] string roleId)
        {
            var result = await _accountService.AddRoleAsync(userId, roleId);

            if (!result) return BadRequest("Role already added to user");
            
            return Ok("Successfully Added");
        }
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            return Ok(await _accountService.GetRolesAsync());
        }

    }
}
