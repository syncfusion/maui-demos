using System.Collections.ObjectModel;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Supplies the model catalog to SfModelPicker and keeps the selected model.
    /// The picker writes <see cref="SelectedModel"/> through a two-way binding.
    /// </summary>
    public class ModelSelectorViewModel : PrimitiveViewModelBase
    {
        private ModelInfo? selectedModel;

        public ModelSelectorViewModel()
        {
            Models = new ObservableCollection<ModelInfo>(ModelSelectorMockData.CreateModels());
            SelectedModel = Models[1];
        }

        public ObservableCollection<ModelInfo> Models { get; }

        public ModelInfo? SelectedModel
        {
            get => selectedModel;
            set => SetProperty(ref selectedModel, value);
        }
    }
}
