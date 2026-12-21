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

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Simulate external database with an in‑memory DataTable
            DataTable tooltipTable = new DataTable();
            tooltipTable.Columns.Add("ShapeName", typeof(string));
            tooltipTable.Columns.Add("Tooltip", typeof(string));

            // Sample data – in a real scenario this would come from a database
            tooltipTable.Rows.Add("Process", "This shape represents a process step.");
            tooltipTable.Rows.Add("Decision", "This shape is a decision point.");
            tooltipTable.Rows.Add("Start", "Entry point of the workflow.");

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Use the shape's NameU as the key to look up tooltip text
                    string shapeName = shape.NameU ?? string.Empty;

                    // Find matching tooltip row
                    DataRow[] rows = tooltipTable.Select($"ShapeName = '{shapeName.Replace("'", "''")}'");
                    if (rows.Length > 0)
                    {
                        string tooltip = rows[0]["Tooltip"]?.ToString() ?? string.Empty;

                        // Ensure Misc and Comment objects are available before setting
                        if (shape.Misc != null && shape.Misc.Comment != null)
                        {
                            shape.Misc.Comment.Value = tooltip;
                        }
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}