using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file
        string outputPath = "output.vsdx";
        // Name of the shape whose hyperlink should be removed
        string targetShapeName = "MyShape";
        // Name of the hyperlink to remove
        string targetHyperlinkName = "MyLink";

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

            bool hyperlinkRemoved = false;

            // Iterate through all pages and shapes to find the target shape
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Match shape by its universal name
                    if (shape.NameU == targetShapeName)
                    {
                        // Ensure the shape has hyperlinks collection
                        if (shape.Hyperlinks != null)
                        {
                            // Iterate backwards to safely remove items
                            for (int i = shape.Hyperlinks.Count - 1; i >= 0; i--)
                            {
                                Hyperlink link = shape.Hyperlinks[i];
                                // Match hyperlink by its Name property
                                if (link.Name == targetHyperlinkName)
                                {
                                    // Remove the matching hyperlink
                                    shape.Hyperlinks.RemoveAt(i);
                                    hyperlinkRemoved = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            if (!hyperlinkRemoved)
            {
                Console.WriteLine("Specified hyperlink was not found.");
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}