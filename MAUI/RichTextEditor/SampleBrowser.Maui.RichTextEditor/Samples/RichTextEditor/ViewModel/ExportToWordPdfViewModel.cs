using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor
{
    public class ExportToWordPdfViewModel : INotifyPropertyChanged
    {
        private string _htmlContent = InvitationHtml;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ExportToWordPdfViewModel()
        {
        }

        public string HtmlContent
        {
            get => _htmlContent;
            set { if (_htmlContent != value) { _htmlContent = value; OnPropertyChanged(); } }
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private const string InvitationHtml =
            "<h1 style=\"text-align:center\">Invitation to Microsoft Webinar Meet-Up</h1>" +
            "<p>Dear Guest,</p>" +
            "<p>We're thrilled to extend a special invitation to you for an exclusive Microsoft webinar meet-up, where we'll explore the latest innovations and insights driving the future of technology. As a valued member of our community, we believe this event will offer invaluable knowledge and networking opportunities.</p>" +
            "<h2>Event Details:</h2>" +
            "<table style=\"width:100%;border-collapse:collapse\" border=\"1\"><tbody>" +
            "<tr><td style=\"width:33%\"><strong>Time:</strong></td><td>10:00 AM - 12:00 PM</td></tr>" +
            "<tr><td><strong>Duration:</strong></td><td>2 hours</td></tr>" +
            "<tr><td><strong>Platform:</strong></td><td>Microsoft Teams</td></tr>" +
            "</tbody></table><p><br/></p>" +
            "<h2>Agenda:</h2>" +
            "<ul><li>Introduction to Cutting-Edge Microsoft Technologies</li><li>Deep Dive into AI in Business: Leveraging Microsoft Azure Solutions</li><li>Live Q&amp;A Session with Industry Experts</li><li>Networking Opportunities with Peers and Professionals</li></ul>" +
            "<h2>Why Attend?</h2>" +
            "<ul><li>Gain insights into the latest trends and advancements in technology.</li><li>Interact with industry experts and expand your professional network.</li><li>Get your questions answered in real-time during the live Q&amp;A session.</li><li>Access exclusive resources and offers available only to webinar attendees.</li></ul>" +
            "<p>Feel free to invite your colleagues and peers who might benefit from this enriching experience. Simply forward this email to them or share the event details.</p>" +
            "<p>We're looking forward to your participation and to exploring the exciting world of Microsoft technology together. Should you have any questions or require further information, please don't hesitate to contact us at <a href=\"mailto:webinar@company.com\">webinar@company.com</a>.</p>" +
            "<p><br/></p><p>Warm regards,</p>" +
            "<p>John Doe<br/>Event Coordinator<br/>ABC Company</p>";
    }
}
