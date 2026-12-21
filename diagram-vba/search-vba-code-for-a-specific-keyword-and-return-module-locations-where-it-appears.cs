using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing VBA macros
        string inputPath = "input.vsdx";

        // Keyword to search for in VBA code
        string keyword = "MyKeyword";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has a VBA project
            if (diagram.VbaProject == null)
            {
                Console.WriteLine("No VBA project found in the diagram.");
                return;
            }

            bool anyMatch = false;

            // Iterate through all VBA modules
            foreach (VbaModule module in diagram.VbaProject.Modules)
            {
                string code = module.Codes ?? string.Empty;

                // Search for the keyword (case‑insensitive)
                if (code.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    anyMatch = true;
                    Console.WriteLine($"Keyword \"{keyword}\" found in module: {module.Name}");

                    // Find line numbers where the keyword appears
                    string[] lines = code.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            Console.WriteLine($"  Line {i + 1}: {lines[i].Trim()}");
                        }
                    }
                }
            }

            if (!anyMatch)
            {
                Console.WriteLine($"Keyword \"{keyword}\" was not found in any VBA module.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}