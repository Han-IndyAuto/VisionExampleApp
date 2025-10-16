using NodeNetwork.Toolkit.ValueNode;
using ReactiveUI;
using Splat; // Locator를 사용하기 위해 추가
using VisionExampleApp.Views.Editors; // SliderValueEditorView를 사용하기 위해 추가

namespace VisionExampleApp.ViewModels.Editors
{
    public class SliderValueEditorViewModel : ValueEditorViewModel<double>
    {
        public double MinValue { get; }
        public double MaxValue { get; }

        // 정적 생성자: 이 ViewModel 타입이 처음 사용될 때 딱 한 번 실행됩니다.
        static SliderValueEditorViewModel()
        {
            // 이 ViewModel이 SliderValueEditorView와 짝이라는 것을 시스템에 등록합니다.
            Locator.CurrentMutable.Register(() => new SliderValueEditorView(),
                typeof(IViewFor<SliderValueEditorViewModel>));
        }

        public SliderValueEditorViewModel(double value, double min, double max)
        {
            Value = value;
            MinValue = min;
            MaxValue = max;
        }
    }
}