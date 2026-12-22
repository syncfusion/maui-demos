using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor
{
    /// <summary>
    /// Represents a single answer in the Use Case discussion.
    /// </summary>
    public class AnswerItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public string Author { get; set; } = string.Empty;
        public string PostedOn { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public void RefreshTheme()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HtmlSource)));
        }

        // Full HTML document for the WebView (scripts removed since the content is user-entered).
        public HtmlWebViewSource HtmlSource
        {
            get
            {
                bool isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
                string textColor = isDark ? "#E6E1E5" : "#111827";
                string bgColor = isDark ? "#1C1B1F" : "#FFFFFF";
                string colorScheme = isDark ? "dark" : "light";
                string sanitized = Regex.Replace(Content, "<script.*?</script>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
                string normalized = NormalizeHtmlForTheme(sanitized);
                normalized = PreserveEmptyParagraphs(normalized);
                return new()
                {
                    Html = "<html><head><meta name='viewport' content='width=device-width,initial-scale=1'>" +
                           $"<style>html,body{{background-color:{bgColor};color:{textColor};color-scheme:{colorScheme};}}" +
                           "body{font-family:sans-serif;font-size:13px;margin:0;display:flow-root;}" +
                           "img{max-width:100%;height:auto;}blockquote{border-left:3px solid #9CA3AF;margin:4px 0;padding-left:8px;}" +
                           "pre{background:#80808033;padding:6px;border-radius:4px;overflow:auto;}p{margin:2px 0;}</style></head><body>" +
                           normalized +
                           "</body></html>"
                };
            }
        }

        public static string PreserveEmptyParagraphs(string html)
        {
            return Regex.Replace(
                html,
                @"<p>\s*</p>",
                "<p><br></p>",
                RegexOptions.IgnoreCase);
        }

        // Strip default editor-emitted black text color and white background-color inline styles
        // so theme colors apply, while preserving explicit user-applied colors.
        private static string NormalizeHtmlForTheme(string html)
        {
            if (string.IsNullOrEmpty(html))
            {
                return html;
            }

            string result = Regex.Replace(
                html,
                @"(?<=[""';\s])color\s*:\s*(?:#000(?:000)?|black|rgb\(\s*0\s*,\s*0\s*,\s*0\s*\)|rgba\(\s*0\s*,\s*0\s*,\s*0\s*,\s*1(?:\.0+)?\s*\))\s*;?",
                string.Empty,
                RegexOptions.IgnoreCase);

            result = Regex.Replace(
                result,
                @"(?<=[""';\s])background-color\s*:\s*(?:#fff(?:fff)?|white|rgb\(\s*255\s*,\s*255\s*,\s*255\s*\)|rgba\(\s*255\s*,\s*255\s*,\s*255\s*,\s*1(?:\.0+)?\s*\))\s*;?",
                string.Empty,
                RegexOptions.IgnoreCase);

            return result;
        }

    }

    /// <summary>
    /// View model for the Blog Posting / Community Discussion use case sample.
    /// </summary>
    public class UseCaseViewModel : INotifyPropertyChanged
    {
        private string replyContent = string.Empty;
        private int answerCount;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Author { get; set; } = "Kimberly";

        public string PostedDate { get; set; } = "Posted on May 7, 2018 6:10 PM";

        public string Title { get; set; } = "How to add a custom item to the toolbar of Rich Text Editor";

        public string Content { get; set; } = "I want to add a custom icon, \"code-mirror\" to the toolbar of Rich Text Editor and display the Rich Text Editor content in code-mirror format.";

        public ObservableCollection<string> Tags { get; } = new() { "html", "javascript" };

        public ObservableCollection<AnswerItem> Answers { get; } = new();

        public int AnswerCount
        {
            get => answerCount;
            private set
            {
                answerCount = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AnswerCount)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AnswersHeader)));
            }
        }

        public string AnswersHeader => AnswerCount == 1 ? "1 Answer" : $"{AnswerCount} Answers";

        public string ReplyContent
        {
            get => replyContent;
            set
            {
                if (replyContent != value)
                {
                    replyContent = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ReplyContent)));
                }
            }
        }

        public ICommand CancelCommand { get; }

        public ICommand ReplyCommand { get; }

        public UseCaseViewModel()
        {
            Answers.Add(new AnswerItem
            {
                Author = "Mabel Weber",
                PostedOn = "May 7, 2018 6:30 PM",
                Content = "To add a custom icon code-mirror to the toolbar, use the toolbarSettings template option. For more information, refer to the custom tool sample."
            });
            AnswerCount = Answers.Count;

            CancelCommand = new Command(() => ReplyContent = string.Empty);
            ReplyCommand = new Command(() =>
            {
                if (string.IsNullOrWhiteSpace(Regex.Replace(ReplyContent ?? string.Empty, "<[^>]*>", string.Empty)))
                {
                    return;
                }

                Answers.Add(new AnswerItem
                {
                    Author = "You",
                    PostedOn = DateTime.Now.ToString("MMMM d, yyyy h:mm tt"),
                    Content = ReplyContent ?? string.Empty
                });
                AnswerCount = Answers.Count;
                ReplyContent = string.Empty;
            });

            if (Application.Current != null)
            {
                Application.Current.RequestedThemeChanged += OnRequestedThemeChanged;
            }
        }

        public void Cleanup()
        {
            if (Application.Current != null)
            {
                Application.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
            }
        }

        private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
        {
            foreach (var answer in Answers)
            {
                answer.RefreshTheme();
            }
        }
    }
}
