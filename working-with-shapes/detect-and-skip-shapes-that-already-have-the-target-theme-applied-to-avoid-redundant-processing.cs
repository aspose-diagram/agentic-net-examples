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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the target preset theme
            PresetThemeValue targetTheme = PresetThemeValue.Bubble;
            string targetThemeName = "Bubble";

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    bool alreadyHasTheme = false;

                    // Check custom property "AppliedTheme" to determine if the theme was already applied
                    foreach (Prop prop in shape.Props)
                    {
                        if (prop.Name == "AppliedTheme")
                        {
                            // The value is stored in prop.Value.Val
                            if (prop.Value != null && prop.Value.Val == targetThemeName)
                            {
                                alreadyHasTheme = true;
                                break;
                            }
                        }
                    }

                    // If the shape already has the target theme, skip processing
                    if (alreadyHasTheme)
                        continue;

                    // Apply the preset theme to the shape
                    shape.PresetTheme = targetTheme;

                    // Add or update the custom property to mark the theme as applied
                    Prop themeProp = null;
                    foreach (Prop p in shape.Props)
                    {
                        if (p.Name == "AppliedTheme")
                        {
                            themeProp = p;
                            break;
                        }
                    }

                    if (themeProp == null)
                    {
                        // Create a new custom property
                        themeProp = new Prop();
                        themeProp.Name = "AppliedTheme";
                        themeProp.Label.Value = "Applied Theme";
                        themeProp.Prompt.Value = "";
                        themeProp.Type.Value = TypePropValue.String;
                        themeProp.Value.Val = targetThemeName;
                        shape.Props.Add(themeProp);
                    }
                    else
                    {
                        // Update existing property value
                        themeProp.Value.Val = targetThemeName;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}