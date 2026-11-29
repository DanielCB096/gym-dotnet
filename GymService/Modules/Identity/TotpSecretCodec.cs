using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace GymService.Modules.Identity
{
    /// <summary>
    /// Codifica y decodifica secretos TOTP.
    /// Formato nuevo: Base32 (RFC 4648, sin relleno), compatible con las apps de
    /// autenticación. Formato heredado: Base64 URL-safe de 27 caracteres, que se
    /// sigue aceptando para no invalidar los secretos ya guardados.
    /// </summary>
    internal static class TotpSecretCodec
    {
        public const int SecretSizeBytes = 20;

        private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        public static string Generate()
        {
            var bytes = new byte[SecretSizeBytes];
            RandomNumberGenerator.Fill(bytes);
            return ToBase32(bytes);
        }

        public static byte[] Decode(string secret)
        {
            if (LooksLikeBase32(secret))
                return FromBase32(secret);

            return FromBase64Url(secret);
        }

        public static string ComputeCode(byte[] key, long timeStep)
        {
            var counterBytes = BitConverter.GetBytes(timeStep);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counterBytes);

            using var hmac = new HMACSHA1(key);
            var hash = hmac.ComputeHash(counterBytes);

            var offset = hash[hash.Length - 1] & 0x0F;
            var binary = ((hash[offset] & 0x7F) << 24)
                         | ((hash[offset + 1] & 0xFF) << 16)
                         | ((hash[offset + 2] & 0xFF) << 8)
                         | (hash[offset + 3] & 0xFF);

            return (binary % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        }

        private static bool LooksLikeBase32(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length != 32)
                return false;

            foreach (var c in value)
            {
                if (!((c >= 'A' && c <= 'Z') || (c >= '2' && c <= '7')))
                    return false;
            }

            return true;
        }

        private static string ToBase32(byte[] data)
        {
            var output = new StringBuilder((data.Length * 8 + 4) / 5);

            var buffer = 0;
            var bitsLeft = 0;
            foreach (var b in data)
            {
                buffer = (buffer << 8) | b;
                bitsLeft += 8;

                while (bitsLeft >= 5)
                {
                    bitsLeft -= 5;
                    output.Append(Base32Alphabet[(buffer >> bitsLeft) & 0x1F]);
                    buffer &= (1 << bitsLeft) - 1;
                }
            }

            if (bitsLeft > 0)
                output.Append(Base32Alphabet[(buffer << (5 - bitsLeft)) & 0x1F]);

            return output.ToString();
        }

        private static byte[] FromBase32(string value)
        {
            value = value.Trim().TrimEnd('=').ToUpperInvariant();

            var output = new byte[value.Length * 5 / 8];
            var buffer = 0;
            var bitsLeft = 0;
            var index = 0;

            foreach (var c in value)
            {
                var digit = Base32Alphabet.IndexOf(c);
                if (digit < 0)
                    throw new FormatException("Secreto Base32 inválido.");

                buffer = (buffer << 5) | digit;
                bitsLeft += 5;

                if (bitsLeft >= 8)
                {
                    bitsLeft -= 8;
                    output[index++] = (byte)((buffer >> bitsLeft) & 0xFF);
                    buffer &= (1 << bitsLeft) - 1;
                }
            }

            return output;
        }

        private static byte[] FromBase64Url(string value)
        {
            var normalized = value.Replace('-', '+').Replace('_', '/');
            switch (normalized.Length % 4)
            {
                case 2: normalized += "=="; break;
                case 3: normalized += "="; break;
            }

            return Convert.FromBase64String(normalized);
        }
    }
}
