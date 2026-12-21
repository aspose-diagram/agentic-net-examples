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

        // Create a DataTable to simulate a relational database table for comments
        DataTable commentsTable = new DataTable("ShapeComments");
        commentsTable.Columns.Add("PageIndex", typeof(int));
        commentsTable.Columns.Add("ShapeID", typeof(long));
        commentsTable.Columns.Add("ShapeNameU", typeof(string));
        commentsTable.Columns.Add("CommentText", typeof(string));

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
            {
                Page page = diagram.Pages[pageIdx];

                // Access page-level annotations (comments)
                foreach (Annotation ann in page.PageSheet.Annotations)
                {
                    // Retrieve the shape associated with the annotation using its ShapeID
                    Shape shape = null;
                    try
                    {
                        shape = page.Shapes.GetShape((long)ann.ShapeID);
                    }
                    catch
                    {
                        // If the shape cannot be found, skip this annotation
                        continue;
                    }

                    // Extract comment text; handle possible nulls
                    string commentText = ann.Comment?.Value ?? string.Empty;

                    // Extract shape identifier (using Shape.ID and NameU)
                    long shapeId = shape.ID;
                    string shapeNameU = shape.NameU ?? string.Empty;

                    // Add a row to the simulated database table
                    DataRow row = commentsTable.NewRow();
                    row["PageIndex"] = pageIdx;
                    row["ShapeID"] = shapeId;
                    row["ShapeNameU"] = shapeNameU;
                    row["CommentText"] = commentText;
                    commentsTable.Rows.Add(row);
                }
            }

            // Simulated database insertion: In a real scenario, replace the following block
            // with ADO.NET code that inserts rows into an actual relational database.
            Console.WriteLine("Extracted shape comments:");
            foreach (DataRow row in commentsTable.Rows)
            {
                Console.WriteLine($"Page {row["PageIndex"]}, ShapeID {row["ShapeID"]}, NameU '{row["ShapeNameU"]}', Comment: {row["CommentText"]}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose.Diagram errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}