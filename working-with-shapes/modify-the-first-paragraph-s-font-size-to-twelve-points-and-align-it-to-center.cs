using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                bool paragraphModified = false;

                // Iterate through pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape contains at least one paragraph
                        if (shape.Paras != null && shape.Paras.Count > 0)
                        {
                            // Access the first paragraph
                            Para para = shape.Paras[0];

                            // Set horizontal alignment to center
                            // HorzAlignValue.Center is the enum member for center alignment
                            para.HorzAlign.Value = HorzAlignValue.Center;

                            // Set font size of all characters in the shape to 12 points (12/72 inches)
                            if (shape.Chars != null && shape.Chars.Count > 0)
                            {
                                double sizeInInches = 12.0 / 72.0;
                                for (int i = 0; i < shape.Chars.Count; i++)
                                {
                                    shape.Chars[i].Size.Value = sizeInInches;
                                }
                            }

                            paragraphModified = true;
                            break; // Exit shape loop after modifying the first paragraph
                        }
                    }

                    if (paragraphModified)
                        break; // Exit page loop after modification
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}