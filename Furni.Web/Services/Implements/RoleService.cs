using Furni.Web.DTOs.Role;
using Furni.Web.Models;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Furni.Web.Services.Implements
{
    public class RoleService : IRoleService
    {
        readonly RoleManager<Role> _roleManager;

        public RoleService(RoleManager<Role> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<string> CreateAsync(RoleCreateDto dto)
        {
            var role = new Role
            {
                Name = dto.Name,
                Description = dto.Description
            };
            await _roleManager.CreateAsync(role);
            return $"{role.Name} role created successfully!";
        }

        public async Task<List<RoleGetDto>> GetAllAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var dtos = roles.Select(role => new RoleGetDto()
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            }).ToList();
            return dtos;
        }

        public async Task<RoleGetDto> GetSingleAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) throw new Exception("Role not found");
            return new RoleGetDto()
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }

        public async Task<string> RemoveAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) throw new Exception("Role not found");
            await _roleManager.DeleteAsync(role);
            return $"{role.Name} role removed successfully!";
        }
    }
}
