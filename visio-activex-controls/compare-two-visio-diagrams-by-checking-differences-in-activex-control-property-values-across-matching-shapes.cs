using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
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
            // Load both diagrams
            Diagram diagram1 = new Diagram(inputPath);
            Diagram diagram2 = new Diagram(secondPath);

            // Iterate through pages (by index)
            int pageCount = Math.Min(diagram1.Pages.Count, diagram2.Pages.Count);
            for (int p = 0; p < pageCount; p++)
            {
                Page page1 = diagram1.Pages[p];
                Page page2 = diagram2.Pages[p];

                // Iterate through shapes on the first page
                for (int i = 0; i < page1.Shapes.Count; i++)
                {
                    Shape shape1 = page1.Shapes[i];

                    // Skip deleted shapes
                    if (shape1.Del == BOOL.True)
                        continue;

                    // Find matching shape on the second diagram by NameU
                    Shape shape2 = null;
                    for (int j = 0; j < page2.Shapes.Count; j++)
                    {
                        Shape candidate = page2.Shapes[j];
                        if (candidate.Del == BOOL.True)
                            continue;
                        if (candidate.NameU == shape1.NameU)
                        {
                            shape2 = candidate;
                            break;
                        }
                    }

                    if (shape2 == null)
                    {
                        Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1} not found in second diagram.");
                        continue;
                    }

                    // Both shapes must have an ActiveX control
                    if (shape1.ActiveXControl == null || shape2.ActiveXControl == null)
                        continue;

                    ActiveXControl ctrl1 = shape1.ActiveXControl;
                    ActiveXControl ctrl2 = shape2.ActiveXControl;

                    // Compare control type
                    if (ctrl1.Type != ctrl2.Type)
                    {
                        Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: Control type differs ( {ctrl1.Type} vs {ctrl2.Type} ).");
                        continue; // Different types – further property comparison not meaningful
                    }

                    // Compare properties based on specific control type
                    switch (ctrl1.Type)
                    {
                        case ControlType.CommandButton:
                            var btn1 = (CommandButtonActiveXControl)ctrl1;
                            var btn2 = (CommandButtonActiveXControl)ctrl2;

                            if (btn1.Caption != btn2.Caption)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: CommandButton Caption differs ( '{btn1.Caption}' vs '{btn2.Caption}' ).");

                            if (btn1.Width != btn2.Width)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: CommandButton Width differs ( {btn1.Width} vs {btn2.Width} ).");

                            if (btn1.Height != btn2.Height)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: CommandButton Height differs ( {btn1.Height} vs {btn2.Height} ).");
                            break;

                        case ControlType.TextBox:
                            var txt1 = (TextBoxActiveXControl)ctrl1;
                            var txt2 = (TextBoxActiveXControl)ctrl2;

                            if (txt1.Text != txt2.Text)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: TextBox Text differs ( '{txt1.Text}' vs '{txt2.Text}' ).");
                            break;

                        case ControlType.Image:
                            var img1 = (ImageActiveXControl)ctrl1;
                            var img2 = (ImageActiveXControl)ctrl2;

                            // Compare picture byte array lengths as a simple proxy for content difference
                            int len1 = img1.Picture?.Length ?? 0;
                            int len2 = img2.Picture?.Length ?? 0;
                            if (len1 != len2)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: Image picture size differs ( {len1} bytes vs {len2} bytes ).");
                            break;

                        case ControlType.CheckBox:
                            var chk1 = (CheckBoxActiveXControl)ctrl1;
                            var chk2 = (CheckBoxActiveXControl)ctrl2;

                            // CheckBoxActiveXControl uses the 'Value' property to indicate checked state (BOOL)
                            if (chk1.Value != chk2.Value)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: CheckBox Value differs ( {chk1.Value} vs {chk2.Value} ).");
                            break;

                        case ControlType.SpinButton:
                            var spn1 = (SpinButtonActiveXControl)ctrl1;
                            var spn2 = (SpinButtonActiveXControl)ctrl2;

                            if (spn1.Position != spn2.Position)
                                Console.WriteLine($"Shape '{shape1.NameU}' on page {p + 1}: SpinButton Position differs ( {spn1.Position} vs {spn2.Position} ).");
                            break;

                        // Add more control types as needed
                        default:
                            // For unsupported types, compare generic properties if any
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}