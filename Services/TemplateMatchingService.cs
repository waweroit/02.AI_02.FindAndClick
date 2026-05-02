using FindAndClick.Models;
using OpenCvSharp;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace FindAndClick.Services
{
    public sealed class TemplateMatchingService
    {
        public FindTemplateResult FindTemplate(Bitmap screenshot, Rectangle screenBounds, string templatePath, double minConfidence, string debugDirectory)
        {
            var result = new FindTemplateResult();

            try
            {
                if (screenshot == null)
                {
                    result.Error = "Screenshot is null.";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(templatePath))
                {
                    result.Error = "Template path is empty.";
                    return result;
                }

                if (!File.Exists(templatePath))
                {
                    result.Error = $"Template file does not exist: {templatePath}";
                    return result;
                }

                Directory.CreateDirectory(debugDirectory);

                using Mat screenMat = BitmapToMat(screenshot);
                using Mat templateMat = Cv2.ImRead(templatePath, ImreadModes.Color);

                if (templateMat.Empty())
                {
                    result.Error = $"Cannot load template image: {templatePath}";
                    return result;
                }

                if (screenMat.Empty())
                {
                    result.Error = "Screenshot bitmap could not be converted to Mat.";
                    return result;
                }

                if (templateMat.Width > screenMat.Width || templateMat.Height > screenMat.Height)
                {
                    result.Error = "Template image is larger than the screenshot.";
                    return result;
                }

                using Mat matchResult = new Mat();
                Cv2.MatchTemplate(screenMat, templateMat, matchResult, TemplateMatchModes.CCoeffNormed);
                Cv2.MinMaxLoc(matchResult, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

                result.Confidence = maxVal;
                result.X = screenBounds.Left + maxLoc.X;
                result.Y = screenBounds.Top + maxLoc.Y;
                result.Width = templateMat.Width;
                result.Height = templateMat.Height;
                result.CenterX = result.X + result.Width / 2;
                result.CenterY = result.Y + result.Height / 2;
                result.Found = maxVal >= minConfidence;

                string debugPath = Path.Combine(debugDirectory, $"debug_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
                using (Bitmap debugBitmap = new Bitmap(screenshot))
                using (Graphics graphics = Graphics.FromImage(debugBitmap))
                using (Pen pen = new Pen(Color.Red, 3))
                using (Brush brush = new SolidBrush(Color.Lime))
                {
                    if (result.Found)
                    {
                        graphics.DrawRectangle(pen, maxLoc.X, maxLoc.Y, templateMat.Width, templateMat.Height);
                        graphics.FillEllipse(brush, maxLoc.X + templateMat.Width / 2 - 5, maxLoc.Y + templateMat.Height / 2 - 5, 10, 10);
                    }

                    debugBitmap.Save(debugPath, ImageFormat.Png);
                }

                result.DebugScreenshotPath = debugPath;

                if (!result.Found)
                {
                    result.Error = $"Template not found. Confidence={maxVal:0.000}, Threshold={minConfidence:0.000}";
                }

                return result;
            }
            catch (OpenCvSharpException ex)
            {
                result.Error = $"OpenCV error: {ex.Message}";
                return result;
            }
            catch (Exception ex)
            {
                result.Error = $"Unexpected error: {ex.Message}";
                return result;
            }
        }

        private static Mat BitmapToMat(Bitmap bitmap)
        {
            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Bmp);
            byte[] bytes = ms.ToArray();
            return Cv2.ImDecode(bytes, ImreadModes.Color);
        }
    }
}
