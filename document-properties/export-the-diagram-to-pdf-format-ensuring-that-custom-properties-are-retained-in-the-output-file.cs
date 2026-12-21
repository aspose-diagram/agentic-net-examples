using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Output the number of custom properties (optional diagnostic)
                Console.WriteLine($"Custom properties count: {diagram.DocumentProps.CustomProps.Count}");

                // Iterate through custom properties and display their names and values
                foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
                {
                    string name = prop.Name;
                    string value = prop.CustomValue?.ValueString ?? string.Empty;
                    Console.WriteLine($"Custom Property - Name: {name}, Value: {value}");
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the target format
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Optionally specify a default font
                pdfOptions.DefaultFont = "Arial";

                // Save the diagram to PDF, preserving custom properties
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram exported to PDF successfully: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }
}