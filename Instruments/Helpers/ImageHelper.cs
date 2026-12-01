using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Instruments.Helpers
{
    public static class ImageHelper
    {
        public const int MaxWidth = 300;
        public const int MaxHeight = 200;
        public const string PlaceholderName = "picture.png";

        public static readonly string ImagesFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        // Для каталога: никогда не бросает исключение, чтобы одно битое фото не ломало весь список
        public static ImageSource Load(string photoPath)
        {
            string fullPath = string.IsNullOrEmpty(photoPath)
                ? null
                : Path.Combine(ImagesFolder, photoPath);

            if (fullPath == null || !File.Exists(fullPath))
            {
                fullPath = Path.Combine(ImagesFolder, PlaceholderName);
            }

            try
            {
                return LoadFromFile(fullPath);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static BitmapImage LoadFromFile(string fullPath)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;   // прочитать и сразу отпустить файл
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.EndInit();
            return bitmap;
        }

        // Уменьшает фото до 300x200 (с сохранением пропорций), кладёт в папку Images
        // и возвращает имя нового файла, которое сохраняется в БД
        public static string SaveResized(string sourcePath)
        {
            BitmapSource source = LoadFromFile(sourcePath);

            double scale = Math.Min(1.0, Math.Min(
                (double)MaxWidth / source.PixelWidth,
                (double)MaxHeight / source.PixelHeight));

            BitmapSource result = source;
            if (scale < 1.0)
            {
                result = new TransformedBitmap(source, new ScaleTransform(scale, scale));
            }

            bool isPng = string.Equals(Path.GetExtension(sourcePath), ".png",
                StringComparison.OrdinalIgnoreCase);

            BitmapEncoder encoder;
            if (isPng)
            {
                encoder = new PngBitmapEncoder();
            }
            else
            {
                encoder = new JpegBitmapEncoder { QualityLevel = 90 };
            }

            encoder.Frames.Add(BitmapFrame.Create(result));

            Directory.CreateDirectory(ImagesFolder);

            // Уникальное имя: новые фото не затирают старые и не конфликтуют по имени
            string fileName = Guid.NewGuid().ToString("N") + (isPng ? ".png" : ".jpg");

            using (FileStream stream = File.Create(Path.Combine(ImagesFolder, fileName)))
            {
                encoder.Save(stream);
            }

            return fileName;
        }

        public static void Delete(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return;
            }

            // GetFileName отрезает любые пути: удалять можно только файлы из папки Images
            string safeName = Path.GetFileName(fileName);

            // Заглушку удалять нельзя
            if (string.Equals(safeName, PlaceholderName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string fullPath = Path.Combine(ImagesFolder, safeName);

            try
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (IOException)
            {
                // Файл занят: это не должно ломать сохранение или удаление товара
            }
        }
    }
}
