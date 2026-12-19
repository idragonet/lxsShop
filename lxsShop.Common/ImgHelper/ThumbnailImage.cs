using System;
using System.IO;
using SkiaSharp;

namespace lxsShop.Common.ImgHelper
{
    public class ThumbnailImage
    {
        /// <summary>
        /// 生成缩略图 （等比例，水平、垂直方向居中，画布白色背景填充）
        /// </summary>
        /// <param name="originalImagePath">源图路径（物理路径，含文件名）</param>
        /// <param name="thumbnailPath">缩略图路径（物理路径，含文件名）</param>
        /// <param name="width">缩略图宽度</param>
        /// <param name="height">缩略图高度</param>
        public void MakeThumbnail(string originalImagePath, string thumbnailPath, int width, int height)
        {
            using var originalImage = SKBitmap.Decode(originalImagePath)
                ?? throw new InvalidOperationException("无法解码图片文件：" + originalImagePath);

            int towidth = width;
            int toheight = height;

            int x = 0; //缩略图在画布上的X方向起始点
            int y = 0; //缩略图在画布上的Y方向起始点
            int ow = originalImage.Width;
            int oh = originalImage.Height;
            int dw;
            int dh;

            if ((double)ow / oh > (double)towidth / toheight)
            {
                //宽比高大，以宽为准
                dw = towidth;
                dh = Math.Max(1, (int)Math.Round((double)oh * towidth / ow));
                x = 0;
                y = (toheight - dh) / 2;
            }
            else
            {
                //高比宽大，以高为准
                dw = Math.Max(1, (int)Math.Round((double)ow * toheight / oh));
                dh = toheight;
                x = (towidth - dw) / 2;
                y = 0;
            }

            using var bitmap = new SKBitmap(towidth, toheight, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(bitmap);

            //清空画布并以白色背景色填充
            canvas.Clear(SKColors.White);

            //在指定位置并且按指定大小绘制原图片
            var srcRect = new SKRect(0, 0, ow, oh);
            var destRect = new SKRect(x, y, x + dw, y + dh);
            var sampling = new SKSamplingOptions(SKCubicResampler.CatmullRom);
            canvas.DrawBitmap(originalImage, srcRect, destRect, sampling, null);
            canvas.Flush();

            //以Jpeg格式保存缩略图(KB最小)
            using var stream = new FileStream(thumbnailPath, FileMode.Create, FileAccess.Write);
            if (!bitmap.Encode(stream, SKEncodedImageFormat.Jpeg, 90))
            {
                throw new InvalidOperationException("保存缩略图失败：" + thumbnailPath);
            }
        }

        /// <summary>
        /// 读取图片指定坐标像素颜色并转为 HTML 十六进制颜色值
        /// </summary>
        public static string GetPixelHexColor(string imagePath, int x, int y)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                return string.Empty;
            }

            using var bitmap = SKBitmap.Decode(imagePath);
            if (bitmap == null || bitmap.Width <= 0 || bitmap.Height <= 0)
            {
                return string.Empty;
            }

            int clampedX = Math.Clamp(x, 0, bitmap.Width - 1);
            int clampedY = Math.Clamp(y, 0, bitmap.Height - 1);
            SKColor color = bitmap.GetPixel(clampedX, clampedY);
            return $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}";
        }
    }
}
