using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor
{
    /// <summary>
    /// Renders the HTML produced by the Rich Text Editor using native MAUI views,
    /// so images, tables, lists, quotes and links are shown inside a chat bubble.
    /// </summary>
    public class ChatHtmlView : ContentView
    {
        public static readonly BindableProperty HtmlProperty =
            BindableProperty.Create(nameof(Html), typeof(string), typeof(ChatHtmlView), string.Empty);

        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(ChatHtmlView), Colors.Black);

        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create(nameof(FontSize), typeof(double), typeof(ChatHtmlView), 12d);

        private static readonly Regex TokenRegex = new(@"<(/?)([a-zA-Z0-9]+)([^>]*)>|([^<]+)", RegexOptions.Compiled);
        private static readonly Regex ColorRegex = new(@"(?<![-\w])color\s*:\s*([^;""]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex BackgroundRegex = new(@"background(?:-color)?\s*:\s*([^;""]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex FontColorRegex = new(@"color\s*=\s*[""']([^""']+)[""']", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex AlignRegex = new(@"text-align\s*:\s*(left|right|center|justify)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex RgbRegex = new(@"rgba?\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex SpaceRegex = new(@"\s+", RegexOptions.Compiled);
        private static readonly Regex AttrRegex = new(@"([a-zA-Z\-]+)\s*=\s*(?:""([^""]*)""|'([^']*)')", RegexOptions.Compiled);

        private static readonly HashSet<string> VoidTags = new() { "br", "img", "hr", "input", "meta", "link" };
        private static readonly HashSet<string> BlockTags = new() { "p", "div", "h1", "h2", "h3", "h4", "h5", "h6", "ul", "ol", "li", "blockquote", "pre", "table", "hr", "img" };
        private static readonly HashSet<string> SkippedTags = new() { "script", "style", "head" };

        private sealed class Node
        {
            public string Tag { get; set; } = string.Empty;
            public string Attrs { get; set; } = string.Empty;
            public string? Text { get; set; }
            public Node? Parent { get; set; }
            public List<Node> Children { get; } = new();

            public string? Attr(string name)
            {
                foreach (Match m in AttrRegex.Matches(Attrs))
                {
                    if (string.Equals(m.Groups[1].Value, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return WebUtility.HtmlDecode(m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value);
                    }
                }

                return null;
            }
        }

        private sealed class TextStyle
        {
            public bool Bold;
            public bool Italic;
            public bool Underline;
            public bool Strike;
            public bool Code;
            public Color? Color;
            public Color? Background;
            public string? Href;

            public TextStyle Clone() => (TextStyle)MemberwiseClone();
        }

        public string Html
        {
            get => (string)GetValue(HtmlProperty);
            set => SetValue(HtmlProperty, value);
        }

        public Color TextColor
        {
            get => (Color)GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        public double FontSize
        {
            get => (double)GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }

        protected override void OnPropertyChanged(string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == nameof(Html) || propertyName == nameof(TextColor) || propertyName == nameof(FontSize))
            {
                Rebuild();
            }
        }

        private void Rebuild()
        {
            var root = Parse(Html ?? string.Empty);
            var host = new VerticalStackLayout { Spacing = 2 };
            RenderChildren(root, new TextStyle(), host, TextAlignment.Start);
            Content = host;
        }

        private static readonly Regex ListStyleRegex = new(@"list-style(?:-type)?\s*:\s*([a-z\-]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static string GetMarker(Node list, int index)
        {
            var type = ListStyleRegex.Match(list.Attrs) is { Success: true } m ? m.Groups[1].Value.ToLowerInvariant() : (list.Attr("type") ?? string.Empty);
            return type switch
            {
                "lower-alpha" or "lower-latin" or "a" when list.Tag == "ol" => $"{ToAlpha(index, false)}.",
                "upper-alpha" or "upper-latin" or "A" when list.Tag == "ol" => $"{ToAlpha(index, true)}.",
                "lower-roman" or "i" when list.Tag == "ol" => $"{ToRoman(index).ToLowerInvariant()}.",
                "upper-roman" or "I" when list.Tag == "ol" => $"{ToRoman(index)}.",
                "lower-greek" when list.Tag == "ol" => $"{(char)('\u03B1' + ((index - 1) % 24))}.",
                "circle" when list.Tag == "ul" => "\u25E6",
                "square" when list.Tag == "ul" => "\u25AA",
                "disc" when list.Tag == "ul" => "\u2022",
                _ => list.Tag == "ol" ? $"{index}." : "\u2022",
            };
        }

        private static string ToAlpha(int index, bool upper)
        {
            var result = string.Empty;
            while (index > 0)
            {
                index--;
                result = (char)((upper ? 'A' : 'a') + (index % 26)) + result;
                index /= 26;
            }

            return result;
        }

        private static string ToRoman(int number)
        {
            var values = new[] { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            var symbols = new[] { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
            var result = new System.Text.StringBuilder();
            for (var i = 0; i < values.Length; i++)
            {
                while (number >= values[i])
                {
                    result.Append(symbols[i]);
                    number -= values[i];
                }
            }

            return result.ToString();
        }

        private static Node Parse(string html)
        {
            var root = new Node { Tag = "root" };
            var current = root;
            foreach (Match token in TokenRegex.Matches(html))
            {
                if (token.Groups[4].Success)
                {
                    current.Children.Add(new Node { Tag = "#text", Text = WebUtility.HtmlDecode(SpaceRegex.Replace(token.Groups[4].Value, " ")), Parent = current });
                    continue;
                }

                var tag = token.Groups[2].Value.ToLowerInvariant();
                var attrs = token.Groups[3].Value;
                if (token.Groups[1].Value == "/")
                {
                    var ancestor = current;
                    while (ancestor != null && ancestor.Tag != tag)
                    {
                        ancestor = ancestor.Parent;
                    }

                    if (ancestor?.Parent != null)
                    {
                        current = ancestor.Parent;
                    }

                    continue;
                }

                var node = new Node { Tag = tag, Attrs = attrs, Parent = current };
                current.Children.Add(node);
                if (!VoidTags.Contains(tag) && !attrs.TrimEnd().EndsWith('/'))
                {
                    current = node;
                }
            }

            return root;
        }

        private static bool ContainsBlock(Node node)
        {
            return node.Children.Any(c => BlockTags.Contains(c.Tag) || ContainsBlock(c));
        }

        private static string PlainText(Node node)
        {
            return node.Tag == "#text" ? node.Text ?? string.Empty : node.Tag == "br" ? "\n" : string.Concat(node.Children.Select(PlainText));
        }

        private static TextAlignment GetAlignment(Node node, TextAlignment inherited)
        {
            var match = AlignRegex.Match(node.Attrs);
            if (!match.Success)
            {
                return inherited;
            }

            return match.Groups[1].Value.ToLowerInvariant() switch
            {
                "center" => TextAlignment.Center,
                "right" => TextAlignment.End,
                _ => TextAlignment.Start,
            };
        }

        private static TextStyle Apply(Node node, TextStyle style)
        {
            var next = style.Clone();
            switch (node.Tag)
            {
                case "b":
                case "strong":
                case "th":
                case "h1":
                case "h2":
                case "h3":
                case "h4":
                case "h5":
                case "h6":
                    next.Bold = true;
                    break;
                case "i":
                case "em":
                    next.Italic = true;
                    break;
                case "u":
                case "ins":
                    next.Underline = true;
                    break;
                case "s":
                case "strike":
                case "del":
                    next.Strike = true;
                    break;
                case "code":
                    next.Code = true;
                    break;
                case "a":
                    next.Underline = true;
                    next.Color = Microsoft.Maui.Graphics.Color.FromArgb("#2563EB");
                    next.Href = node.Attr("href");
                    break;
            }

            var colorMatch = ColorRegex.Match(node.Attrs);
            if (colorMatch.Success && TryParseColor(colorMatch.Groups[1].Value, out var color))
            {
                next.Color = color;
            }
            else if (node.Tag == "font")
            {
                var fontColor = FontColorRegex.Match(node.Attrs);
                if (fontColor.Success && TryParseColor(fontColor.Groups[1].Value, out color))
                {
                    next.Color = color;
                }
            }

            var backgroundMatch = BackgroundRegex.Match(node.Attrs);
            if (backgroundMatch.Success && TryParseColor(backgroundMatch.Groups[1].Value, out var background))
            {
                next.Background = background;
            }

            return next;
        }

        private void RenderChildren(Node parent, TextStyle style, VerticalStackLayout host, TextAlignment align)
        {
            var run = new List<Span>();
            foreach (var child in parent.Children)
            {
                if (SkippedTags.Contains(child.Tag))
                {
                    continue;
                }

                if (child.Tag == "#text" || child.Tag == "br" || (!BlockTags.Contains(child.Tag) && !ContainsBlock(child)))
                {
                    AppendInline(child, style, run);
                    continue;
                }

                FlushRun(run, host, align);
                if (!BlockTags.Contains(child.Tag))
                {
                    RenderChildren(child, Apply(child, style), host, GetAlignment(child, align));
                    continue;
                }

                RenderBlock(child, style, host, GetAlignment(child, align));
            }

            FlushRun(run, host, align);
        }

        private void AppendInline(Node node, TextStyle style, List<Span> run)
        {
            if (node.Tag == "#text")
            {
                run.Add(CreateSpan(node.Text ?? string.Empty, style));
                return;
            }

            if (node.Tag == "br")
            {
                run.Add(new Span { Text = "\n" });
                return;
            }

            var next = Apply(node, style);
            foreach (var child in node.Children)
            {
                AppendInline(child, next, run);
            }
        }

        private Span CreateSpan(string text, TextStyle style)
        {
            var span = new Span { Text = text };
            var attributes = FontAttributes.None;
            if (style.Bold)
            {
                attributes |= FontAttributes.Bold;
            }

            if (style.Italic)
            {
                attributes |= FontAttributes.Italic;
            }

            span.FontAttributes = attributes;
            span.TextDecorations = (style.Underline ? TextDecorations.Underline : TextDecorations.None)
                | (style.Strike ? TextDecorations.Strikethrough : TextDecorations.None);
            if (style.Color != null)
            {
                span.TextColor = style.Color;
            }

            if (style.Background != null)
            {
                span.BackgroundColor = style.Background;
            }

            if (style.Code)
            {
                span.FontFamily = "Courier New";
                span.BackgroundColor ??= Microsoft.Maui.Graphics.Color.FromArgb("#33808080");
            }

            if (!string.IsNullOrWhiteSpace(style.Href))
            {
                var href = style.Href;
                var tap = new TapGestureRecognizer();
                tap.Tapped += async (_, _) => await OpenLinkAsync(href);
                span.GestureRecognizers.Add(tap);
            }

            return span;
        }

        private static async Task OpenLinkAsync(string href)
        {
            var value = href.Trim();
            if (!value.Contains("://", StringComparison.Ordinal) && !value.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
                value = "https://" + value;
            }

            if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeMailto))
            {
                try
                {
                    await Launcher.Default.OpenAsync(uri);
                }
                catch (Exception)
                {
                    // The device has no app able to open the link; nothing to do.
                }
            }
        }

        private void FlushRun(List<Span> run, VerticalStackLayout host, TextAlignment align)
        {
            if (run.Count == 0)
            {
                return;
            }

            if (run.All(s => string.IsNullOrWhiteSpace(s.Text)))
            {
                run.Clear();
                return;
            }

            run[0].Text = run[0].Text?.TrimStart();
            run[^1].Text = run[^1].Text?.TrimEnd();
            var formatted = new FormattedString();
            foreach (var span in run)
            {
                formatted.Spans.Add(span);
            }

            host.Children.Add(new Label
            {
                FormattedText = formatted,
                FontSize = FontSize,
                TextColor = TextColor,
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalTextAlignment = align,
                HorizontalOptions = align == TextAlignment.Start ? LayoutOptions.Start : LayoutOptions.Fill,
            });
            run.Clear();
        }

        private void RenderBlock(Node node, TextStyle style, VerticalStackLayout host, TextAlignment align)
        {
            var next = Apply(node, style);
            switch (node.Tag)
            {
                case "blockquote":
                    var quoteContent = new VerticalStackLayout { Spacing = 2 };
                    RenderChildren(node, next, quoteContent, align);
                    var quote = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 8 };
                    quote.Add(new BoxView { WidthRequest = 3, Color = Microsoft.Maui.Graphics.Color.FromArgb("#9CA3AF"), CornerRadius = 1 }, 0, 0);
                    quote.Add(quoteContent, 1, 0);
                    host.Children.Add(quote);
                    break;
                case "ul":
                case "ol":
                    var index = 0;
                    foreach (var item in node.Children.Where(c => c.Tag == "li"))
                    {
                        index++;
                        var itemContent = new VerticalStackLayout { Spacing = 2 };
                        RenderChildren(item, Apply(item, next), itemContent, GetAlignment(item, align));
                        var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 6 };
                        row.Add(new Label { Text = GetMarker(node, index), FontSize = FontSize, TextColor = TextColor }, 0, 0);
                        row.Add(itemContent, 1, 0);
                        host.Children.Add(row);
                    }

                    break;
                case "pre":
                    host.Children.Add(new Border
                    {
                        Padding = new Thickness(6, 4),
                        StrokeThickness = 0,
                        BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#33808080"),
                        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(4) },
                        Content = new Label { Text = PlainText(node).Trim('\n'), FontFamily = "Courier New", FontSize = FontSize, TextColor = TextColor, LineBreakMode = LineBreakMode.WordWrap },
                    });
                    break;
                case "table":
                    host.Children.Add(BuildTable(node, next));
                    break;
                case "hr":
                    host.Children.Add(new BoxView { HeightRequest = 1, Color = Microsoft.Maui.Graphics.Color.FromArgb("#9CA3AF"), Margin = new Thickness(0, 4) });
                    break;
                case "img":
                    var image = BuildImage(node);
                    if (image != null)
                    {
                        host.Children.Add(image);
                    }

                    break;
                default:
                    RenderChildren(node, next, host, align);
                    break;
            }
        }

        private static Image? BuildImage(Node node)
        {
            var src = node.Attr("src");
            if (string.IsNullOrWhiteSpace(src))
            {
                return null;
            }

            ImageSource? source = null;
            if (src.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                var comma = src.IndexOf(',');
                if (comma > 0)
                {
                    try
                    {
                        var bytes = Convert.FromBase64String(src[(comma + 1)..]);
                        source = ImageSource.FromStream(() => new MemoryStream(bytes));
                    }
                    catch (FormatException)
                    {
                        return null;
                    }
                }
            }
            else if (Uri.TryCreate(src, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                source = ImageSource.FromUri(uri);
            }

            if (source == null)
            {
                return null;
            }

            return new Image
            {
                Source = source,
                Aspect = Aspect.AspectFit,
                MaximumWidthRequest = 220,
                MaximumHeightRequest = 220,
                HorizontalOptions = LayoutOptions.Start,
            };
        }

        private View BuildTable(Node table, TextStyle style)
        {
            var rows = new List<Node>();
            CollectRows(table, rows);
            var grid = new Grid { RowSpacing = 0, ColumnSpacing = 0, HorizontalOptions = LayoutOptions.Start };
            var columns = rows.Count == 0 ? 0 : rows.Max(r => r.Children.Count(c => c.Tag == "td" || c.Tag == "th"));
            for (var c = 0; c < columns; c++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            }

            for (var r = 0; r < rows.Count; r++)
            {
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var col = 0;
                foreach (var cell in rows[r].Children.Where(c => c.Tag == "td" || c.Tag == "th"))
                {
                    var content = new VerticalStackLayout { Spacing = 2 };
                    RenderChildren(cell, Apply(cell, style), content, GetAlignment(cell, TextAlignment.Start));
                    var border = new Border
                    {
                        Padding = new Thickness(6, 3),
                        StrokeThickness = 0.5,
                        Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#9CA3AF"),
                        MinimumWidthRequest = 36,
                        Content = content,
                    };
                    grid.Add(border, col++, r);
                }
            }

            return grid;
        }

        private static void CollectRows(Node node, List<Node> rows)
        {
            foreach (var child in node.Children)
            {
                if (child.Tag == "tr")
                {
                    rows.Add(child);
                }
                else
                {
                    CollectRows(child, rows);
                }
            }
        }

        private static bool TryParseColor(string value, out Color color)
        {
            value = value.Trim();
            var rgb = RgbRegex.Match(value);
            if (rgb.Success)
            {
                color = Microsoft.Maui.Graphics.Color.FromRgb(
                    int.Parse(rgb.Groups[1].Value, CultureInfo.InvariantCulture),
                    int.Parse(rgb.Groups[2].Value, CultureInfo.InvariantCulture),
                    int.Parse(rgb.Groups[3].Value, CultureInfo.InvariantCulture));
                return true;
            }

            if (value.StartsWith('#'))
            {
                try
                {
                    color = Microsoft.Maui.Graphics.Color.FromArgb(value);
                    return true;
                }
                catch (ArgumentException)
                {
                }
            }

            color = Colors.Transparent;
            return false;
        }
    }
}
