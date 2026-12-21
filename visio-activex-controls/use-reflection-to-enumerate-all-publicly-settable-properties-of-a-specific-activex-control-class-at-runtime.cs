using System;
using System.IO;
using System.Reflection;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path (required for Aspose.Diagram loading)
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram (Aspose.Diagram operation)
            Diagram diagram = new Diagram(inputPath);

            // Specify the ActiveX control class to inspect
            // Example: CheckBoxActiveXControl – change to any other control class as needed
            Type controlType = typeof(CheckBoxActiveXControl);

            Console.WriteLine($"Publicly settable properties of {controlType.Name}:");

            // Use reflection to find all public instance properties that have a public setter
            PropertyInfo[] properties = controlType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in properties)
            {
                // Consider only properties that can be written to (set accessor is public)
                MethodInfo? setMethod = prop.GetSetMethod();
                if (setMethod != null && setMethod.IsPublic)
                {
                    Console.WriteLine($"- {prop.Name} ({prop.PropertyType.Name})");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during Aspose.Diagram processing or reflection
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}