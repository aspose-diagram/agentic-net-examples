using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Determine whether the shape has a custom property with value "Review"
                        bool isReview = false;
                        if (shape.Props != null)
                        {
                            foreach (Prop prop in shape.Props)
                            {
                                if (prop.Value != null && prop.Value.Val == "Review")
                                {
                                    isReview = true;
                                    break;
                                }
                            }
                        }

                        // Skip shapes that are not tagged as "Review"
                        if (!isReview)
                            continue;

                        // Replace occurrences of "Confidential" with "Public" in the shape's text runs
                        if (shape.Text != null && shape.Text.Value != null)
                        {
                            foreach (FormatTxt fmt in shape.Text.Value)
                            {
                                Txt txt = fmt as Txt;
                                if (txt != null && txt.Text != null && txt.Text.Contains("Confidential"))
                                {
                                    txt.Text = txt.Text.Replace("Confidential", "Public");
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}