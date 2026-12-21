using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram asynchronously
        Task<Diagram> loadTask = Task.Run(() =>
        {
            try
            {
                // Load diagram using the constructor
                return new Diagram(inputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
                throw;
            }
        });

        Diagram diagram;
        try
        {
            // Wait for the asynchronous load to complete
            diagram = loadTask.GetAwaiter().GetResult();
        }
        catch
        {
            // LoadTask already reported the error
            return;
        }

        // Use the diagram within a using block as required
        using (diagram)
        {
            try
            {
                // Retrieve the VBA project
                VbaProject vbaProject = diagram.VbaProject;

                // Output basic VBA project information
                Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
                Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
                Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");

                // List all VBA modules
                Console.WriteLine("VBA Modules:");
                foreach (VbaModule module in vbaProject.Modules)
                {
                    Console.WriteLine($"- Module Name: {module.Name}");
                    Console.WriteLine($"  Code Length: {module.Codes?.Length ?? 0} characters");
                }

                // Note: Detailed signer information is not exposed by the API
                Console.WriteLine("Signer details are not exposed by the Aspose.Diagram API.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing VBA project: {ex.Message}");
            }
        }
    }
}