using DynamicData;
using NodeNetwork.Toolkit.ValueNode;
using NodeNetwork.ViewModels;
using OpenCvSharp;
using ReactiveUI;
using System.Reactive.Linq;
using VisionExampleApp.Models;
using VisionExampleApp.ViewModels.Editors;

namespace VisionExampleApp.ViewModels.Nodes
{
    public class ThresholdNodeViewModel : NodeViewModel
    {
        public ValueNodeInputViewModel<ImageContainer> Input { get; }
        public ValueNodeOutputViewModel<ImageContainer> Output { get; }

        // Editor와 바인딩될 속성들
        public ValueEditorViewModel<double> ThresholdValueEditor { get; }
        public ValueEditorViewModel<ThresholdTypes> ThresholdTypeEditor { get; }

        public ThresholdNodeViewModel()
        {
            Name = "Threshold";

            // Editor 초기화
            ThresholdValueEditor = new SliderValueEditorViewModel(128, 0, 255);
            ThresholdTypeEditor = new EnumValueEditorViewModel<ThresholdTypes>();

            Input = new ValueNodeInputViewModel<ImageContainer>
            {
                Name = "Input",
            };
            Inputs.Add(Input);

            // 입력 이미지, 임계값, 타입 중 하나라도 바뀌면 연산 재실행
            var outputResult = Observable.CombineLatest(
                Input.ValueChanged,
                ThresholdValueEditor.ValueChanged,
                ThresholdTypeEditor.ValueChanged,
                (imgContainer, threshVal, threshType) =>
                {
                    if (imgContainer == null || imgContainer.Image.Empty())
                    {
                        return null;
                    }

                    Mat thresholdImage = new Mat();
                    Cv2.Threshold(imgContainer.Image, thresholdImage, threshVal, 255, threshType);
                    return new ImageContainer(thresholdImage);
                });

            Output = new ValueNodeOutputViewModel<ImageContainer>
            {
                Name = "Output",
                Value = outputResult
            };
            Outputs.Add(Output);
        }
    }
}
