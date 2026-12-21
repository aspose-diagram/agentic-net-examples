using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Write CSV header
                    writer.WriteLine("PageNumber,ShapeID,ShapeName,ParagraphIndex,Text");

                    int pageNumber = 0;

                    // Iterate through each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        pageNumber++;

                        // Iterate through each shape on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            long shapeId = shape.ID;
                            string shapeName = shape.NameU ?? string.Empty;

                            // Get the full concatenated text of the shape
                            string fullText = shape.Text.Value.ToString();

                            // If there is no text, skip the shape
                            if (string.IsNullOrWhiteSpace(fullText))
                                continue;

                            // Split the text into paragraphs (Visio uses carriage returns)
                            string[] paragraphs = fullText.Split(new[] { "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                            // Write each paragraph as a separate CSV line
                            for (int i = 0; i < paragraphs.Length; i++)
                            {
                                // Escape double quotes for CSV
                                string paragraphText = paragraphs[i].Replace("\"", "\"\"");
                                writer.WriteLine($"{pageNumber},{shapeId},\"{shapeName}\",{i},\"{paragraphText}\"");
                            }
                        }
                    }
                }

                Console.WriteLine($"Paragraph texts exported to CSV: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}