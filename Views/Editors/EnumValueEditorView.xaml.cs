using ReactiveUI;
using System.Windows.Controls;
using VisionExampleApp.ViewModels.Editors;
using OpenCvSharp; // ThresholdTypes를 사용하기 위해 추가

namespace VisionExampleApp.Views.Editors
{
    // 클래스 선언에서 제네릭 <T>를 제거하고, IViewFor의 제네릭 타입으로 사용할 Enum 타입을 명시합니다.
    public partial class EnumValueEditorView : UserControl, IViewFor<EnumValueEditorViewModel<ThresholdTypes>>
    {
        public EnumValueEditorView()
        {
            // 이 메서드는 이제 정상적으로 인식됩니다.
            InitializeComponent();

            this.WhenActivated(d =>
            {
                // 바인딩 대상인 ComboBox가 이제 정상적으로 인식됩니다.
                this.Bind(ViewModel, vm => vm.Value, v => v.ComboBox.SelectedItem);
                this.OneWayBind(ViewModel, vm => vm.EnumValues, v => v.ComboBox.ItemsSource);
            });
        }

        // IViewFor 구현을 위해 ViewModel 속성을 구체적인 타입으로 변경합니다.
        object IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (EnumValueEditorViewModel<ThresholdTypes>)value;
        }

        public EnumValueEditorViewModel<ThresholdTypes> ViewModel { get; set; }
    }
}