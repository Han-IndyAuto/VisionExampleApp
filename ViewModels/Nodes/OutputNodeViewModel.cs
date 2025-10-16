using DynamicData;
using NodeNetwork.Toolkit.ValueNode;
using NodeNetwork.ViewModels;
using VisionExampleApp.Models;

namespace VisionExampleApp.ViewModels.Nodes
{
    // 네트워크의 최종 결과를 받는 특별한 노드
    public class OutputNodeViewModel : NodeViewModel
    {
        public ValueNodeInputViewModel<ImageContainer> ResultInput { get; }

        public OutputNodeViewModel()
        {
            Name = "Result";
            // IsRemovable = false; // 사용자가 삭제하지 못하게 설정

            ResultInput = new ValueNodeInputViewModel<ImageContainer>
            {
                Name = "Image"
            };
            Inputs.Add(ResultInput);
        }
    }
}
