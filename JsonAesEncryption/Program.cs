using System.Security.Cryptography;
using System.Text;

string jsonOriginal = File.ReadAllText("appsettings.json");
string minhaChave = "Sua chave aqui"; // Substitir pela sua chave de AES
byte[] keyBytes = Encoding.UTF8.GetBytes(minhaChave.PadRight(32).Substring(0, 32));

using (Aes aes = Aes.Create())
{
    aes.Key = keyBytes;
    aes.GenerateIV();


    using var encryptor = aes.CreateEncryptor();
    using var memoryStream = new MemoryStream();

    memoryStream.Write(aes.IV, 0, aes.IV.Length);

    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
    using (var streamWriter = new StreamWriter(cryptoStream))
    {
        streamWriter.Write(jsonOriginal);
    }

    File.WriteAllBytes("appsettings.aes", memoryStream.ToArray());
}