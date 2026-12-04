using System.Text;

namespace CreditNotifier.Domain.Rendering
{
    public static class TemplateRenderer
    {
        public static string Render(string template, IReadOnlyDictionary<string, string> values)
        {
            var result = new StringBuilder(template.Length);
            var start = 0;

            while (start < template.Length)
            {
                var open = template.IndexOf('{', start);
                if (open < 0)
                {
                    result.Append(template, start, template.Length - start);
                    break;
                }

                result.Append(template, start, open - start);
                var close = template.IndexOf('}', open + 1);
                if (close < 0)
                    throw new InvalidOperationException("Placeholder is missing '}'.");
                var token = template.Substring(open + 1, close - open - 1);
                if (!values.TryGetValue(token, out var value))
                    throw new InvalidOperationException($"Placeholder {{{token}}} has no value.");
                result.Append(value);
                start = close + 1;
            }

            return result.ToString();
        }
    }
}
