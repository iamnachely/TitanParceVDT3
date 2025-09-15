using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Identity;
using System.Data.SqlClient;
using System.Security;
using TITan.Helpers;
using TITan.Models;

namespace TITan.Repositories.Security
{
    public class UsuarioStore : IUserStore<Usuario>, IUserSecurityStampStore<Usuario>, IUserEmailStore<Usuario>, IUserPasswordStore<Usuario>
    {
        private readonly IRepository<Usuario> _repositorieUsuario;
        private readonly IRepository<UserViewModel> _repositorieUserViewModel;
        private readonly IConfiguration _configuration;

        public UsuarioStore(IRepository<Usuario> repositorieUsuario, IRepository<UserViewModel> repositorieUserViewModel,
            IConfiguration configuration)
        {
            _repositorieUsuario = repositorieUsuario;
            _repositorieUserViewModel = repositorieUserViewModel;
            _configuration = configuration;
        }

        public Task AddToRoleAsync(Usuario user, string roleName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<IdentityResult> CreateAsync(Usuario user, CancellationToken cancellationToken)
        {
            var model = new UserViewModel
            {
                Nombre = user.Nombre,
                Apellido = user.Apellido,
                Clave  = user.Clave,
                Activo = true,
                Email = user.Email,
                Auth2FACode = 1,
                Imagen = user.Imagen,
                Rol = user.Rol,
                Telefono = user.Telefono,
                UserName = user.UserName,
                SecurityStamp= Guid.NewGuid().ToString()

            };

            await _repositorieUserViewModel.AgregarAsync(model,"usuario");

            //await _repositorieUsuario.Agregar(user);
            return IdentityResult.Success;
        }

        public Task<IdentityResult> DeleteAsync(Usuario user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            
        }

        public async Task<Usuario?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            var usuarios = await _repositorieUsuario.GetIdAllAsync(normalizedEmail, "email");
            if (usuarios.Count() > 0)
            {
                return usuarios.FirstOrDefault();
            }

            return null;
        }

        public async Task<Usuario?> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            var usuarios = await _repositorieUsuario.GetIdAllAsync(userId, "codigoUsuario");
            if (usuarios.Count() >0)
            {
                return usuarios.FirstOrDefault();
            }

            return null;
        }

        public async Task<Usuario?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            return await _repositorieUsuario.GetUserByEmailAsync(normalizedUserName);

        }

        public Task<string?> GetEmailAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Email);
        }

        public async Task<bool> GetEmailConfirmedAsync(Usuario user, CancellationToken cancellationToken)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();

                var query = "SELECT email FROM usuario WHERE codigoUsuario = @Id";
                var parameters = new { Id = user.CodigoUsuario };

                var result = await connection.QuerySingleOrDefaultAsync(query, parameters);
                if (result != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
        }

        public Task<string?> GetNormalizedEmailAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Email);
        }

        public Task<string?> GetNormalizedUserNameAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.UserName); 
        }

        public Task<string?> GetPasswordHashAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Clave);
        }

        //public async Task<IList<string>> GetRolesAsync(Usuario user, CancellationToken cancellationToken)
        //{
        //    //var roles = await _repositoryRol.(user.Rol);
        //    var rol = await _repositoryRol.ObtenerPorIdAsync(user.Rol,"codigoRol");
        //    var roles = rol.codigoRol.Select(x => x.ToString()).ToArray();
        //    return roles;
        //}

        public async Task<string?> GetSecurityStampAsync(Usuario user, CancellationToken cancellationToken)
        {
            return await Task.FromResult(user.SecurityStamp);
        }

        public Task<string> GetUserIdAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.CodigoUsuario.ToString());
        }

        public Task<string?> GetUserNameAsync(Usuario user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.UserName);
        }

        public async Task<IList<Usuario>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
        {
            var usuarios = await _repositorieUsuario.GetIdAllAsync(roleName, "rol");

            return usuarios.ToList();
        }

        public Task<bool> HasPasswordAsync(Usuario user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsInRoleAsync(Usuario user, string roleName, CancellationToken cancellationToken)
        {
            var usuario =  await _repositorieUsuario.ObtenerPorIdAsync(user.Email, "email");
            if (usuario != null)
            {
                if (usuario.Rol != null)
                {

                    if (usuario.Rol.ToUpper() == roleName.ToUpper())
                    {
                        return true;
                    } 
                }
            }

            return false;
        }

        public Task RemoveFromRoleAsync(Usuario user, string roleName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetEmailAsync(Usuario user, string? email, CancellationToken cancellationToken)
        {
            user.Email = email;
            return Task.CompletedTask;
        }

        public Task SetEmailConfirmedAsync(Usuario user, bool confirmed, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetNormalizedEmailAsync(Usuario user, string? normalizedEmail, CancellationToken cancellationToken)
        {
            user.Email = normalizedEmail;
            return Task.CompletedTask;
        }

        public Task SetNormalizedUserNameAsync(Usuario user, string? normalizedName, CancellationToken cancellationToken)
        {
            user.Nombre = normalizedName;
            return Task.CompletedTask;
        }

        public Task SetPasswordHashAsync(Usuario user, string? passwordHash, CancellationToken cancellationToken)
        {
            user.Clave = passwordHash;
            return Task.CompletedTask;
        }

        public async Task SetSecurityStampAsync(Usuario user, string stamp, CancellationToken cancellationToken)
        {
            user.SecurityStamp = stamp;
            //await _context.SaveChangesAsync(cancellationToken);
           
        }

        public Task SetUserNameAsync(Usuario user, string? userName, CancellationToken cancellationToken)
        {
            user.UserName = userName;
            return Task.CompletedTask;
        }

        public async Task<IdentityResult> UpdateAsync(Usuario user, CancellationToken cancellationToken)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();

                var parameters = new DynamicParameters();
                parameters.Add("@codigoUsuario", user.CodigoUsuario);
                parameters.Add("@Email", user.Email);
                parameters.Add("@PasswordHash", user.Clave);
                parameters.Add("@SecurityStamp", user.SecurityStamp);

                await connection.ExecuteAsync("UPDATE usuario SET email = @Email, clave = @PasswordHash, SecurityStamp = @SecurityStamp WHERE codigoUsuario = @codigoUsuario", 
                    parameters);

                return IdentityResult.Success;
            }
        }
    }
}
