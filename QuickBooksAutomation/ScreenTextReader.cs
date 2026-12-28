using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Tesseract;

public class ScreenTextReader
{
    public string RecognizedText { get; private set; } = string.Empty;
    public List<Point> MatchPositions { get; } = new();

    public void ReadText(Rectangle bounds, string targetName)
    {
        using Bitmap screenshot = new Bitmap(bounds.Width, bounds.Height);
        using (Graphics graphics = Graphics.FromImage(screenshot))
        {
            graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
        }

        ReadText(screenshot, bounds.Location, targetName);
    }

    internal void ReadText(Bitmap screenshot, Point screenOrigin, string targetName)
    {
        MatchPositions.Clear();
        // Bundled assemblies have no file location. Resolve the native OCR folder from the executable.
        TesseractEnviornment.CustomSearchPath = AppContext.BaseDirectory;
        using var engine = new TesseractEngine(
            Path.Combine(AppContext.BaseDirectory, "tessdata"), "eng", EngineMode.LstmOnly);
        using var image = PixConverter.ToPix(screenshot);
        using var page = engine.Process(image, PageSegMode.SingleBlock);
        RecognizedText = page.GetText().Trim();

        if (string.IsNullOrWhiteSpace(targetName) || RecognizedText.Length == 0)
            return;

        var matcher = new NameMatcher(targetName);
        using var words = page.GetIterator();
        words.Begin();
        do
        {
            if (words.IsAtBeginningOf(PageIteratorLevel.TextLine))
                matcher.FinishLine(screenOrigin, MatchPositions);

            string? word = words.GetText(PageIteratorLevel.Word);
            if (string.IsNullOrWhiteSpace(word) ||
                !words.TryGetBoundingBox(PageIteratorLevel.Word, out var box))
            {
                matcher.FinishLine(screenOrigin, MatchPositions);
                continue;
            }

            matcher.AddWord(word, new Rectangle(box.X1, box.Y1, box.Width, box.Height));
        } while (words.Next(PageIteratorLevel.Word));

        matcher.FinishLine(screenOrigin, MatchPositions);
    }
}

// Match a whole OCR row at a time so a trailing initial is known before accepting a name.
internal sealed class NameMatcher
{
    private readonly Regex pattern;
    private readonly string initial;
    private readonly StringBuilder line = new();
    private readonly List<(int Start, Rectangle Bounds)> words = new();

    public NameMatcher(string targetName)
    {
        string name = Regex.Replace(Normalize(targetName), @"\s*-\s*", "-");
        name = Regex.Replace(name, @"\s*,\s*", ", ");

        // Keep the copied order. A comma separates the surname and given name.
        // Without a comma, keep supporting space-separated names in the same order.
        var parts = Regex.Match(name, @"^(?<last>[^,]+), (?<first>[^,]+?)(?:\s+(?<initial>\p{L})\.?)?$");
        if (!parts.Success)
            parts = Regex.Match(name, @"^(?<last>[^\s,]+)\s+(?<first>[^,]+?)(?:\s+(?<initial>\p{L})\.?)?$");

        initial = parts.Groups["initial"].Value;
        string body = parts.Success
            ? Literal(parts.Groups["last"].Value) + @"(?:\s*,\s*|\s+)" + Literal(parts.Groups["first"].Value)
            : Literal(name);

        // Don't match only half of a hyphenated name when OCR splits off the dash.
        pattern = new Regex(@"(?<!\S)(?<!-\s)" + body + @"(?=\s|$)(?!\s+-)" +
            @"(?:\s+(?<initial>\p{L})\.?(?=\s|$))?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static string Normalize(string text) =>
        Regex.Replace(text.Trim().Normalize(), @"[‐‑‒–—−]", "-");

    private static string Literal(string text) =>
        string.Join(@"\s+", Regex.Split(text, @"\s+").Select(part =>
            string.Join(@"\s*-\s*", part.Split('-').Select(Regex.Escape))));

    public void AddWord(string text, Rectangle bounds)
    {
        if (line.Length > 0)
            line.Append(' ');
        words.Add((line.Length, bounds));
        line.Append(Normalize(text));
    }

    public void FinishLine(Point origin, List<Point> positions)
    {
        if (words.Count == 0)
            return;

        foreach (Match match in pattern.Matches(line.ToString()))
        {
            string found = match.Groups["initial"].Value;
            if (initial.Length != 0 && found.Length != 0 &&
                !initial.Equals(found, StringComparison.OrdinalIgnoreCase))
                continue;

            // Use the original word boxes, even when OCR split the punctuation.
            Rectangle bounds = words.Where(w => w.Start >= match.Index && w.Start < match.Index + match.Length)
                .Select(w => w.Bounds).Aggregate(Rectangle.Union);
            positions.Add(new Point(origin.X + bounds.Left + bounds.Width / 2,
                                    origin.Y + bounds.Top + bounds.Height / 2));
        }

        line.Clear();
        words.Clear();
    }
}
