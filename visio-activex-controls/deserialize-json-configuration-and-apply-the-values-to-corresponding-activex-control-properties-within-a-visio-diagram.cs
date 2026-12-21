using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    // Represents a single control configuration entry from the JSON file.
    private class ConfigItem
    {
        public long ShapeId { get; set; }
        public string ControlType { get; set; }
        public string Caption { get; set; }
        public string Text { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }
        public int? Position { get; set; } // For SpinButtonActiveXControl
    }

    static void Main(string[] args)
    {
        // Input Visio diagram, JSON configuration, and output diagram paths.
        string inputPath = "input.vsdx";
        string jsonPath = "config.json";
        string outputPath = "output.vsdx";

        // Verify that required input files exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {jsonPath}");
            return;
        }

        // Deserialize JSON configuration into a list of ConfigItem objects.
        List<ConfigItem> configItems;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            configItems = JsonSerializer.Deserialize<List<ConfigItem>>(jsonContent);
            if (configItems == null)
            {
                Console.Error.WriteLine("Failed to deserialize JSON configuration.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading or parsing JSON file: {ex.Message}");
            return;
        }

        // Load the Visio diagram and apply the configuration.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each configuration entry.
                foreach (ConfigItem item in configItems)
                {
                    // Locate the shape by its ID across all pages.
                    Shape shape = null;
                    foreach (Page page in diagram.Pages)
                    {
                        try
                        {
                            shape = page.Shapes.GetShape(item.ShapeId);
                            if (shape != null)
                                break;
                        }
                        catch
                        {
                            // Shape not found on this page; continue searching.
                        }
                    }

                    if (shape == null)
                    {
                        Console.Error.WriteLine($"Shape with ID {item.ShapeId} not found.");
                        continue;
                    }

                    // Ensure the shape contains an ActiveX control.
                    if (shape.ActiveXControl == null)
                    {
                        Console.Error.WriteLine($"Shape ID {item.ShapeId} does not contain an ActiveX control.");
                        continue;
                    }

                    // Apply properties based on the control type.
                    // Prefer the explicit ControlType from JSON; fallback to the shape's actual type.
                    string typeKey = item.ControlType ?? shape.ActiveXControl.Type.ToString();

                    switch (typeKey.Trim().ToLowerInvariant())
                    {
                        case "commandbutton":
                            var cmdBtn = shape.ActiveXControl as CommandButtonActiveXControl;
                            if (cmdBtn != null)
                            {
                                if (!string.IsNullOrEmpty(item.Caption))
                                    cmdBtn.Caption = item.Caption;
                                if (item.Width.HasValue)
                                    cmdBtn.Width = item.Width.Value;
                                if (item.Height.HasValue)
                                    cmdBtn.Height = item.Height.Value;
                            }
                            break;

                        case "textbox":
                            var txtBox = shape.ActiveXControl as TextBoxActiveXControl;
                            if (txtBox != null)
                            {
                                if (!string.IsNullOrEmpty(item.Text))
                                    txtBox.Text = item.Text;
                                if (item.Width.HasValue)
                                    txtBox.Width = item.Width.Value;
                                if (item.Height.HasValue)
                                    txtBox.Height = item.Height.Value;
                            }
                            break;

                        case "spinbutton":
                            var spinBtn = shape.ActiveXControl as SpinButtonActiveXControl;
                            if (spinBtn != null)
                            {
                                if (item.Position.HasValue)
                                    spinBtn.Position = item.Position.Value;
                                if (item.Width.HasValue)
                                    spinBtn.Width = item.Width.Value;
                                if (item.Height.HasValue)
                                    spinBtn.Height = item.Height.Value;
                            }
                            break;

                        case "checkbox":
                            var chkBox = shape.ActiveXControl as CheckBoxActiveXControl;
                            if (chkBox != null)
                            {
                                if (!string.IsNullOrEmpty(item.Caption))
                                    chkBox.Caption = item.Caption;
                                if (item.Width.HasValue)
                                    chkBox.Width = item.Width.Value;
                                if (item.Height.HasValue)
                                    chkBox.Height = item.Height.Value;
                            }
                            break;

                        // Add handling for other control types as needed.
                        default:
                            Console.Error.WriteLine($"Unsupported or unknown control type '{typeKey}' for shape ID {item.ShapeId}.");
                            break;
                    }
                }

                // Save the modified diagram to the output path.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}