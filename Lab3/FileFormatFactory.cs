using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab3
{
    // Інтерфейси завантаження й збереження
    public interface IFileLoader
    {
        string Load(string filePath);
    }

    public interface IFileSaver
    {
        void Save(string filePath, string content);
    }

    // Інтерфейс Абстрактної фабрики - 2 методи
    public interface IFileFactory
    {
        IFileLoader CreateLoader();
        IFileSaver CreateSaver();
    }

    // Ієрархія завантажувачів
    public class TXTLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            return File.ReadAllText(filePath, Encoding.UTF8);
        }
    }

    public class HTMLLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            string html = File.ReadAllText(filePath, Encoding.UTF8);

            // Прибираємо декларативні та службові блоки разом із їхнім вмістом
            html = Regex.Replace(html, @"<!DOCTYPE[^>]*>", string.Empty, RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"<(head|script|style)[^>]*>.*?</\1>", string.Empty,
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Переноси <br> і межі абзаців <p> перетворюємо на переноси рядків
            html = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"<p[^>]*>", string.Empty, RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"</p\s*>", "\n", RegexOptions.IgnoreCase);

            // Прибираємо решту HTML-тегів
            html = Regex.Replace(html, @"<[^>]+>", string.Empty);

            // Декодуємо HTML-сутності ( , &, <, >, " тощо)
            html = WebUtility.HtmlDecode(html);

            // Нормалізуємо переноси рядків для редактора
            html = Regex.Replace(html, @"\r\n|\r|\n", Environment.NewLine);
            return html.Trim();
        }
    }

    public class BINLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            return Encoding.UTF8.GetString(bytes);
        }
    }

    // Ієрархія зберігачів
    public class TXTSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            File.WriteAllText(filePath, content, Encoding.UTF8);
        }
    }

    public class HTMLSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"uk\">");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset=\"UTF-8\">");
            sb.AppendLine("    <title>HTML Document</title>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            string[] lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    sb.AppendLine($"    <p>{WebUtility.HtmlEncode(line)}</p>");
            }

            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }

    public class BINSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(content);
            File.WriteAllBytes(filePath, bytes);
        }
    }

    // Конкретні фабрики
    public class TXTFactory : IFileFactory
    {
        public IFileLoader CreateLoader() => new TXTLoader();
        public IFileSaver CreateSaver() => new TXTSaver();
    }

    public class HTMLFactory : IFileFactory
    {
        public IFileLoader CreateLoader() => new HTMLLoader();
        public IFileSaver CreateSaver() => new HTMLSaver();
    }

    public class BINFactory : IFileFactory
    {
        public IFileLoader CreateLoader() => new BINLoader();
        public IFileSaver CreateSaver() => new BINSaver();
    }

    // Вибір фабрики за розширенням файлу
    public static class FileFactoryResolver
    {
        public static IFileFactory GetFactory(string filePath)
        {
            string ext = Path.GetExtension(filePath)?.ToLowerInvariant() ?? string.Empty;

            switch (ext)
            {
                case ".html":
                case ".htm":
                    return new HTMLFactory();
                case ".bin":
                    return new BINFactory();
                case ".txt":
                default:
                    return new TXTFactory();
            }
        }
    }
}