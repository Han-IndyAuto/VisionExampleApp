using DynamicData;
using Microsoft.Win32;
using NodeNetwork.Toolkit.ValueNode;
using NodeNetwork.ViewModels;
using OpenCvSharp;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;
using VisionExampleApp.Models;

namespace VisionExampleApp.ViewModels.Nodes
{
    public class ImageSourceNodeViewModel : NodeViewModel
    {
        // Subject는 수동으로 값을 스트림에 푸시할 수 있게 해줍니다.
        // private readonly로 선언하여 외부에서 접근하지 못하도록 캡슐화합니다.
        private readonly Subject<ImageContainer> _imageSource = new Subject<ImageContainer>();

        public ValueNodeOutputViewModel<ImageContainer> Output { get; }

        // LoadImageCommand: 버튼과 연결될 ReactiveCommand입니다.
        // 이 명령이 실행되면 LoadImage 메서드가 호출됩니다.
        public ReactiveCommand<Unit, Unit> LoadImageCommand { get; }

        public ImageSourceNodeViewModel()
        {
            Name = "Image Source";
            LoadImageCommand = ReactiveCommand.Create(LoadImage);
            Output = new ValueNodeOutputViewModel<ImageContainer>
            {
                Name = "Image",
                Value = _imageSource
            };

            Outputs.Add(Output);
        }

        /// <summary>
        /// 메서드는 파일 대화상자를 열고, 사용자가 선택한 이미지를 Mat 객체로 읽어와 Output.Value에 할당합니다. 
        /// 이 값이 할당되는 순간, 이 출력 포트에 연결된 다른 노드들에게 데이터가 전달됩니다.
        /// </summary>
        private void LoadImage()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*"
            };
            if(openFileDialog.ShowDialog() == true)
            {
                var image = new Mat(openFileDialog.FileName, ImreadModes.Color);
                //Output.Value = new ImageContainer(image);

                _imageSource.OnNext(new ImageContainer(image));
            }
        }
    }
}
