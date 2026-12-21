using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output paths for original (unchanged) and cloned diagram
        string outputOriginalPath = "outputOriginal.vsdx";
        string outputClonePath = "outputClone.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the original diagram inside a using block
            using (Diagram originalDiagram = new Diagram(inputPath))
            {
                // Capture original custom properties (name -> value)
                var originalCustomProps = new Dictionary<string, string>();
                foreach (CustomProp prop in originalDiagram.DocumentProps.CustomProps)
                {
                    string value = prop.CustomValue?.ValueString ?? string.Empty;
                    originalCustomProps[prop.Name] = value;
                }

                // Load a separate instance to act as the clone
                using (Diagram clonedDiagram = new Diagram(inputPath))
                {
                    // Add a new custom property to the clone
                    var newProp = new CustomProp
                    {
                        Name = "ClonedProperty",
                        PropType = PropType.String
                    };
                    newProp.CustomValue.ValueString = "CloneValue";
                    clonedDiagram.DocumentProps.CustomProps.Add(newProp);

                    // If there is at least one existing custom property, modify its value in the clone
                    if (clonedDiagram.DocumentProps.CustomProps.Count > 1)
                    {
                        // The first property (index 0) is an existing one
                        CustomProp firstProp = clonedDiagram.DocumentProps.CustomProps[0];
                        firstProp.CustomValue.ValueString = "ModifiedInClone";
                    }

                    // Validate that original diagram's custom properties remain unchanged
                    foreach (CustomProp prop in originalDiagram.DocumentProps.CustomProps)
                    {
                        string expected = originalCustomProps.ContainsKey(prop.Name) ? originalCustomProps[prop.Name] : string.Empty;
                        string actual = prop.CustomValue?.ValueString ?? string.Empty;
                        if (expected != actual)
                        {
                            throw new Exception($"Original diagram custom property '{prop.Name}' was altered. Expected: '{expected}', Actual: '{actual}'.");
                        }
                    }

                    // Validate that the clone reflects the updates
                    bool foundNewProp = false;
                    bool foundModified = false;
                    foreach (CustomProp prop in clonedDiagram.DocumentProps.CustomProps)
                    {
                        if (prop.Name == "ClonedProperty")
                        {
                            if (prop.CustomValue?.ValueString != "CloneValue")
                                throw new Exception("Cloned diagram new custom property does not have expected value.");
                            foundNewProp = true;
                        }
                        else if (originalCustomProps.ContainsKey(prop.Name))
                        {
                            // Existing property – check if it was modified
                            string originalValue = originalCustomProps[prop.Name];
                            string currentValue = prop.CustomValue?.ValueString ?? string.Empty;
                            if (originalValue != currentValue)
                                foundModified = true;
                        }
                    }

                    if (!foundNewProp)
                        throw new Exception("Cloned diagram does not contain the newly added custom property.");

                    // Save both diagrams to verify persistence
                    originalDiagram.Save(outputOriginalPath, SaveFileFormat.Vsdx);
                    clonedDiagram.Save(outputClonePath, SaveFileFormat.Vsdx);
                }
            }

            Console.WriteLine("Validation completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}