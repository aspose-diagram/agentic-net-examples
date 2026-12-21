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
        // Output files
        string shapeHtmlPath = "shape.html";
        if (!System.IO.File.Exists(shapeHtmlPath))
        {
            Console.Error.WriteLine($"File not found: {shapeHtmlPath}");
            return;
        }
        string fallbackImagePath = "fallback.png";
        string diagramSwfPath = "output.swf";
        string combinedHtmlPath = "combined.html";
        if (!System.IO.File.Exists(combinedHtmlPath))
        {
            Console.Error.WriteLine($"File not found: {combinedHtmlPath}");
            return;
        }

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

            // Get the first page
            Page page = diagram.Pages[0];

            // Retrieve the first shape on the page
            Shape shape = null;
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                shape = page.Shapes[i];
                if (shape != null)
                    break;
            }

            if (shape == null)
            {
                Console.Error.WriteLine("No shape found in the diagram.");
                return;
            }

            // Export the shape to HTML
            HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
            shape.ToHTML(shapeHtmlPath, htmlOptions);

            // Export the shape to a PNG image for fallback
            ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
            shape.ToImage(fallbackImagePath, pngOptions);

            // Export the whole diagram to SWF
            diagram.Save(diagramSwfPath, SaveFileFormat.Swf);

            // Create combined HTML that embeds SWF with PNG fallback
            string combinedHtmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Shape with SWF fallback</title>
</head>
<body>
    <object type=""application/x-shockwave-flash"" data=""{Path.GetFileName(diagramSwfPath)}"" width=""800"" height=""600"">
        <param name=""movie"" value=""{Path.GetFileName(diagramSwfPath)}"" />
        <img src=""{Path.GetFileName(fallbackImagePath)}"" alt=""Fallback image"" width=""800"" height=""600"" />
        Your browser does not support embedded SWF files.
    </object>
</body>
</html>";

            // Write the combined HTML file
            File.WriteAllText(combinedHtmlPath, combinedHtmlContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}