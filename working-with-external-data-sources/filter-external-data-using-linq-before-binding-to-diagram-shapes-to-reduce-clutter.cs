using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // Simulate external data source (e.g., a database table)
        // ------------------------------------------------------------
        DataTable externalData = new DataTable();
        externalData.Columns.Add("Id", typeof(int));
        externalData.Columns.Add("Name", typeof(string));
        externalData.Columns.Add("Value", typeof(int));

        // Populate the table with sample rows
        externalData.Rows.Add(1, "Alpha", 30);
        externalData.Rows.Add(2, "Beta", 75);
        externalData.Rows.Add(3, "Gamma", 60);
        externalData.Rows.Add(4, "Delta", 45);
        externalData.Rows.Add(5, "Epsilon", 90);

        // ------------------------------------------------------------
        // Filter the external data using LINQ to keep only rows with Value > 50
        // ------------------------------------------------------------
        List<DataRow> filteredRows = externalData.AsEnumerable()
            .Where(row => row.Field<int>("Value") > 50)
            .ToList();

        // ------------------------------------------------------------
        // Load the Visio diagram, bind filtered data to shapes, and save
        // ------------------------------------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page to work with
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Iterate over shapes and bind data from the filtered rows
                // Limit the iteration to the smaller of shape count and filtered row count
                int shapeCount = page.Shapes.Count;
                int bindCount = Math.Min(shapeCount, filteredRows.Count);

                for (int i = 0; i < bindCount; i++)
                {
                    // Retrieve the shape by its ID
                    long shapeId = page.Shapes[i].ID; // Get the ID of the shape at index i
                    Shape shape = page.Shapes.GetShape(shapeId);

                    // Clear existing text
                    shape.Text.Value.Clear();

                    // Set new text from the filtered data (e.g., Name and Value)
                    string name = filteredRows[i].Field<string>("Name");
                    int value = filteredRows[i].Field<int>("Value");
                    string newText = $"{name}: {value}";

                    // Add the new text to the shape
                    shape.Text.Value.Add(new Txt(newText));
                }

                // Save the modified diagram to the output path
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}