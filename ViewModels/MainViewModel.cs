using DynamicData;
using NodeNetwork.Toolkit;
using NodeNetwork.Toolkit.NodeList;
using NodeNetwork.ViewModels;
using OpenCvSharp;
using ReactiveUI;
using System;
using System.Reactive.Concurrency; // IScheduler를 사용하기 위해 추가
using VisionExampleApp.ViewModels.Nodes;

namespace VisionExampleApp.ViewModels
{
    public class MainViewModel : ReactiveObject
    {
        public NetworkViewModel NetworkViewModel { get; } = new NetworkViewModel();
        public NodeListViewModel NodeListViewModel { get; } = new NodeListViewModel();

        private Mat _previewImage;
        public Mat PreviewImage
        {
            get => _previewImage;
            set => this.RaiseAndSetIfChanged(ref _previewImage, value);
        }

        public MainViewModel()
        {
            // RxApp.MainThreadScheduler를 사용하여 UI 스레드에서 작업을 예약합니다.
            // 이렇게 하면 MainViewModel의 생성이 완료되고 UI 바인딩이 준비된 후
            // 아래의 코드 블록이 실행됩니다.
            RxApp.MainThreadScheduler.Schedule(() =>
            {
                // 1. 노드 목록 초기화
                NodeListViewModel.AddNodeType(() => new ImageSourceNodeViewModel());
                NodeListViewModel.AddNodeType(() => new GrayscaleNodeViewModel());
                NodeListViewModel.AddNodeType(() => new ThresholdNodeViewModel());
            });

            // 2. 최종 결과 노드 생성 및 네트워크에 추가
            var outputNode = new OutputNodeViewModel();
            NetworkViewModel.Nodes.Add(outputNode);

            // 3. 최종 결과 노드의 입력이 변경될 때마다 프리뷰 이미지 업데이트
            outputNode.ResultInput.ValueChanged.Subscribe(container =>
            {
                PreviewImage?.Dispose();
                PreviewImage = container?.Image?.Clone();
            });
        }
    }
}