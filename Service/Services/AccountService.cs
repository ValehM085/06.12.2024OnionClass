using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repository.Exceptions;
using Service.Helpers.DTOs.Account;
using Service.Helpers.Enums;
using Service.Helpers.Responses;
using Service.Services.Interfaces;
using System.Drawing.Printing;

namespace Service.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public AccountService(UserManager<AppUser> userManager,
                              RoleManager<IdentityRole> roleManager,
                              IMapper mapper)
        {
            _mapper = mapper;
            _userManager = userManager; 
            _roleManager = roleManager;
        }

        public async Task<bool> AddRoleAsync(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) throw new NotFoundException("User Not found");

            var role = await _roleManager.FindByIdAsync(roleId);
            if (user is null) throw new NotFoundException("Role Not Found");

            var hasRole = await _userManager.IsInRoleAsync(user,role.Name);

            if (hasRole)
            {
                return false;
            }
            await _userManager.AddToRoleAsync(user, role.Name);

            return true;
        }

        public async Task DeleteUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _userManager.DeleteAsync(user);
        }

        public async Task DeleteUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                await _userManager.DeleteAsync(user);
            }
        }

        public async Task<ICollection<RoleDto>> GetRolesAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();

            return _mapper.Map<ICollection<RoleDto>>(roles);
        }

        public async Task<UserDto> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            return _mapper.Map<UserDto>(user) ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public Task<SignInResponse> SignInAsync(SignInDto user)
        {
            throw new NotImplementedException();
        }

        public async Task<SignUpResponse> SignUpAsync(SignUpDto user)
        {
            var newUser = new AppUser
            {
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName
            };
            var result = await _userManager.CreateAsync(newUser, user.Password);
            if (!result.Succeeded)
            {
                return new SignUpResponse { HasError = true, ErrorMessages = result.Errors.Select(x => x.Description) };
            }
            return new SignUpResponse { HasError = false ,ErrorMessages = null};
        }
    }
}
