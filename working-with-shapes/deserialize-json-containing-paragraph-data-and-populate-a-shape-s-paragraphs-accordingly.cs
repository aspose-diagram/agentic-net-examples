using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    // Model representing paragraph data in JSON
    private class ParagraphData
    {
        public string HorzAlign { get; set; }
        public double? IndLeft { get; set; }
        public double? IndRight { get; set; }
        public double? IndFirst { get; set; }
        public double? SpBefore { get; set; }
        public double? SpAfter { get; set; }
        public double? SpLine { get; set; }
        public string Bullet { get; set; }
        public string BulletStr { get; set; }
    }

    static void Main(string[] args)
    {
        // Input diagram and JSON files
        string inputPath = "input.vsdx";
        string jsonPath = "paragraphs.json";
        string outputPath = "output.vsdx";

        // Verify input files exist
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

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Deserialize paragraph data from JSON
                string jsonContent = File.ReadAllText(jsonPath);
                List<ParagraphData> paragraphList = JsonSerializer.Deserialize<List<ParagraphData>>(jsonContent);

                if (paragraphList == null || paragraphList.Count == 0)
                {
                    Console.Error.WriteLine("No paragraph data found in JSON.");
                    return;
                }

                // Access the first page and the first shape on that page
                Page page = diagram.ActivePage;
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no shapes to modify.");
                    return;
                }
                Shape shape = page.Shapes[0];

                // Clear existing paragraphs (optional)
                shape.Paras.Clear();

                // Populate shape's paragraphs based on JSON data
                foreach (ParagraphData pdata in paragraphList)
                {
                    // Create a new paragraph
                    Para para = new Para();

                    // Set horizontal alignment if provided
                    if (!string.IsNullOrEmpty(pdata.HorzAlign))
                    {
                        switch (pdata.HorzAlign.Trim().ToLower())
                        {
                            case "left":
                                para.HorzAlign.Value = HorzAlignValue.LeftAlign;
                                break;
                            case "center":
                                // Center alignment enum member
                                para.HorzAlign.Value = HorzAlignValue.Center;
                                break;
                            case "right":
                                para.HorzAlign.Value = HorzAlignValue.RightAlign;
                                break;
                            case "justify":
                                para.HorzAlign.Value = HorzAlignValue.Justify;
                                break;
                            default:
                                // Default to left alignment if unknown
                                para.HorzAlign.Value = HorzAlignValue.LeftAlign;
                                break;
                        }
                    }

                    // Set indentation values if provided
                    if (pdata.IndLeft.HasValue) para.IndLeft.Value = pdata.IndLeft.Value;
                    if (pdata.IndRight.HasValue) para.IndRight.Value = pdata.IndRight.Value;
                    if (pdata.IndFirst.HasValue) para.IndFirst.Value = pdata.IndFirst.Value;

                    // Set spacing values if provided
                    if (pdata.SpBefore.HasValue) para.SpBefore.Value = pdata.SpBefore.Value;
                    if (pdata.SpAfter.HasValue) para.SpAfter.Value = pdata.SpAfter.Value;
                    if (pdata.SpLine.HasValue) para.SpLine.Value = pdata.SpLine.Value;

                    // Set bullet style if provided
                    if (!string.IsNullOrEmpty(pdata.Bullet))
                    {
                        switch (pdata.Bullet.Trim().ToLower())
                        {
                            case "style1":
                                para.Bullet.Value = BulletValue.Style1;
                                break;
                            case "style2":
                                para.Bullet.Value = BulletValue.Style2;
                                break;
                            case "none":
                                para.Bullet.Value = BulletValue.None;
                                break;
                            default:
                                // Default to none if unknown
                                para.Bullet.Value = BulletValue.None;
                                break;
                        }
                    }

                    // Set custom bullet string if provided
                    if (!string.IsNullOrEmpty(pdata.BulletStr))
                    {
                        para.BulletStr.Value = pdata.BulletStr;
                    }

                    // Add the configured paragraph to the shape
                    shape.Paras.Add(para);
                }

                // Refresh shape data to ensure changes are applied
                shape.RefreshData();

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