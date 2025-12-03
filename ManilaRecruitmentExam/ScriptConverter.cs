using System.Text;
using System.Text.RegularExpressions;

namespace ManilaRecruitmentExam;

public static class ScriptConverter
{
    private static readonly Dictionary<string, string> TypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "string", "string" },
        { "int", "number" },
        { "long", "number" },
        { "decimal", "number" },
        { "float", "number" },
        { "double", "number" },
        { "bool", "boolean" },
        { "boolean", "boolean" }
    };

    private static readonly Regex ClassRegex = new Regex(@"public\s+class\s+(?<className>\w+)");
    private static readonly Regex PropertyRegex = new Regex(@"public\s+(?<type>[\w<>]+)(?<nullable>\??)\s+(?<name>\w+)\s+\{\s*get;\s*set;\s*\}");


    /// <summary>
    /// Converts a multi-class C# definition string to corresponding TypeScript interfaces.
    /// </summary>
    /// <param name="csharpDefinition">The C# class definition string.</param>
    /// <returns>The concatenated TypeScript interface definitions.</returns>
    public static string Convert(string csharpDefinition)
    {
        var tsOutput = new StringBuilder();
        string[] lines = csharpDefinition.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        string currentClassName = null;
        var currentInterface = new StringBuilder();

        foreach (string line in lines)
        {
            string trimmedLine = line.Trim();
            if (ClassRegex.IsMatch(trimmedLine))
            {
                if (currentClassName != null)
                {
                    currentInterface.AppendLine("}");
                    tsOutput.AppendLine(currentInterface.ToString());
                    tsOutput.AppendLine();
                }
                Match classMatch = ClassRegex.Match(trimmedLine);
                currentClassName = classMatch.Groups["className"].Value;
                currentInterface.Clear();
                currentInterface.AppendLine($"export interface {currentClassName} {{");
            }
            else if (PropertyRegex.IsMatch(trimmedLine))
            {
                Match propMatch = PropertyRegex.Match(trimmedLine);
                string csharpType = propMatch.Groups["type"].Value;
                string csharpName = propMatch.Groups["name"].Value;
                string nullableMarker = propMatch.Groups["nullable"].Value;

                string tsType = MapType(csharpType);
                string tsName = ToCamelCase(csharpName);
                string optionalMarker = nullableMarker == "?" ? "?" : "";
                currentInterface.AppendLine($"  {tsName}{optionalMarker}: {tsType};");
            }
        }

        if (currentClassName != null)
        {
            currentInterface.AppendLine("}");
            tsOutput.AppendLine(currentInterface.ToString());
        }

        return tsOutput.ToString().TrimEnd();
    }

    /// <summary>
    /// Converts a C# type string (including List<T> and T) to its TypeScript counterpart (T[] and type).
    /// </summary>
    private static string MapType(string csharpType)
    {
        if (csharpType.StartsWith("List<", StringComparison.OrdinalIgnoreCase) && csharpType.EndsWith(">"))
        {
            string innerType = csharpType.Substring(5, csharpType.Length - 6).Trim();
            string mappedInnerType = MapType(innerType);

            return $"{mappedInnerType}[]";
        }

        if (TypeMap.TryGetValue(csharpType, out string tsType))
        {
            return tsType;
        }

        return csharpType;
    }

    /// <summary>
    /// Converts a C# PascalCase name to a TypeScript camelCase name.
    /// </summary>
    private static string ToCamelCase(string pascalCase)
    {
        if (string.IsNullOrEmpty(pascalCase))
        {
            return pascalCase;
        }
        return char.ToLowerInvariant(pascalCase[0]) + pascalCase.Substring(1);
    }
}
