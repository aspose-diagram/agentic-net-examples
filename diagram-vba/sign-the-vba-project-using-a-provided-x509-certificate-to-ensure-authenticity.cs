using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.DigitalSignatures;
using Aspose.Diagram.Vba;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string certificatePath = "certificate.pfx";
        string password = "password";
        string outputPath = "output.vsdm";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify certificate file exists
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file does not exist: {certificatePath}");
            return;
        }

        try
        {
            // Load the X509 certificate from the .pfx file
            X509Certificate2 certificate = new X509Certificate2(certificatePath, password);

            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Sign the VBA project with the loaded certificate
                diagram.VbaProject.Sign(new DigitalSignature(certificate, "Signed by Aspose.Diagram example", DateTime.Now));

                // Output VBA project information
                Console.WriteLine($"VBA Project Name: {diagram.VbaProject.Name}");
                Console.WriteLine($"Is Signed: {diagram.VbaProject.IsSigned}");
                Console.WriteLine($"Is Protected: {diagram.VbaProject.IsProtected}");
                Console.WriteLine("Modules in VBA project:");
                foreach (VbaModule module in diagram.VbaProject.Modules)
                {
                    Console.WriteLine($" - {module.Name}");
                }
                Console.WriteLine("Signer details are not exposed by the API.");

                // Save the diagram in a macro‑enabled format to preserve the signed VBA project
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}