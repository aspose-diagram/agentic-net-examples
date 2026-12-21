using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect all comment texts from all pages
                var commentBuilder = new System.Text.StringBuilder();

                foreach (Page page in diagram.Pages)
                {
                    // Iterate annotations (comments) on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve the comment text
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        if (!string.IsNullOrEmpty(commentText))
                        {
                            // Append comment with a delimiter
                            commentBuilder.AppendLine(commentText);
                        }
                    }
                }

                // Prepare hidden metadata as a custom property
                string allComments = commentBuilder.ToString().TrimEnd('\r', '\n');

                // Create a custom property to store the comments
                CustomProp hiddenProp = new CustomProp
                {
                    Name = "HiddenComments",
                    PropType = PropType.String
                };
                hiddenProp.CustomValue.ValueString = allComments;

                // Add the custom property to the document properties collection
                diagram.DocumentProps.CustomProps.Add(hiddenProp);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}