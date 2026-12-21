using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Text;

class FontWarningCallback : IWarningCallback
{
    public bool FontSubstitutionOccurred { get; private set; } = false;

    // This method is called for each warning generated during saving.
    public void Warning(WarningInfo info)
    {
        if (info.WarningType == WarningType.FontSubstitution)
        {
            FontSubstitutionOccurred = true;
            Console.Error.WriteLine($"Font substitution warning: {info.Description}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Configure font folder for rendering
        try
        {
            // Point to the system fonts folder (recursive search)
            FontConfigs.SetFontFolder(@"C:\Windows\Fonts", true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error configuring font folder: {ex.Message}");
            return;
        }

        // Convert Visio diagram to PDF with font warning callback
        FontWarningCallback warningCallback = new FontWarningCallback();
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set a fallback font in case a required font is missing
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.DefaultFont = "Arial";

                // Assign the warning callback to capture font substitution warnings
                pdfOptions.WarningCallback = warningCallback;

                // Save the diagram as PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF conversion: {ex.Message}");
            return;
        }

        // Verify that all fonts used in the diagram are embedded (no substitution warnings)
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                if (!warningCallback.FontSubstitutionOccurred)
                {
                    Console.WriteLine("All fonts are successfully embedded in the PDF (no substitution warnings).");
                }
                else
                {
                    Console.Error.WriteLine("One or more fonts were not embedded in the PDF (font substitution occurred).");
                }

                // Additional check: list fonts used in the diagram
                Console.WriteLine("Fonts used in the diagram:");
                foreach (Font diagramFont in diagram.Fonts)
                {
                    Console.WriteLine($"- {diagramFont.Name}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF font verification: {ex.Message}");
        }
    }
}
