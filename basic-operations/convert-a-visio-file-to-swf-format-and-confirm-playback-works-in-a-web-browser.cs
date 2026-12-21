using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output SWF file path
        string outputPath = "output.swf";
        // Output HTML file that embeds the SWF
        string outputHtmlPath = "output.html";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure SWF save options (export first page only)
            SWFSaveOptions swfOptions = new SWFSaveOptions();
            swfOptions.PageIndex = 0;               // start from first page
            swfOptions.PageCount = 1;               // export a single page
            swfOptions.SaveFormat = SaveFileFormat.Swf;
            swfOptions.ViewerIncluded = true;       // include the viewer

            // Save the diagram as SWF
            diagram.Save(outputPath, swfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during SWF conversion: {ex.Message}");
            return;
        }

        try
        {
            // Generate a simple HTML page that embeds the SWF file
            string htmlContent = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <title>SWF Playback Test</title>
</head>
<body>
    <h2>Visio Diagram Playback (SWF)</h2>
    <object data=""{outputPath}"" type=""application/x-shockwave-flash"" width=""800"" height=""600"">
        <param name=""movie"" value=""{outputPath}"" />
        Your browser does not support SWF playback.
    </object>
</body>
</html>";

            File.WriteAllText(outputHtmlPath, htmlContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing HTML file: {ex.Message}");
            return;
        }

        // Indicate successful conversion
        Console.WriteLine($"Conversion completed. SWF saved to '{outputPath}'.");
        Console.WriteLine($"Open '{outputHtmlPath}' in a web browser to verify playback.");
    }
}