using System;
using System.Text;

namespace SupportTicketApp.Services;

public static class CsvLine
{
    public static List<string> Split(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');   // "" inside quotes = one real quote
                    i++;
                }
                else if (c == '"')
                {
                    inQuotes = false;      // closing quote
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;           // opening quote
            }
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString());
        return fields;
    }

    // Wraps a field in quotes if it contains a comma, quote or line break.
    // Any quote inside the field is doubled.
    public static string Escape(string field)
    {
        if (field.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
            return field;

        return "\"" + field.Replace("\"", "\"\"") + "\"";
    }
}
