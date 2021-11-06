using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Api.Helpers.Security
{
	public class AESOperations
	{
		//https://docs.microsoft.com/en-us/dotnet/standard/security/encrypting-data?redirectedfrom=MSDN
		public static byte[] EncyptedTextAndStoreToFile(string imagePath, string text)
		{
			byte[] encryptionKey = null;

			using (FileStream fileStream = new FileStream(imagePath, FileMode.OpenOrCreate))
			{
				using (Aes aes = Aes.Create())
				{
					byte[] key = aes.Key;

					encryptionKey = key;

					aes.Key = key;

					//Generated IV is written to beginning of FileStream, so it can be read and used for decryption
					byte[] iv = aes.IV;
					fileStream.Write(iv, 0, iv.Length);

					using (CryptoStream cryptoStream = new CryptoStream(fileStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
					{
						using (StreamWriter encryptWriter = new StreamWriter(cryptoStream))
						{
							encryptWriter.WriteLine(text);
						}
					}
				}
			}

			return encryptionKey;
		}

		public static async Task<string> DecryptTextFromFile(byte[] encryptionKey, string imagePath)
		{
			string decryptedText = null;

			using (FileStream fileStream = new FileStream(imagePath, FileMode.Open))
			{
				using (Aes aes = Aes.Create())
				{
					byte[] iv = new byte[aes.IV.Length];
					int numBytesToRead = aes.IV.Length;
					int numBytesRead = 0;
					while (numBytesToRead > 0)
					{
						int n = fileStream.Read(iv, numBytesRead, numBytesToRead);
						if (n == 0) break;

						numBytesRead += n;
						numBytesToRead -= n;
					}

					byte[] key = encryptionKey;

					using (CryptoStream cryptoStream = new CryptoStream(fileStream, aes.CreateDecryptor(key, iv), CryptoStreamMode.Read))
					{
						using (StreamReader decryptReader = new StreamReader(cryptoStream))
						{
							decryptedText = await decryptReader.ReadToEndAsync();
						}
					}
				}
			}
			return decryptedText;
		}
	}
}
