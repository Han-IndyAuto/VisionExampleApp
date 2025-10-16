using NodeNetwork.Toolkit.ValueNode;
using ReactiveUI;
using Splat; // Locator를 사용하기 위해 추가
using System;
using System.Linq;
using VisionExampleApp.Views.Editors; // EnumValueEditorView를 사용하기 위해 추가
using OpenCvSharp; // ThresholdTypes를 사용하기 위해 추가

namespace VisionExampleApp.ViewModels.Editors
{
    public class EnumValueEditorViewModel<T> : ValueEditorViewModel<T> where T : Enum
    {
        public T[] EnumValues { get; }

        // 정적 생성자: 이 ViewModel 타입이 처음 사용될 때 딱 한 번 실행됩니다.
        static EnumValueEditorViewModel()
        {
            // 제네릭 ViewModel에 맞는 View를 등록합니다.
            // 여기서는 ThresholdTypes에 대한 View만 등록하면 됩니다.
            Locator.CurrentMutable.Register(() => new EnumValueEditorView(),
                typeof(IViewFor<EnumValueEditorViewModel<ThresholdTypes>>));
        }

        public EnumValueEditorViewModel()
        {
            EnumValues = Enum.GetValues(typeof(T)).Cast<T>().ToArray();
            Value = EnumValues.First();
        }
    }
}