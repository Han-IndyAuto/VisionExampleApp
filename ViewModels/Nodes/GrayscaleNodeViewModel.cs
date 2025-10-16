using DynamicData;
using NodeNetwork.Toolkit.ValueNode;
using NodeNetwork.ViewModels;
using OpenCvSharp;
using ReactiveUI;
using System.Reactive.Linq;
using VisionExampleApp.Models;

namespace VisionExampleApp.ViewModels.Nodes
{
    public class GrayscaleNodeViewModel : NodeViewModel
    {
        public ValueNodeInputViewModel<ImageContainer> Input { get; }
        public ValueNodeOutputViewModel<ImageContainer> Output { get; }

        public GrayscaleNodeViewModel()
        {
            Name = "Grayscale";

            Input = new ValueNodeInputViewModel<ImageContainer>
            {
                Name = "Input"
            };
            Inputs.Add(Input);

            // 입력값이 변경될 때마다 그레이스케일 변환 수행
            var outputResult = Input.ValueChanged.Select(container =>
            {
                if (container == null || container.Image.Empty())
                {
                    return null;
                }

                Mat grayImage = new Mat();
                Cv2.CvtColor(container.Image, grayImage, ColorConversionCodes.BGR2GRAY);
                return new ImageContainer(grayImage);
            });

            Output = new ValueNodeOutputViewModel<ImageContainer>
            {
                Name = "Output",
                Value = outputResult // IObservable<ImageContainer>을 직접 할당
            };
            Outputs.Add(Output);
        }
    }
}
