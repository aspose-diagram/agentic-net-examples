using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdm";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simple credential verification (hard‑coded for demonstration).
        Console.Write("Enter username: ");
        string? user = Console.ReadLine();
        Console.Write("Enter password: ");
        string? pass = Console.ReadLine();

        // Fallback to defaults if nothing entered.
        user = string.IsNullOrWhiteSpace(user) ? "admin" : user.Trim();
        pass = string.IsNullOrWhiteSpace(pass) ? "password" : pass.Trim();

        // Check credentials.
        if (user != "admin" || pass != "password")
        {
            Console.Error.WriteLine("Invalid credentials. Operation aborted.");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project.
            VbaProject? vbaProject = diagram.VbaProject;

            if (vbaProject == null)
            {
                Console.WriteLine("No VBA project found in the diagram.");
            }
            else
            {
                // Output current VBA project status.
                Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
                Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
                Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");

                // If the project is protected, attempt to remove protection.
                if (vbaProject.IsProtected)
                {
                    // Remove protection by calling Protect with false.
                    vbaProject.Protect(false, string.Empty);
                    Console.WriteLine("VBA project protection removed.");
                }
                else
                {
                    Console.WriteLine("VBA project is not protected; no action needed.");
                }

                // Save the diagram preserving macros (macro‑enabled format).
                diagram.Save(outputPath, SaveFileFormat.Vsdm);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}