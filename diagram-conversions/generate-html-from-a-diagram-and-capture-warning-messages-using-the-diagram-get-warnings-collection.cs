using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputPath = "output.html";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create a warning collector to capture warnings during save
        var warningCollector = new WarningCollector();

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options and assign the warning callback
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.WarningCallback = warningCollector;

                // Save the diagram as HTML
                diagram.Save(outputPath, htmlOptions);
            }

            // After saving, output any captured warnings
            if (warningCollector.Warnings.Count > 0)
            {
                Console.WriteLine("Warnings captured during HTML export:");
                foreach (string warning in warningCollector.Warnings)
                {
                    Console.WriteLine($"- {warning}");
                }
            }
            else
            {
                Console.WriteLine("HTML export completed without warnings.");
            }
        }
        catch (Exception ex)
        {
            // Write any exceptions to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

// Implementation of IWarningCallback to collect warning messages
class WarningCollector : IWarningCallback
{
    private readonly List<string> _warnings = new List<string>();

    // Expose collected warnings as a read‑only list
    public IReadOnlyList<string> Warnings => _warnings;

    // Called by Aspose.Diagram when a warning occurs
    public void Warning(WarningInfo warning)
    {
        // Store the warning description
        _warnings.Add(warning.Description);
    }
}