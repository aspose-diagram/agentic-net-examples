using System;
using System.IO;
using System.Collections.Generic;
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
            // Load the diagram inside a using block (required)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Desired preset theme to apply
                PresetThemeValue desiredTheme = PresetThemeValue.Bubble;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Determine whether the shape already has the desired theme recorded
                        bool themeMatches = false;
                        if (shape.Props != null)
                        {
                            foreach (Prop prop in shape.Props)
                            {
                                // Look for a custom property named "AppliedTheme"
                                if (prop.Name != null && prop.Name.Equals("AppliedTheme", StringComparison.OrdinalIgnoreCase))
                                {
                                    // Compare stored theme name with the desired theme
                                    if (prop.Value != null && prop.Value.Val != null && prop.Value.Val.Equals(desiredTheme.ToString(), StringComparison.OrdinalIgnoreCase))
                                    {
                                        themeMatches = true;
                                    }
                                    break;
                                }
                            }
                        }

                        // Apply the preset theme only if it does not match the desired one
                        if (!themeMatches)
                        {
                            // Apply the preset theme to the shape (write‑only property)
                            shape.PresetTheme = desiredTheme;

                            // Remove any existing "AppliedTheme" custom property
                            if (shape.Props != null)
                            {
                                List<Prop> toRemove = new List<Prop>();
                                foreach (Prop prop in shape.Props)
                                {
                                    if (prop.Name != null && prop.Name.Equals("AppliedTheme", StringComparison.OrdinalIgnoreCase))
                                    {
                                        toRemove.Add(prop);
                                    }
                                }
                                foreach (Prop prop in toRemove)
                                {
                                    shape.Props.Remove(prop);
                                }
                            }

                            // Add a new custom property recording the applied theme
                            Prop themeProp = new Prop();
                            themeProp.Name = "AppliedTheme";
                            themeProp.Label.Value = "AppliedTheme";
                            themeProp.Value.Val = desiredTheme.ToString();
                            shape.Props.Add(themeProp);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}