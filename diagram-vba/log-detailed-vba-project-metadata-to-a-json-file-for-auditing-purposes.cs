using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Vba;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing VBA project
        string inputPath = "input.vsdx";
        // Output JSON file for audit report
        string outputPath = "output.json";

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

            // -------------------- Gather built‑in document properties --------------------
            var docProps = diagram.DocumentProps;
            var documentProperties = new
            {
                Title = docProps.Title,
                Creator = docProps.Creator,
                TimeCreated = docProps.TimeCreated,
                TimeEdited = docProps.TimeEdited,
                TimePrinted = docProps.TimePrinted,
                TimeSaved = docProps.TimeSaved,
                BuildNumberCreated = docProps.BuildNumberCreated,
                BuildNumberEdited = docProps.BuildNumberEdited
            };

            // -------------------- Helper to extract custom property values --------------------
            object GetCustomPropValue(CustomProp prop)
            {
                switch (prop.PropType)
                {
                    case PropType.String:
                        return prop.CustomValue.ValueString;
                    case PropType.Bool:
                        return prop.CustomValue.ValueBool;
                    case PropType.Date:
                        return prop.CustomValue.ValueDate;
                    case PropType.Number:
                        return prop.CustomValue.ValueNumber;
                    default:
                        return null;
                }
            }

            // -------------------- Gather custom document properties --------------------
            var customProperties = new List<object>();
            foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
            {
                customProperties.Add(new
                {
                    Name = prop.Name,
                    Type = prop.PropType.ToString(),
                    Value = GetCustomPropValue(prop)
                });
            }

            // -------------------- Helper to count substring occurrences --------------------
            int CountOccurrences(string source, string substring)
            {
                if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(substring))
                    return 0;

                int count = 0;
                int index = 0;
                while ((index = source.IndexOf(substring, index, StringComparison.OrdinalIgnoreCase)) != -1)
                {
                    count++;
                    index += substring.Length;
                }
                return count;
            }

            // -------------------- Gather VBA project metadata --------------------
            var vbaProject = diagram.VbaProject;
            var vbaModules = new List<object>();
            foreach (VbaModule module in vbaProject.Modules)
            {
                string codes = module.Codes ?? string.Empty;
                int subCount = CountOccurrences(codes, "Sub ");
                int endSubCount = CountOccurrences(codes, "End Sub");
                bool containsProcedure = codes.IndexOf("Sub ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         codes.IndexOf("Function ", StringComparison.OrdinalIgnoreCase) >= 0;
                bool syntaxValid = subCount == endSubCount && containsProcedure;

                vbaModules.Add(new
                {
                    Name = module.Name,
                    Codes = codes,
                    SyntaxValid = syntaxValid,
                    SubCount = subCount,
                    EndSubCount = endSubCount
                });
            }

            // -------------------- Assemble the audit object --------------------
            var auditReport = new
            {
                DiagramVersion = diagram.Version,
                DocumentProperties = documentProperties,
                CustomProperties = customProperties,
                VbaProject = new
                {
                    Name = vbaProject.Name,
                    IsSigned = vbaProject.IsSigned,
                    IsProtected = vbaProject.IsProtected,
                    Modules = vbaModules,
                    // Signer details are not exposed by the API
                }
            };

            // -------------------- Serialize to JSON with indentation --------------------
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(auditReport, jsonOptions);

            // -------------------- Write JSON to output file --------------------
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}