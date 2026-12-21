using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio macro-enabled file.
        string inputPath = "input.vsdm";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram contains a VBA project.
            if (diagram.VbaProject == null)
            {
                Console.WriteLine("No VBA project found in the diagram.");
                return;
            }

            // Iterate through each VBA module.
            foreach (VbaModule module in diagram.VbaProject.Modules)
            {
                string code = module.Codes ?? string.Empty;

                // Find all Sub and Function declarations.
                MatchCollection matches = Regex.Matches(
                    code,
                    @"\b(Sub|Function)\s+([A-Za-z0-9_]+)",
                    RegexOptions.IgnoreCase);

                // If no macros are found in this module, continue.
                if (matches.Count == 0)
                {
                    continue;
                }

                // Output each macro name with its containing module.
                foreach (Match match in matches)
                {
                    string macroName = match.Groups[2].Value;
                    Console.WriteLine($"Module: {module.Name}, Macro: {macroName}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}