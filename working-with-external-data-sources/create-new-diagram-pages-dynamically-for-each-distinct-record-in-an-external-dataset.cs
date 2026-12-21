using System;
using System.IO;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio template and output file paths
        string inputPath = "template.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simulate external dataset using an in‑memory DataTable
        DataTable dataTable = new DataTable();
        dataTable.Columns.Add("Category", typeof(string));
        dataTable.Rows.Add("Finance");
        dataTable.Rows.Add("HR");
        dataTable.Rows.Add("IT");
        dataTable.Rows.Add("Finance"); // duplicate to test distinct handling

        // Extract distinct records from the dataset
        List<string> distinctCategories = dataTable.AsEnumerable()
                                                   .Select(row => row.Field<string>("Category"))
                                                   .Distinct()
                                                   .ToList();

        try
        {
            // Load the template diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Determine the current maximum page ID to assign unique IDs
                int maxPageId = 0;
                foreach (Page existingPage in diagram.Pages)
                {
                    if (existingPage.ID > maxPageId)
                        maxPageId = existingPage.ID;
                }

                // Create a new page for each distinct record
                foreach (string category in distinctCategories)
                {
                    // Increment page ID for the new page
                    maxPageId++;

                    // Initialize a new page and set its properties
                    Page newPage = new Page();
                    newPage.ID = maxPageId;
                    newPage.Name = $"Page_{category}";
                    // Add the page to the diagram
                    diagram.Pages.Add(newPage);

                    // Add a text shape to the new page displaying the category name
                    // Parameters: pinX, pinY, width, height, text
                    Shape textShape = newPage.AddText(1.0, 1.0, 5.0, 1.0, $"Category: {category}");
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}