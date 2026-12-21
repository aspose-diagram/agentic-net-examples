using System;
using System.IO;
using System.Data;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prepare an in‑memory table to simulate a database table
        DataTable table = new DataTable("ShapeCustomProperties");
        table.Columns.Add("PageName", typeof(string));
        table.Columns.Add("ShapeID", typeof(long));
        table.Columns.Add("ShapeName", typeof(string));
        table.Columns.Add("PropertyName", typeof(string));
        table.Columns.Add("PropertyLabel", typeof(string));
        table.Columns.Add("PropertyValue", typeof(string));

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Use the page's name (fallback to empty string if null)
                string pageName = page.NameU ?? string.Empty;

                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    long shapeId = shape.ID;
                    string shapeName = shape.NameU ?? string.Empty;

                    // Iterate through custom properties (Props collection)
                    foreach (Prop prop in shape.Props)
                    {
                        // Extract property details
                        string propName = prop.Name ?? string.Empty;
                        string propLabel = prop.Label?.Value ?? string.Empty;
                        string propValue = prop.Value?.Val ?? string.Empty;

                        // Add a row to the simulated database table
                        DataRow row = table.NewRow();
                        row["PageName"] = pageName;
                        row["ShapeID"] = shapeId;
                        row["ShapeName"] = shapeName;
                        row["PropertyName"] = propName;
                        row["PropertyLabel"] = propLabel;
                        row["PropertyValue"] = propValue;
                        table.Rows.Add(row);
                    }
                }
            }

            // ----- Simulated database insertion -----
            // The following commented code demonstrates how you would insert the data into a real database using ADO.NET.
            /*
            using (var connection = new System.Data.SqlClient.SqlConnection("your-connection-string"))
            {
                connection.Open();
                foreach (DataRow row in table.Rows)
                {
                    using (var command = new System.Data.SqlClient.SqlCommand(
                        "INSERT INTO ShapeCustomProperties (PageName, ShapeID, ShapeName, PropertyName, PropertyLabel, PropertyValue) " +
                        "VALUES (@PageName, @ShapeID, @ShapeName, @PropertyName, @PropertyLabel, @PropertyValue)", connection))
                    {
                        command.Parameters.AddWithValue("@PageName", row["PageName"]);
                        command.Parameters.AddWithValue("@ShapeID", row["ShapeID"]);
                        command.Parameters.AddWithValue("@ShapeName", row["ShapeName"]);
                        command.Parameters.AddWithValue("@PropertyName", row["PropertyName"]);
                        command.Parameters.AddWithValue("@PropertyLabel", row["PropertyLabel"]);
                        command.Parameters.AddWithValue("@PropertyValue", row["PropertyValue"]);
                        command.ExecuteNonQuery();
                    }
                }
            }
            */

            // For demonstration, write the extracted data to the console
            Console.WriteLine("Extracted shape custom properties:");
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"Page: {row["PageName"]}, ShapeID: {row["ShapeID"]}, ShapeName: {row["ShapeName"]}, " +
                                  $"Prop: {row["PropertyName"]}, Label: {row["PropertyLabel"]}, Value: {row["PropertyValue"]}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}