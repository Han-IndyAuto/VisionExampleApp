using ReactiveUI;
using System.Windows.Controls;
using VisionExampleApp.ViewModels.Editors;

namespace VisionExampleApp.Views.Editors
{
    public partial class SliderValueEditorView : UserControl, IViewFor<SliderValueEditorViewModel>
    {
        public SliderValueEditorView()
        {
            InitializeComponent();
            this.WhenActivated(d =>
            {
                this.Bind(ViewModel, vm => vm.Value, v => v.Slider.Value);
                this.OneWayBind(ViewModel, vm => vm.MinValue, v => v.Slider.Minimum);
                this.OneWayBind(ViewModel, vm => vm.MaxValue, v => v.Slider.Maximum);
                this.OneWayBind(ViewModel, vm => vm.Value, v => v.ValueText.Text, val => val.ToString("F0"));
            });
        }

        object IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (SliderValueEditorViewModel)value;
        }

        public SliderValueEditorViewModel ViewModel { get; set; }
    }
}
