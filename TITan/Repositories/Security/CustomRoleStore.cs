using Common.Data.Entities;
using Microsoft.AspNetCore.Identity;
using TITan.Helpers;

namespace TITan.Repositories.Security
{
    public class CustomRoleStore : IRoleStore<IdentityRole>
    {
        private readonly IRepository<Rol> _repositoryRol;
        private readonly IConfiguration _configuration;

        public CustomRoleStore(IRepository<Rol> repositoryRol, IConfiguration configuration)
        {
            _repositoryRol = repositoryRol;
            _configuration = configuration;
        }

        public async Task<IdentityResult> CreateAsync(IdentityRole role, CancellationToken cancellationToken)
        {
            var rol = new Rol
            {
                //CodigoRol = role.Id,
                //Nombre = role.Name,
                //Descripcion = role.Description
                codigoRol =role.Name,
            };

            await _repositoryRol.AgregarAsync(rol, "rol");

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(IdentityRole role, CancellationToken cancellationToken)
        {
            var rol = await _repositoryRol.ObtenerPorIdAsync(role.Id, "codigoRol");
            if (rol != null)
            {
               // await _repositoryRol.EliminarAsync(rol, "rol");
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityRole> FindByIdAsync(string roleId, CancellationToken cancellationToken)
        {
            var rol = await _repositoryRol.ObtenerPorIdAsync(roleId, "codigoRol");
            if (rol != null)
            {
                return new IdentityRole { Id = rol.codigoRol, Name = rol.codigoRol };
            }

            return null;
        }

        public async Task<IdentityRole> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
        {
            var rol = await _repositoryRol.ObtenerPorIdAsync(normalizedRoleName, "codigoRol");
            if (rol != null)
            {
                return new IdentityRole { Id = rol.codigoRol, Name = rol.codigoRol };
            }

            return null;
        }

        public Task<string> GetRoleIdAsync(IdentityRole role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.Id);
        }

        public Task<string> GetRoleNameAsync(IdentityRole role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.Name);
        }

        public Task SetRoleNameAsync(IdentityRole role, string roleName, CancellationToken cancellationToken)
        {
            role.Name = roleName;
            return Task.CompletedTask;
        }

        public async Task<IdentityResult> UpdateAsync(IdentityRole role, CancellationToken cancellationToken)
        {
            var rol = await _repositoryRol.ObtenerPorIdAsync(role.Id, "codigoRol");
            if (rol != null)
            {
                rol.codigoRol = role.Name;

                await _repositoryRol.ActualizarAsync(rol, "rol");
            }

            return IdentityResult.Success;
        }

        public void Dispose()
        {
            // No-op
        }

        public  Task<string?> GetNormalizedRoleNameAsync(IdentityRole role, CancellationToken cancellationToken)
        {

            return Task.FromResult(role.NormalizedName);
        }

        public Task SetNormalizedRoleNameAsync(IdentityRole role, string? normalizedName, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.NormalizedName);
        }
    }
}
