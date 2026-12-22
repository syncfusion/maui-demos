using System;
using System.Collections.Generic;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Handles the SfConversationView interaction. Selecting a conversation (or a history entry)
    /// replaces the transcript with that conversation's items; starting a new chat clears it.
    /// The ViewModel is told about the selection through <see cref="SelectionCommand"/>
    /// (null means a new chat), so it can update the title and phone panel.
    /// </summary>
    public class ConversationHistoryBehavior : Behavior<SfConversationView>
    {
        public static readonly BindableProperty TranscriptProperty =
            BindableProperty.Create(nameof(Transcript), typeof(IList<IAssistItem>), typeof(ConversationHistoryBehavior));

        public static readonly BindableProperty SelectionCommandProperty =
            BindableProperty.Create(nameof(SelectionCommand), typeof(ICommand), typeof(ConversationHistoryBehavior));

        private SfConversationView? view;

        /// <summary>The collection bound to the transcript CollectionView. The behavior replaces its contents.</summary>
        public IList<IAssistItem>? Transcript
        {
            get => (IList<IAssistItem>?)GetValue(TranscriptProperty);
            set => SetValue(TranscriptProperty, value);
        }

        /// <summary>Executed after the transcript is loaded, with the selected item or null for a new chat.</summary>
        public ICommand? SelectionCommand
        {
            get => (ICommand?)GetValue(SelectionCommandProperty);
            set => SetValue(SelectionCommandProperty, value);
        }

        protected override void OnAttachedTo(SfConversationView bindable)
        {
            base.OnAttachedTo(bindable);
            view = bindable;
            bindable.ConversationItemSelected += OnConversationItemSelected;
            bindable.ConversationHistoryItemSelected += OnConversationItemSelected;
            bindable.NewChatModeSelected += OnNewChatModeSelected;
        }

        protected override void OnDetachingFrom(SfConversationView bindable)
        {
            bindable.ConversationItemSelected -= OnConversationItemSelected;
            bindable.ConversationHistoryItemSelected -= OnConversationItemSelected;
            bindable.NewChatModeSelected -= OnNewChatModeSelected;
            view = null;
            base.OnDetachingFrom(bindable);
        }

        private void OnConversationItemSelected(object? sender, ConversationItemSelectedEventArgs e) =>
            LoadTranscript(e.Item);

        private void OnNewChatModeSelected(object? sender, EventArgs e) =>
            LoadTranscript(null);

        private void LoadTranscript(AssistConversationItem? item)
        {
            if (Transcript is not null)
            {
                Transcript.Clear();
                if (item?.AssistItems is { } items)
                {
                    foreach (IAssistItem assistItem in items)
                    {
                        Transcript.Add(assistItem);
                    }
                }
            }

            if (SelectionCommand is { } command && command.CanExecute(item))
            {
                command.Execute(item);
            }
        }
    }
}
