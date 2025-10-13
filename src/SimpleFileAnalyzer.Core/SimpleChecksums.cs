using System.Security.Cryptography;
using System.Text;

namespace SimpleFileAnalyzer.Core;

public class SimpleChecksums
{
    public static string GetMD5Checksum(string fileContent)
    {
        using (var md5 = MD5.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(fileContent);
            byte[] hash = md5.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    public static string GetSHA256Checksum(string fileContent)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(fileContent);
            byte[] hash = sha256.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    public static string GetSHA512Checksum(string fileContent)
    {
        using (var sha512 = SHA512.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(fileContent);
            byte[] hash = sha512.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}