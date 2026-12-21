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
                // Locate the built‑in style sheet named "Emphasis"
                StyleSheet? emphasisStyle = null;
                foreach (StyleSheet ss in diagram.StyleSheets)
                {
                    if (ss.Name != null && ss.Name.Equals("Emphasis", StringComparison.OrdinalIgnoreCase))
                    {
                        emphasisStyle = ss;
                        break;
                    }
                }

                if (emphasisStyle == null)
                {
                    Console.Error.WriteLine("Emphasis style sheet not found in the diagram.");
                    return;
                }

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Determine if the shape contains any bullet paragraphs
                        bool hasBullet = false;
                        for (int i = 0; i < shape.Paras.Count; i++)
                        {
                            var para = shape.Paras[i];
                            if (para.Bullet != null && para.Bullet.Value != BulletValue.None)
                            {
                                hasBullet = true;
                                break;
                            }
                        }

                        // Apply the Emphasis style to shapes that have bullet lists
                        if (hasBullet)
                        {
                            shape.TextStyle = emphasisStyle;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}