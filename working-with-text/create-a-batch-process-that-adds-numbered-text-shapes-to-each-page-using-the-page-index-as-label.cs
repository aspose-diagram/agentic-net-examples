using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file with added page numbers
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Counter for page numbers (starting at 1)
                int pageNumber = 1;

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Define position and size for the text shape
                    double pinX = 1.0;   // Horizontal position
                    double pinY = 1.0;   // Vertical position
                    double width = 2.0;  // Width of the text box
                    double height = 0.5; // Height of the text box

                    // Create the label using the current page index
                    string label = pageNumber.ToString();

                    // Add a text shape to the current page
                    Shape textShape = page.AddText(pinX, pinY, width, height, label);

                    // (Optional) Additional formatting can be applied to textShape here

                    pageNumber++;
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}