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
            // Load the source Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Ensure there are at least two shapes to copy between
            if (page.Shapes.Count < 2)
            {
                Console.Error.WriteLine("The page does not contain enough shapes to perform copy.");
                return;
            }

            // Retrieve source and target shapes (first and second shapes on the page)
            Shape sourceShape = page.Shapes[0];
            Shape targetShape = page.Shapes[1];

            // Copy each custom property from source to target
            foreach (Prop srcProp in sourceShape.Props)
            {
                // Create a new property and copy all relevant fields
                Prop newProp = new Prop();
                newProp.Name = srcProp.Name;
                newProp.Label.Value = srcProp.Label.Value;
                newProp.Prompt.Value = srcProp.Prompt.Value;
                newProp.Type.Value = srcProp.Type.Value;
                newProp.Value.Val = srcProp.Value.Val;

                // Add the copied property to the target shape
                targetShape.Props.Add(newProp);
            }

            // Verify that all properties were copied correctly
            foreach (Prop srcProp in sourceShape.Props)
            {
                bool found = false;
                foreach (Prop tgtProp in targetShape.Props)
                {
                    if (tgtProp.Name == srcProp.Name)
                    {
                        if (tgtProp.Value.Val != srcProp.Value.Val)
                        {
                            throw new Exception($"Value mismatch for property '{srcProp.Name}'. Source: '{srcProp.Value.Val}', Target: '{tgtProp.Value.Val}'.");
                        }
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    throw new Exception($"Target shape is missing property '{srcProp.Name}'.");
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Custom properties copied and verified successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}