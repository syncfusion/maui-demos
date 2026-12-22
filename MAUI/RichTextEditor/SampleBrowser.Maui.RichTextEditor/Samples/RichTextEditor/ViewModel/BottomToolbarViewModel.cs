using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Reflection;
using SampleBrowser.Maui.Base.Converters;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor
{
    public class ChatMessage : INotifyPropertyChanged
    {
        private bool _isHovered;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsHovered
        {
            get => _isHovered;
            set
            {
                if (_isHovered != value)
                {
                    _isHovered = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsHovered)));
                }
            }
        }

        public ICommand? CopyCommand { get; set; }

        public ICommand? DeleteCommand { get; set; }

        public string Author { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Html { get; set; } = string.Empty;
        public bool IsOutgoing { get; set; }
        public bool IsDateSeparator { get; set; }
        public string DateText { get; set; } = string.Empty;
        public ImageSource? Avatar { get; set; }
    }

    public class ChatMessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? DateTemplate { get; set; }
        public DataTemplate? OutgoingTemplate { get; set; }
        public DataTemplate? IncomingTemplate { get; set; }

        protected override DataTemplate? OnSelectTemplate(object item, BindableObject container)
        {
            var message = (ChatMessage)item;
            if (message.IsDateSeparator)
            {
                return DateTemplate;
            }

            return message.IsOutgoing ? OutgoingTemplate : IncomingTemplate;
        }
    }

    public class BottomToolbarViewModel : INotifyPropertyChanged
    {
        private string _editorValue = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string ContactName => "Michale Suyama";

        private static readonly string StampText = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);

        private static ImageSource LoadAvatar(string name)
        {
            var assembly = typeof(SfImageResourceExtension).GetTypeInfo().Assembly;
            return ImageSource.FromResource($"SampleBrowser.Maui.Base.Resources.Images.{name}", assembly);
        }

        public ImageSource ContactAvatar { get; } = LoadAvatar("people_circle1.png");

        public ObservableCollection<ChatMessage> Messages { get; }

        public string EditorValue
        {
            get => _editorValue;
            set
            {
                _editorValue = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EditorValue)));
            }
        }

        public ICommand SendCommand { get; }

        public ICommand DeleteCommand { get; }

        public BottomToolbarViewModel()
        {
            Messages = new ObservableCollection<ChatMessage>
            {
                new ChatMessage { IsDateSeparator = true, DateText = DateTime.Now.ToString("MMMM d, yyyy", System.Globalization.CultureInfo.CurrentCulture) },
                new ChatMessage { IsOutgoing = true, Author = "You", Time = StampText, Html = "Hi Michale, are we on track for the deadline?" },
                new ChatMessage { Author = ContactName, Avatar = ContactAvatar, Time = StampText, Html = "Yes, the design phase is complete." },
                new ChatMessage { IsOutgoing = true, Author = "You", Time = StampText, Html = "I will review it and send feedback by today." },
                new ChatMessage { Author = ContactName, Avatar = ContactAvatar, Time = StampText, Html = "Okay." },
            };
            foreach (var message in Messages)
            {
                AttachCommands(message);
            }

            SendCommand = new Command(Send);
            DeleteCommand = new Command(() => EditorValue = string.Empty);
        }

        private void AttachCommands(ChatMessage message)
        {
            if (message.IsDateSeparator)
            {
                return;
            }

            message.CopyCommand = new Command(async () =>
            {
                var text = WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(message.Html, "</(p|div|li|tr|blockquote)>|<br ?/?>", "\n"));
                text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]*>", string.Empty).Trim();
                await Clipboard.Default.SetTextAsync(text);
                message.IsHovered = false;
            });
            message.DeleteCommand = new Command(() => Messages.Remove(message));
        }

        private static bool HasMeaningfulContent(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return false;
            }

            var trimmed = html.Trim();

            // Allow messages containing visual or structured non-text elements (e.g. image, table, hr)
            if (System.Text.RegularExpressions.Regex.IsMatch(trimmed, @"<(img|table|hr|svg|iframe|video|audio)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                return true;
            }

            // Strip all tags and common HTML non-breaking spaces, then verify text remains
            var text = System.Text.RegularExpressions.Regex.Replace(trimmed, @"<[^>]*>", string.Empty);
            text = WebUtility.HtmlDecode(text).Replace(" ", " ").Trim();
            return !string.IsNullOrEmpty(text);
        }

        private void Send()
        {
            var html = (EditorValue ?? string.Empty).Trim();
            if (!HasMeaningfulContent(html))
            {
                return;
            }

            var sent = new ChatMessage
            {
                IsOutgoing = true,
                Author = "You",
                Time = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", System.Globalization.CultureInfo.InvariantCulture),
                Html = html,
            };
            AttachCommands(sent);
            Messages.Add(sent);
            EditorValue = string.Empty;
        }
    }
}
