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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simulated revision identifier (in a real scenario this could be derived from version control or a timestamp)
        int revisionId = 1;

        // Create an in‑memory DataTable to represent the relational database table
        DataTable pageDimensionsTable = new DataTable("PageDimensions");
        pageDimensionsTable.Columns.Add("RevisionId", typeof(int));
        pageDimensionsTable.Columns.Add("PageNumber", typeof(int));
        pageDimensionsTable.Columns.Add("WidthInches", typeof(double));
        pageDimensionsTable.Columns.Add("HeightInches", typeof(double));
        pageDimensionsTable.Columns.Add("CapturedAt", typeof(DateTime));

        try
        {
            // Load the diagram inside a using block as required by the API
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (values are in inches)
                    double width = page.PageSheet.PageProps.PageWidth.Value;
                    double height = page.PageSheet.PageProps.PageHeight.Value;

                    // Create a new DataRow with the captured information
                    DataRow row = pageDimensionsTable.NewRow();
                    row["RevisionId"] = revisionId;
                    // Use the page ID as the page number (PageProps does not have a PageNumber property)
                    row["PageNumber"] = page.ID;
                    row["WidthInches"] = width;
                    row["HeightInches"] = height;
                    row["CapturedAt"] = DateTime.UtcNow;

                    // Add the row to the DataTable (simulating a DB insert)
                    pageDimensionsTable.Rows.Add(row);
                }
            }

            // Output the captured data to the console for verification
            Console.WriteLine("Captured page dimensions:");
            foreach (DataRow dr in pageDimensionsTable.Rows)
            {
                Console.WriteLine($"Revision {dr["RevisionId"]}, Page {dr["PageNumber"]}: {dr["WidthInches"]}in x {dr["HeightInches"]}in (Captured at {dr["CapturedAt"]})");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}