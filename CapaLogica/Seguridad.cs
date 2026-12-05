using System;
using System.Security.Cryptography;

namespace bancouh1.Capa_Logica
{
    public static class Seguridad
    {
        private const int Iteraciones = 600000;
        private const int LongitudClave = 32;

        // Formato del hash guardado: pbkdf2$<sal en base64>$<clave derivada en base64>
        // Es el mismo formato y los mismos parámetros del proyecto original
        // (PBKDF2 con SHA-256, 600000 iteraciones), así que CrearAccesoDemo.sql sigue valiendo.
        public static bool Verificar(string clave, string hash)
        {
            try
            {
                var partes = hash.Split('$');
                if (partes.Length != 3 || partes[0] != "pbkdf2") return false;

                var sal = Convert.FromBase64String(partes[1]);
                var esperado = Convert.FromBase64String(partes[2]);

                var actual = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, LongitudClave);

                // Comparación en tiempo constante
                return CryptographicOperations.FixedTimeEquals(actual, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
