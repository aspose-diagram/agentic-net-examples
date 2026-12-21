using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for generated files
        string outputFolder = "output";
        Directory.CreateDirectory(outputFolder);

        Diagram diagram;
        try
        {
            // Load the diagram from the input file
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Loop over the required export formats
        string[] formats = { "HTML", "PNG", "SVG" };
        foreach (string fmt in formats)
        {
            try
            {
                switch (fmt)
                {
                    case "HTML":
                        // Configure HTML save options to export hidden pages
                        HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                        htmlOptions.ExportHiddenPage = true;
                        string htmlPath = Path.Combine(outputFolder, "output.html");
                        diagram.Save(htmlPath, htmlOptions);
                        break;

                    case "PNG":
                        // Configure image save options for PNG with hidden pages exported
                        ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                        pngOptions.ExportHiddenPage = true;
                        string pngPath = Path.Combine(outputFolder, "output.png");
                        diagram.Save(pngPath, pngOptions);
                        break;

                    case "SVG":
                        // Configure SVG save options to export hidden pages
                        SVGSaveOptions svgOptions = new SVGSaveOptions();
                        svgOptions.ExportHiddenPage = true;
                        string svgPath = Path.Combine(outputFolder, "output.svg");
                        diagram.Save(svgPath, svgOptions);
                        break;

                    default:
                        // This block should never be reached
                        Console.Error.WriteLine($"Unsupported format: {fmt}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error exporting {fmt}: {ex.Message}");
            }
        }
    }
}