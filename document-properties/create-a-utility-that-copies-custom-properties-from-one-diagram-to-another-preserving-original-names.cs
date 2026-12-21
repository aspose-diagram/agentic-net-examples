using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";

        // Verify that source files exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load source diagram (contains custom properties to copy).
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Load target diagram (will receive the copied properties).
                using (Diagram targetDiagram = new Diagram(secondPath))
                {
                    // Iterate over each custom property in the source diagram.
                    for (int i = 0; i < sourceDiagram.DocumentProps.CustomProps.Count; i++)
                    {
                        CustomProp srcProp = sourceDiagram.DocumentProps.CustomProps[i];

                        // Try to find a property with the same name in the target diagram.
                        CustomProp? targetProp = null;
                        for (int j = 0; j < targetDiagram.DocumentProps.CustomProps.Count; j++)
                        {
                            CustomProp existing = targetDiagram.DocumentProps.CustomProps[j];
                            if (string.Equals(existing.Name, srcProp.Name, StringComparison.Ordinal))
                            {
                                targetProp = existing;
                                break;
                            }
                        }

                        if (targetProp != null)
                        {
                            // Property exists – update its value based on type.
                            switch (srcProp.PropType)
                            {
                                case PropType.String:
                                    targetProp.CustomValue.ValueString = srcProp.CustomValue.ValueString;
                                    break;
                                case PropType.Bool:
                                    targetProp.CustomValue.ValueBool = srcProp.CustomValue.ValueBool;
                                    break;
                                case PropType.Date:
                                    targetProp.CustomValue.ValueDate = srcProp.CustomValue.ValueDate;
                                    break;
                                case PropType.Number:
                                    targetProp.CustomValue.ValueNumber = srcProp.CustomValue.ValueNumber;
                                    break;
                            }
                        }
                        else
                        {
                            // Property does not exist – create a new one and copy values.
                            CustomProp newProp = new CustomProp
                            {
                                Name = srcProp.Name,
                                PropType = srcProp.PropType
                            };

                            // Copy the appropriate value based on the property type.
                            switch (srcProp.PropType)
                            {
                                case PropType.String:
                                    newProp.CustomValue.ValueString = srcProp.CustomValue.ValueString;
                                    break;
                                case PropType.Bool:
                                    newProp.CustomValue.ValueBool = srcProp.CustomValue.ValueBool;
                                    break;
                                case PropType.Date:
                                    newProp.CustomValue.ValueDate = srcProp.CustomValue.ValueDate;
                                    break;
                                case PropType.Number:
                                    newProp.CustomValue.ValueNumber = srcProp.CustomValue.ValueNumber;
                                    break;
                            }

                            // Add the new custom property to the target diagram.
                            targetDiagram.DocumentProps.CustomProps.Add(newProp);
                        }
                    }

                    // Save the modified target diagram to the output file.
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}