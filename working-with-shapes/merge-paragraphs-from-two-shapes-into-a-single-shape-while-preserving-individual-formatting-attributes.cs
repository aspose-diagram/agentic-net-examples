using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output diagram file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram (will hold the merged shape)
            Diagram diagram1 = new Diagram(inputPath);
            // Load the second diagram (source of additional paragraphs)
            Diagram diagram2 = new Diagram(secondPath);

            // Assume we work with the first page of each diagram
            Page page1 = diagram1.Pages[0];
            Page page2 = diagram2.Pages[0];

            // Retrieve the first shape from each page as the source shapes
            // Adjust indices as needed for your specific diagrams
            Shape shape1 = page1.Shapes[0];
            Shape shape2 = page2.Shapes[0];

            // Merge paragraphs from shape2 into shape1 while preserving formatting
            for (int i = 0; i < shape2.Paras.Count; i++)
            {
                // Get the paragraph from the second shape
                var para = shape2.Paras[i];
                // Add the paragraph to the first shape's paragraph collection
                shape1.Paras.Add(para);
            }

            // Save the modified diagram to the output file
            diagram1.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}