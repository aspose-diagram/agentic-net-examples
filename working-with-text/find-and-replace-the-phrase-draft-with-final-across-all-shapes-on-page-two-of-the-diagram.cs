using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least two pages
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain a second page.");
                    return;
                }

                // Access the second page (index 1)
                Page page = diagram.Pages[1];

                // Iterate over all shapes on the second page
                foreach (Shape shape in page.Shapes)
                {
                    // Iterate over all text fragments within the shape
                    foreach (FormatTxt txt in shape.Text.Value)
                    {
                        Txt tx = txt as Txt;
                        if (tx != null && tx.Text != null && tx.Text.Contains("Draft"))
                        {
                            // Replace 'Draft' with 'Final' in the text fragment
                            tx.Text = tx.Text.Replace("Draft", "Final");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}