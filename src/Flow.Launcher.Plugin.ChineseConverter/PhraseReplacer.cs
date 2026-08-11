using System.IO;
using System.Text;

namespace Flow.Launcher.Plugin.ChineseConverter;

internal sealed class PhraseReplacer
{
    private readonly Node _root = new();

    private PhraseReplacer()
    {
    }

    public static PhraseReplacer Load(string path)
    {
        var replacer = new PhraseReplacer();

        foreach (var line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var columns = line.Split('\t', 2);
            if (columns.Length != 2)
            {
                continue;
            }

            var replacement = columns[1].Split(' ', 2, StringSplitOptions.RemoveEmptyEntries)[0];
            replacer.Add(columns[0], replacement);
        }

        return replacer;
    }

    public string Replace(string text)
    {
        StringBuilder? output = null;

        for (var start = 0; start < text.Length;)
        {
            var node = _root;
            string? longestReplacement = null;
            var longestLength = 0;

            for (var index = start; index < text.Length && node.Children.TryGetValue(text[index], out node); index++)
            {
                if (node.Replacement is not null)
                {
                    longestReplacement = node.Replacement;
                    longestLength = index - start + 1;
                }
            }

            if (longestReplacement is null)
            {
                output?.Append(text[start]);
                start++;
                continue;
            }

            output ??= new StringBuilder(text.Length).Append(text, 0, start);
            output.Append(longestReplacement);
            start += longestLength;
        }

        return output?.ToString() ?? text;
    }

    private void Add(string phrase, string replacement)
    {
        var node = _root;
        foreach (var character in phrase)
        {
            if (!node.Children.TryGetValue(character, out var child))
            {
                child = new Node();
                node.Children.Add(character, child);
            }

            node = child;
        }

        node.Replacement = replacement;
    }

    private sealed class Node
    {
        public Dictionary<char, Node> Children { get; } = [];

        public string? Replacement { get; set; }
    }
}
