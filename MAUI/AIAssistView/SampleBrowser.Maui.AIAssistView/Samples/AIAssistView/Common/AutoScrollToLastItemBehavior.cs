using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.Maui.Controls;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Keeps a CollectionView pinned to its newest item whenever items are added.
    /// Used by the chat-style samples so the transcript follows the conversation without code-behind.
    /// </summary>
    public class AutoScrollToLastItemBehavior : Behavior<CollectionView>
    {
        private CollectionView? view;
        private INotifyCollectionChanged? observed;

        protected override void OnAttachedTo(CollectionView bindable)
        {
            base.OnAttachedTo(bindable);
            view = bindable;
            bindable.PropertyChanged += OnViewPropertyChanged;
            Observe(bindable.ItemsSource);
        }

        protected override void OnDetachingFrom(CollectionView bindable)
        {
            bindable.PropertyChanged -= OnViewPropertyChanged;
            Observe(null);
            view = null;
            base.OnDetachingFrom(bindable);
        }

        private void OnViewPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CollectionView.ItemsSource))
            {
                Observe(view?.ItemsSource);
            }
        }

        private void Observe(IEnumerable? source)
        {
            if (observed is not null)
            {
                observed.CollectionChanged -= OnCollectionChanged;
            }

            observed = source as INotifyCollectionChanged;
            if (observed is not null)
            {
                observed.CollectionChanged += OnCollectionChanged;
            }
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (view?.ItemsSource is not IList items || items.Count == 0)
            {
                return;
            }

            view.ScrollTo(items.Count - 1, position: ScrollToPosition.End, animate: true);
        }
    }
}
