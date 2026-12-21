using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the VSDX file
            Diagram diagram = new Diagram(inputPath);

            // Set a custom default font name for rendering
            FontConfigs.DefaultFontName = "CustomFont";

            // Optional: specify a custom font folder if needed
            // string customFontFolder = "fonts";
            // if (Directory.Exists(customFontFolder))
            // {
            //     FontConfigs.SetFontFolder(customFontFolder, true);
            // }

            // Prepare PDF save options and ensure the default font is used
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.DefaultFont = "CustomFont";

            // Save the diagram to PDF, which will render using the custom font
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}