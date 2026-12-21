using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Access the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page does not contain any shapes.");
                    return;
                }

                // Retrieve the first shape on the page
                Shape shape = page.Shapes[0];

                // Ensure the shape has at least one paragraph
                if (shape.Paras.Count == 0)
                {
                    Console.Error.WriteLine("The selected shape does not contain any paragraphs.");
                    return;
                }

                // Iterate through the paragraph collection and output each paragraph's line spacing
                for (int i = 0; i < shape.Paras.Count; i++)
                {
                    // Each item in the Paras collection is a Para object
                    Para para = shape.Paras[i];

                    // Output paragraph index and its line spacing value
                    Console.WriteLine($"Paragraph {i + 1}: Line spacing = {para.SpLine.Value}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}