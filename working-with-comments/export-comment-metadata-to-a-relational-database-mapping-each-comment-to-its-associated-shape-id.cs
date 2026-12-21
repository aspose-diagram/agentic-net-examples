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

        // DataTable to simulate relational database table for comments
        DataTable commentTable = new DataTable("Comments");
        commentTable.Columns.Add("CommentText", typeof(string));
        commentTable.Columns.Add("ShapeID", typeof(int));
        commentTable.Columns.Add("ReviewerID", typeof(int));

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through page-level annotations (comments)
                foreach (Annotation annotation in page.PageSheet.Annotations)
                {
                    // Extract comment text; fallback to empty string if null
                    string commentText = annotation.Comment?.Value ?? string.Empty;

                    // ShapeID is stored as an integer; default to 0 if not set
                    int shapeId = annotation.ShapeID;

                    // ReviewerID may be null; default to 0
                    int reviewerId = annotation.ReviewerID?.Value ?? 0;

                    // Add a row to the simulated database table
                    DataRow row = commentTable.NewRow();
                    row["CommentText"] = commentText;
                    row["ShapeID"] = shapeId;
                    row["ReviewerID"] = reviewerId;
                    commentTable.Rows.Add(row);
                }
            }

            // Output the collected comment metadata to the console
            Console.WriteLine("Exported Comment Metadata:");
            foreach (DataRow row in commentTable.Rows)
            {
                Console.WriteLine($"ShapeID: {row["ShapeID"]}, ReviewerID: {row["ReviewerID"]}, Comment: {row["CommentText"]}");
            }

            // -----------------------------------------------------------------
            // Real database insertion example (commented out):
            // -----------------------------------------------------------------
            // using (var connection = new System.Data.SqlClient.SqlConnection("your-connection-string"))
            // {
            //     connection.Open();
            //     foreach (DataRow row in commentTable.Rows)
            //     {
            //         using (var command = new System.Data.SqlClient.SqlCommand(
            //             "INSERT INTO Comments (CommentText, ShapeID, ReviewerID) VALUES (@text, @shapeId, @reviewerId)", connection))
            //         {
            //             command.Parameters.AddWithValue("@text", row["CommentText"]);
            //             command.Parameters.AddWithValue("@shapeId", row["ShapeID"]);
            //             command.Parameters.AddWithValue("@reviewerId", row["ReviewerID"]);
            //             command.ExecuteNonQuery();
            //         }
            //     }
            // }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}