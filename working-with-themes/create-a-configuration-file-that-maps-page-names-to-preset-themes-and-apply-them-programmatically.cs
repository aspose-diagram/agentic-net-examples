using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, configuration file, and output file paths.
        string inputPath = "input.vsdx";
        string configPath = "themeConfig.txt";
        string outputPath = "output.vsdx";

        // Verify that the input diagram and configuration files exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Load the theme configuration into a dictionary.
        var themeMap = new Dictionary<string, (PresetThemeValue Theme, PresetThemeVariantValue? Variant)>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var line in File.ReadAllLines(configPath))
            {
                // Skip empty lines and comments.
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue;

                // Expected format: PageName=ThemeName[:VariantName]
                var parts = line.Split(new[] { '=' }, 2);
                if (parts.Length != 2)
                    continue;

                string pageName = parts[0].Trim();
                string themePart = parts[1].Trim();

                // Split theme and optional variant.
                string themeStr = themePart;
                string? variantStr = null;
                if (themePart.Contains(":"))
                {
                    var subParts = themePart.Split(new[] { ':' }, 2);
                    themeStr = subParts[0].Trim();
                    variantStr = subParts[1].Trim();
                }

                // Parse the theme enum.
                if (!Enum.TryParse<PresetThemeValue>(themeStr, true, out var themeEnum))
                    continue;

                // Parse the variant enum if provided.
                PresetThemeVariantValue? variantEnum = null;
                if (!string.IsNullOrEmpty(variantStr))
                {
                    if (Enum.TryParse<PresetThemeVariantValue>(variantStr, true, out var v))
                        variantEnum = v;
                }

                themeMap[pageName] = (themeEnum, variantEnum);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the diagram and apply themes based on the configuration.
        try
        {
            Diagram diagram = new Diagram(inputPath);

            foreach (Page page in diagram.Pages)
            {
                // Check if the current page has a mapping in the configuration.
                if (themeMap.TryGetValue(page.Name, out var themeInfo))
                {
                    // Apply the preset theme.
                    page.PresetTheme = themeInfo.Theme;

                    // Apply the variant if one was specified.
                    if (themeInfo.Variant.HasValue)
                        page.PresetThemeVariant = themeInfo.Variant.Value;
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }
    }
}