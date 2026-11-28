using System.Security.Cryptography;
using System.Text;

namespace Veterinaria.Flujo.Flujos
{
    public static class Seguridad
    {
        public static string GenerarHash(string texto)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));

            var resultado = new StringBuilder();
            foreach (var b in bytes)
                resultado.Append(b.ToString("x2"));

            return resultado.ToString();
        }
    }
}
