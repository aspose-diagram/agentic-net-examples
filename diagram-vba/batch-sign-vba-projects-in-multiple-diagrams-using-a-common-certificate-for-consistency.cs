using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Aspose.Diagram;
using Aspose.Diagram.Vba;
using Aspose.Diagram.DigitalSignatures;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folders, and certificate information
        string inputFolder = "input";
        string outputFolder = "output";
        string certificatePath = "certificate.pfx";
        string password = "password";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Load or create the signing certificate
        X509Certificate2 signingCertificate;
        if (File.Exists(certificatePath))
        {
            try
            {
                signingCertificate = new X509Certificate2(certificatePath, password);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load certificate: {ex.Message}");
                return;
            }
        }
        else
        {
            // Create a self‑signed certificate if no file is provided
            try
            {
                using (RSA rsa = RSA.Create(2048))
                {
                    var request = new CertificateRequest(
                        "CN=Aspose Diagram Signer",
                        rsa,
                        HashAlgorithmName.SHA256,
                        RSASignaturePadding.Pkcs1);

                    var notBefore = DateTimeOffset.UtcNow.AddDays(-1);
                    var notAfter = DateTimeOffset.UtcNow.AddYears(1);
                    var created = request.CreateSelfSigned(notBefore, notAfter);
                    signingCertificate = new X509Certificate2(created.Export(X509ContentType.Pfx, password), password);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to create self‑signed certificate: {ex.Message}");
                return;
            }
        }

        // Process each Visio file in the input folder
        foreach (string inputPath in Directory.GetFiles(inputFolder, "*.vsdx"))
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Access the VBA project
                    VbaProject vbaProject = diagram.VbaProject;

                    // Output current VBA project status
                    Console.WriteLine($"Processing '{Path.GetFileName(inputPath)}':");
                    Console.WriteLine($"  VBA Project Name: {vbaProject.Name}");
                    Console.WriteLine($"  Is Signed: {vbaProject.IsSigned}");
                    Console.WriteLine($"  Is Protected: {vbaProject.IsProtected}");

                    // Sign the VBA project if it is not already signed
                    if (!vbaProject.IsSigned)
                    {
                        var digitalSignature = new DigitalSignature(signingCertificate, "Batch signed by Aspose.Diagram", DateTime.Now);
                        vbaProject.Sign(digitalSignature);
                        Console.WriteLine("  VBA project signed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("  VBA project is already signed; skipping signing.");
                    }

                    // Prepare output file path (save as macro‑enabled format)
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".vsdm";
                    string outputPath = Path.Combine(outputFolder, outputFileName);

                    // Save the diagram with the updated VBA signature
                    diagram.Save(outputPath, SaveFileFormat.Vsdm);
                    Console.WriteLine($"  Saved signed diagram to '{outputPath}'.");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}