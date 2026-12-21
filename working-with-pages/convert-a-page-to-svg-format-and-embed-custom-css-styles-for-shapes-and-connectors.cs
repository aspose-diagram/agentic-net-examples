using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output SVG file path
        string outputPath = "output.svg";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram and export the first page to SVG
        try
        {
            // Use a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure SVG save options to export only the first page
                SVGSaveOptions svgOptions = new SVGSaveOptions
                {
                    PageIndex = 0,                 // Export page at index 0
                    // PageCount property is not available in this version; exporting a single page is handled by PageIndex alone
                    SVGFitToViewPort = true,       // Fit SVG to viewport
                    ExportGuideShapes = false,     // Do not export guide shapes
                    IsExportComments = false       // Do not export comments
                };

                // Save the selected page as SVG
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
            return;
        }

        // Embed custom CSS into the generated SVG
        try
        {
            // Read the generated SVG content
            string svgContent = File.ReadAllText(outputPath, Encoding.UTF8);

            // Define custom CSS to style shapes and connectors
            string customCss = @"
.shape { stroke:#ff0000; fill:#00ff00; }
.connector { stroke:#0000ff; }
";

            // Build the <style> block with CDATA wrapper
            string styleBlock = $"<style type=\"text/css\"><![CDATA[{customCss}]]></style>";

            // Find the position after the opening <svg> tag
            int svgTagEnd = svgContent.IndexOf('>');
            if (svgTagEnd != -1)
            {
                // Insert the style block right after the opening tag
                int insertPos = svgTagEnd + 1;
                StringBuilder sb = new StringBuilder(svgContent);
                sb.Insert(insertPos, "\n" + styleBlock + "\n");
                svgContent = sb.ToString();

                // Write the modified SVG back to the file
                File.WriteAllText(outputPath, svgContent, Encoding.UTF8);
            }
            else
            {
                Console.Error.WriteLine("Unable to locate the opening <svg> tag in the generated SVG.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error embedding custom CSS into SVG: {ex.Message}");
        }
    }
}
