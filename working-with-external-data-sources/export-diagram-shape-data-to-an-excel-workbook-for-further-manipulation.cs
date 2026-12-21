using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path (Excel can open CSV)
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
                // Prepare a StreamWriter for CSV output
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Write CSV header
                    writer.WriteLine("PageIndex,ShapeID,NameU,Type,Text,Data1,Data2,Data3");

                    // Manual page index counter because Page has no Index property
                    int pageIndex = 0;

                    // Iterate through pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through shapes on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Retrieve shape properties safely
                            long shapeId = shape.ID;
                            string nameU = shape.NameU ?? string.Empty;
                            string type = shape.Type.ToString();

                            // Get plain text from the shape
                            string text = shape.Text != null ? shape.Text.Value.Text : string.Empty;

                            string data1 = shape.Data1 ?? string.Empty;
                            string data2 = shape.Data2 ?? string.Empty;
                            string data3 = shape.Data3 ?? string.Empty;

                            // Escape commas and double quotes in CSV fields
                            string Escape(string s) => $"\"{s.Replace("\"", "\"\"")}\"";

                            // Write a CSV line for the current shape
                            writer.WriteLine($"{pageIndex},{shapeId},{Escape(nameU)},{type},{Escape(text)},{Escape(data1)},{Escape(data2)},{Escape(data3)}");
                        }

                        pageIndex++;
                    }
                }
            }

            Console.WriteLine($"Shape data exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}