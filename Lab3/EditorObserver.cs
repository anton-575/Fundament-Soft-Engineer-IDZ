using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab3
{
    // Інтерфейс спостерігача
    public interface ITextObserver
    {
        void OnIntegerDetected(int number, string rawToken);
        void OnParagraphAdded(string filePath);
    }

    // Інтерфейс видавця
    public interface ITextSubject
    {
        void Attach(ITextObserver observer);
        void Detach(ITextObserver observer);
        void NotifyIntegerDetected(int number, string rawToken);
        void NotifyParagraphAdded(string filePath);
    }

    // Конкретний видавець аналізує текст редактора та відстежує нові абзаци
    public class DocumentEditorSubject : ITextSubject
    {
        private readonly List<ITextObserver> _observers = new List<ITextObserver>();
        private int _knownIntegerOccurrences;
        private int _lastLineCount;

        // Шукає цілі числа, відокремлені пробілами, початком/кінцем рядка або пунктуацією.
        // Виключаємо дробові числа поруч із цифрами такі як 3.14 або 2,5
        private static readonly Regex DelimitedIntRegex = new Regex(
            @"(?<=^|[\s\p{P}])(?<![.,])(?<num>\d+)(?![.,])(?=[\s\p{P}])",
            RegexOptions.Compiled | RegexOptions.Multiline);

        public void ResetState(string text)
        {
            _lastLineCount = CountLines(text);
            _knownIntegerOccurrences = CountDelimitedIntegers(text);
        }

        public void Attach(ITextObserver observer)
        {
            if (observer != null && !_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void Detach(ITextObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyIntegerDetected(int number, string rawToken)
        {
            foreach (var observer in _observers)
                observer.OnIntegerDetected(number, rawToken);
        }

        public void NotifyParagraphAdded(string filePath)
        {
            foreach (var observer in _observers)
                observer.OnParagraphAdded(filePath);
        }

        // Викликається при зміні тексту в редакторі
        public void ProcessTextChanged(string currentText, string currentFilePath)
        {
            int currentLineCount = CountLines(currentText);
            if (currentLineCount > _lastLineCount)
            {
                _lastLineCount = currentLineCount;
                NotifyParagraphAdded(currentFilePath);
            }
            else
            {
                _lastLineCount = currentLineCount;
            }

            var matches = DelimitedIntRegex.Matches(currentText);
            if (matches.Count > _knownIntegerOccurrences)
            {
                for (int i = _knownIntegerOccurrences; i < matches.Count; i++)
                {
                    string token = matches[i].Groups["num"].Value;
                    if (int.TryParse(token, out int parsed))
                    {
                        NotifyIntegerDetected(parsed, token);
                    }
                }
            }

            _knownIntegerOccurrences = matches.Count;
        }

        private static int CountDelimitedIntegers(string text)
        {
            return string.IsNullOrEmpty(text) ? 0 : DelimitedIntRegex.Matches(text).Count;
        }

        private static int CountLines(string text)
        {
            if (string.IsNullOrEmpty(text)) return 1;
            return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length;
        }
    }

    // Конкретний спостерігач: виводить повідомлення про ціле число та виконує автозбереження
    public class EditorNotificationObserver : ITextObserver
    {
        private readonly Func<string> _getText;
        private readonly Func<string> _getFilePath;
        private readonly Action<string> _ensureSavedFilePath;

        public EditorNotificationObserver(
            Func<string> getText,
            Func<string> getFilePath,
            Action<string> ensureSavedFilePath)
        {
            _getText = getText ?? throw new ArgumentNullException(nameof(getText));
            _getFilePath = getFilePath ?? throw new ArgumentNullException(nameof(getFilePath));
            _ensureSavedFilePath = ensureSavedFilePath ?? throw new ArgumentNullException(nameof(ensureSavedFilePath));
        }

        public void OnIntegerDetected(int number, string rawToken)
        {
            MessageBox.Show(
                $"Введено нове ціле число, що виокремлено пробільними символами, кінцем рядка, або знаками пунктуації: {rawToken}",
                "[Спостерігач: ціле число]",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public void OnParagraphAdded(string filePath)
        {
            _ensureSavedFilePath(filePath);
            string targetPath = _getFilePath();
            if (string.IsNullOrWhiteSpace(targetPath)) return;

            IFileFactory factory = FileFactoryResolver.GetFactory(targetPath);
            IFileSaver saver = factory.CreateSaver();
            saver.Save(targetPath, _getText());

            MessageBox.Show(
                $"Дані у файлі оновлено ({Path.GetFileName(targetPath)}).",
                "[Автозбереження]",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}