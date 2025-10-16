using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace VisionExampleApp.Converters
{
    /// <summary>
    /// OpenCV의 Mat 객체를 WPF의 Image 컨트롤에 바인딩할 수 있도록 BitmapSource로 변환하는 로직입니다.
    /// </summary>

    // Mat 객체를 WPF에서 표시 가능한 BitmapSource로 변환합니다.
    [ValueConversion(typeof(Mat), typeof(BitmapSource))]
    public class MatToBitmapSourceConverter : IValueConverter
    {
        // 이 컨버터는 XAML에서 Mat 타입의 속성을 Image 컨트롤의 Source 속성에 바인딩할 때 사용됩니다.
        // OpenCvSharp4.WpfExtensions 덕분에 변환 로직이 매우 간단해집니다.
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Mat mat && mat.Rows > 0 && mat.Cols > 0)
            {
                return WriteableBitmapConverter.ToWriteableBitmap(mat);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
