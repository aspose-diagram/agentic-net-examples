using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file that contains VBA macros
        string inputPath = "input.vsdm";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram (macro-enabled)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Output basic VBA project information
                if (diagram.VbaProject != null)
                {
                    Console.WriteLine($"VBA Project Name: {diagram.VbaProject.Name}");
                    Console.WriteLine($"Is Signed: {diagram.VbaProject.IsSigned}");
                    Console.WriteLine($"Is Protected: {diagram.VbaProject.IsProtected}");
                    Console.WriteLine("Modules:");
                    foreach (VbaModule module in diagram.VbaProject.Modules)
                    {
                        Console.WriteLine($" - {module.Name}");
                    }
                }
                else
                {
                    Console.WriteLine("No VBA project found in the diagram.");
                }

                // Save the diagram, preserving macros, to a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    diagram.Save(ms, SaveFileFormat.Vsdm);
                    ms.Position = 0; // Reset for reading/transmission

                    // Example output: size of the generated stream
                    Console.WriteLine($"Diagram saved to memory stream. Size: {ms.Length} bytes.");

                    // The memory stream (ms) can now be transmitted over a network.
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}