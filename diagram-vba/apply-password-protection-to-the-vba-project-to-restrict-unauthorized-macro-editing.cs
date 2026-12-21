using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must be a macro-enabled or regular Visio file)
        string inputPath = "input.vsdx";
        // Output file will be saved as a macro-enabled Visio file
        string outputPath = "output.vsdm";
        // Password to protect the VBA project
        string password = "password";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Apply password protection to the VBA project (lock for viewing)
            diagram.VbaProject.Protect(true, password);

            // Validate that the password was set correctly
            bool isPasswordValid = diagram.VbaProject.ValidatePassword(password);
            Console.WriteLine($"Password validation result: {isPasswordValid}");

            // Output basic VBA project information
            Console.WriteLine($"VBA Project Name: {diagram.VbaProject.Name}");
            Console.WriteLine($"Is Signed: {diagram.VbaProject.IsSigned}");
            Console.WriteLine($"Is Protected: {diagram.VbaProject.IsProtected}");

            // Save the diagram in macro-enabled format
            diagram.Save(outputPath, SaveFileFormat.Vsdm);
            Console.WriteLine($"Diagram saved with VBA protection to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}