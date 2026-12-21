using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the encrypted SolutionXML.
        string inputPath = "input.vsdx";
        // Decryption key (plain text).
        string key = "mySecretKey";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Locate the encrypted SolutionXML element (by name).
            SolutionXML? encryptedXml = null;
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                if (solXml.Name == "EncryptedSolution")
                {
                    encryptedXml = solXml;
                    break;
                }
            }

            if (encryptedXml == null)
            {
                Console.Error.WriteLine("Encrypted SolutionXML element not found.");
                return;
            }

            // Assume the stored XmlValue is Base64‑encoded encrypted data.
            byte[] encryptedBytes;
            try
            {
                encryptedBytes = Convert.FromBase64String(encryptedXml.XmlValue);
            }
            catch (FormatException)
            {
                Console.Error.WriteLine("The SolutionXML XmlValue is not valid Base64.");
                return;
            }

            // Derive a 256‑bit AES key from the provided key string.
            byte[] keyBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
            // Use a zero IV for simplicity (must match the encryption side).
            byte[] iv = new byte[16];

            // Decrypt the data using AES‑CBC with PKCS7 padding.
            string decryptedXml;
            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(encryptedBytes, 0, encryptedBytes.Length);
                    cs.FlushFinalBlock();
                    decryptedXml = Encoding.UTF8.GetString(ms.ToArray());
                }
            }

            Console.WriteLine("Decrypted SolutionXML:");
            Console.WriteLine(decryptedXml);

            // Verify integrity by comparing a stored SHA‑256 hash (if present).
            // Expected hash is stored in a separate SolutionXML element named "EncryptedSolutionHash".
            string? expectedHashBase64 = null;
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                if (solXml.Name == "EncryptedSolutionHash")
                {
                    expectedHashBase64 = solXml.XmlValue;
                    break;
                }
            }

            if (!string.IsNullOrEmpty(expectedHashBase64))
            {
                byte[] expectedHash;
                try
                {
                    expectedHash = Convert.FromBase64String(expectedHashBase64);
                }
                catch (FormatException)
                {
                    Console.Error.WriteLine("Stored hash is not valid Base64.");
                    return;
                }

                byte[] actualHash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(decryptedXml));

                bool hashesMatch = CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
                if (hashesMatch)
                {
                    Console.WriteLine("Integrity check passed: hash matches.");
                }
                else
                {
                    Console.Error.WriteLine("Integrity check failed: hash does not match.");
                }
            }
            else
            {
                Console.WriteLine("No integrity hash found; skipping verification.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}