using System.Security.Cryptography;
using System.Text;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    public interface ISecurityService
    {
        string HashPasswordMd5(string input);
        string HashPasswordSha256(string input);
        bool VerifyPassword(string rawPassword, string storedHash);
    }

    /// <summary>Patrón Strategy: algoritmos de hash intercambiables (OCP).</summary>
    public interface IPasswordHashStrategy
    {
        string Nombre { get; }
        string Hash(string input);
    }

    public class Md5PasswordHashStrategy : IPasswordHashStrategy
    {
        public string Nombre => "MD5";

        public string Hash(string input)
        {
            using var md5 = MD5.Create();
            return Convert.ToHexString(md5.ComputeHash(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
        }
    }

    public class Sha256PasswordHashStrategy : IPasswordHashStrategy
    {
        public string Nombre => "SHA256";

        public string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
        }
    }

    public class SecurityService : ISecurityService
    {
        private readonly IReadOnlyList<IPasswordHashStrategy> _estrategias;

        public SecurityService(IEnumerable<IPasswordHashStrategy> estrategias)
        {
            _estrategias = estrategias.ToList();
        }

        private string HashCon(string nombre, string input) =>
            string.IsNullOrEmpty(input) ? string.Empty
                : _estrategias.First(e => e.Nombre == nombre).Hash(input);

        public string HashPasswordMd5(string input) => HashCon("MD5", input);

        public string HashPasswordSha256(string input) => HashCon("SHA256", input);

        /// <summary>Compara contra cada algoritmo registrado. Ya no existe comparación en texto plano.</summary>
        public bool VerifyPassword(string rawPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(rawPassword) || string.IsNullOrEmpty(storedHash))
                return false;

            return _estrategias.Any(e =>
                string.Equals(e.Hash(rawPassword), storedHash, StringComparison.OrdinalIgnoreCase));
        }
    }
}
