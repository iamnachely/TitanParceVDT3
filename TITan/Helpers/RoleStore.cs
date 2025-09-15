using Common.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace TITan.Helpers
{
    public class RoleStore : IRoleStore<Rol>
    {
        private readonly IRepository<Rol> _repositoryRol;

        public RoleStore(IRepository<Rol> repository)
        {
            _repositoryRol = repository;
        }

        public async Task<IdentityResult> CreateAsync(Rol role, CancellationToken cancellationToken)
        {
            await _repositoryRol.AgregarAsync(role);

            return IdentityResult.Success;
        }

        public Task<IdentityResult> DeleteAsync(Rol role, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
           
        }

        public async Task<Rol?> FindByIdAsync(string roleId, CancellationToken cancellationToken)
        {
           return  await _repositoryRol.ObtenerPorIdAsync(roleId, "codigoRol");
        }

        public async Task<Rol?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
        {
            return await _repositoryRol.ObtenerPorIdAsync(normalizedRoleName, "codigoRol");
        }

        public Task<string?> GetNormalizedRoleNameAsync(Rol role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.codigoRol);
        }

        public Task<string> GetRoleIdAsync(Rol role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.codigoRol.ToString());
        }

        public Task<string?> GetRoleNameAsync(Rol role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.codigoRol);
        }

        public Task SetNormalizedRoleNameAsync(Rol role, string? normalizedName, CancellationToken cancellationToken)
        {
            role.codigoRol = normalizedName;
            return Task.CompletedTask;
        }

        public Task SetRoleNameAsync(Rol role, string? roleName, CancellationToken cancellationToken)
        {
            role.codigoRol = roleName;
            return Task.CompletedTask;
        }

        public Task<IdentityResult> UpdateAsync(Rol role, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
