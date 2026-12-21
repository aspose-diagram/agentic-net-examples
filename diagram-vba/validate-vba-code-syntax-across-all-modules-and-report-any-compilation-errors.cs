using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing VBA project
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the VBA project
            VbaProject vbaProject = diagram.VbaProject;

            // Output basic VBA project information
            Console.WriteLine($"VBA Project Name: {vbaProject.Name}");
            Console.WriteLine($"Is Signed: {vbaProject.IsSigned}");
            Console.WriteLine($"Is Protected: {vbaProject.IsProtected}");
            Console.WriteLine("Signer details are not exposed by the API.");

            // Iterate through all VBA modules
            VbaModuleCollection modules = vbaProject.Modules;
            if (modules == null || modules.Count == 0)
            {
                Console.WriteLine("No VBA modules found in the project.");
                return;
            }

            foreach (VbaModule module in modules)
            {
                Console.WriteLine($"\nModule: {module.Name}");

                string code = module.Codes ?? string.Empty;

                // Simple syntax validation:
                // 1. Count Sub/Function declarations
                int subCount = CountOccurrences(code, "Sub ");
                int functionCount = CountOccurrences(code, "Function ");
                int endSubCount = CountOccurrences(code, "End Sub");
                int endFunctionCount = CountOccurrences(code, "End Function");

                // Report missing declarations
                if (subCount == 0 && functionCount == 0)
                {
                    Console.WriteLine("  Error: Module does not contain any Sub or Function declarations.");
                }

                // Validate Sub/End Sub pairing
                if (subCount != endSubCount)
                {
                    Console.WriteLine($"  Error: Mismatch in Sub/End Sub count (Sub: {subCount}, End Sub: {endSubCount}).");
                }

                // Validate Function/End Function pairing
                if (functionCount != endFunctionCount)
                {
                    Console.WriteLine($"  Error: Mismatch in Function/End Function count (Function: {functionCount}, End Function: {endFunctionCount}).");
                }

                // Additional simple checks can be added here
                if (subCount == endSubCount && functionCount == endFunctionCount && (subCount > 0 || functionCount > 0))
                {
                    Console.WriteLine("  Syntax check passed.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper method to count non-overlapping occurrences of a substring
    private static int CountOccurrences(string source, string substring)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(substring))
            return 0;

        int count = 0;
        int index = 0;
        while ((index = source.IndexOf(substring, index, StringComparison.Ordinal)) != -1)
        {
            count++;
            index += substring.Length;
        }
        return count;
    }
}