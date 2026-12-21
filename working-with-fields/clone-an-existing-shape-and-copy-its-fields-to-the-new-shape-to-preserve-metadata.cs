using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape to clone
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page sourcePage = diagram.Pages[0];
                if (sourcePage.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes to clone.");
                    return;
                }

                // Get the first shape as the source shape to clone
                Shape sourceShape = sourcePage.Shapes[0];

                // Create a new shape instance and copy the source shape's data
                Shape clonedShape = new Shape();
                clonedShape.Copy(sourceShape);

                // Copy all text fields from the source shape to the cloned shape
                foreach (Field srcField in sourceShape.Fields)
                {
                    Field newField = new Field();
                    // Copy field value
                    newField.Value.Val = srcField.Value.Val;
                    // Copy field type
                    newField.Type.Value = srcField.Type.Value;
                    // Copy calendar (if any)
                    newField.Calendar.Value = srcField.Calendar.Value;
                    clonedShape.Fields.Add(newField);
                }

                // Copy all custom properties (Props) from the source shape to the cloned shape
                if (sourceShape.Props != null)
                {
                    foreach (Prop srcProp in sourceShape.Props)
                    {
                        Prop newProp = new Prop();
                        newProp.Name = srcProp.Name;
                        // Copy property value
                        newProp.Value.Val = srcProp.Value.Val;
                        // Copy label and prompt
                        newProp.Label.Value = srcProp.Label.Value;
                        newProp.Prompt.Value = srcProp.Prompt.Value;
                        // Copy property type
                        newProp.Type.Value = srcProp.Type.Value;
                        clonedShape.Props.Add(newProp);
                    }
                }

                // Add the cloned shape to the same page (or you could choose another page)
                sourcePage.Shapes.Add(clonedShape);

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Shape cloned and metadata copied successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}