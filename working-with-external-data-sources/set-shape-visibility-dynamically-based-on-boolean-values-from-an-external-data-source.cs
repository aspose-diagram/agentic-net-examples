using System;
using System.IO;
using System.Data;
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

        // Simulated external data source: a DataTable with shape visibility flags
        DataTable visibilityTable = new DataTable();
        visibilityTable.Columns.Add("ShapeName", typeof(string));
        visibilityTable.Columns.Add("IsVisible", typeof(bool));

        // Sample data – in a real scenario this would be loaded from a file or database
        visibilityTable.Rows.Add("Rectangle", true);
        visibilityTable.Rows.Add("Ellipse", false);
        visibilityTable.Rows.Add("Process", true);

        try
        {
            // Load the Visio diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve the shape's universal name for matching
                        string shapeName = shape.NameU ?? string.Empty;

                        // Find matching visibility record
                        bool? isVisible = null;
                        foreach (DataRow row in visibilityTable.Rows)
                        {
                            if (string.Equals(row["ShapeName"] as string, shapeName, StringComparison.OrdinalIgnoreCase))
                            {
                                isVisible = (bool)row["IsVisible"];
                                break;
                            }
                        }

                        // If a visibility setting exists, apply it
                        if (isVisible.HasValue)
                        {
                            if (isVisible.Value)
                            {
                                // Show shape: ensure width and height are non-zero
                                if (shape.XForm.Width.Value == 0) shape.XForm.Width.Value = 1.0;
                                if (shape.XForm.Height.Value == 0) shape.XForm.Height.Value = 1.0;
                            }
                            else
                            {
                                // Hide shape by setting width and height to zero
                                shape.XForm.Width.Value = 0.0;
                                shape.XForm.Height.Value = 0.0;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}