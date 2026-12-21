using System;
using System.IO;
using System.Data;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output diagram file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simulate SharePoint list items using an in‑memory DataTable
        DataTable sharePointData = new DataTable();
        sharePointData.Columns.Add("Title", typeof(string));
        sharePointData.Columns.Add("Description", typeof(string));

        // Sample list items – in a real scenario these would come from SharePoint
        sharePointData.Rows.Add("Shape1", "First shape description");
        sharePointData.Rows.Add("Shape2", "Second shape description");

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Use the shape's universal name to match a SharePoint item
                        if (!string.IsNullOrEmpty(shape.NameU))
                        {
                            // Find rows where Title matches the shape name
                            DataRow[] matches = sharePointData.Select($"Title = '{shape.NameU}'");
                            if (matches.Length > 0)
                            {
                                // Clear existing text runs
                                shape.Text.Value.Clear();

                                // Add new description text
                                shape.Text.Value.Add(new Txt(matches[0]["Description"].ToString()));

                                // Optionally store the description in a custom data field
                                shape.Data1 = matches[0]["Description"].ToString();

                                // Refresh shape data so changes are applied
                                shape.RefreshData();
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
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}