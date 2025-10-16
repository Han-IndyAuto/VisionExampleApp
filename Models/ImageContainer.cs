using System;
using System.Collections.Generic;
using System.Text;

using OpenCvSharp;

namespace VisionExampleApp.Models
{
    /// <summary>
    /// 노드간에 OpenCv Mat 객체를 전달하기 위한 컨테이너 클래스.
    /// Mat 객체를 그대로 전달하기보다 클래스로 한 번 감싸면, 
    /// 나중에 이미지 메타데이터(예: 파일 경로, 해상도)를 추가하는 등 확장하기에 용이합니다.
    /// </summary>
    public class ImageContainer
    {
        public Mat Image { get; }
        public ImageContainer(Mat image)
        {
            this.Image = image;
        }
    }
}
