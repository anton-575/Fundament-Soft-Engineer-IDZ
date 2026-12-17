using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab3
{
    public partial class TextEditor : Form
    {
        private string currentFilePath = string.Empty;
        private static readonly HttpClient httpClient = new HttpClient();

        // Суб'єкт та спостерігач для відстеження цілих чисел і автозбереження при новому абзаці
        private readonly DocumentEditorSubject _editorSubject = new DocumentEditorSubject();
        private readonly EditorNotificationObserver _notificationObserver;
        // Прапорець вимикає реакцію спостерігача під час програмної зміни тексту
        private bool _isSuppressingObserver;

        public TextEditor()
        {
            InitializeComponent();

            // Створюємо спостерігача та підключаємо його до суб'єкта
            _notificationObserver = new EditorNotificationObserver(
                getText: () => source.Text,
                getFilePath: () => currentFilePath,
                ensureSavedFilePath: EnsureAutoSavePath);

            _editorSubject.Attach(_notificationObserver);
            // Підписуємось на зміну тексту в полі редагування
            source.TextChanged += source_TextChanged;

            UpdateFileNameDisplay();
            // Синхронізуємо початковий стан лічильників із текстом поля
            _editorSubject.ResetState(source.Text);
        }

        // Задає шлях autosave.txt, якщо файл ще не зберігався на диск
        private void EnsureAutoSavePath(string filePath)
        {
            if (!string.IsNullOrWhiteSpace(filePath) && filePath != "NewFile.txt")
                return;

            currentFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "autosave.txt");
            UpdateFileNameDisplay();
        }

        // Змінює текст без спрацьовування спостерігача й оновлює базовий стан лічильників
        private void SetEditorTextSilent(string newText)
        {
            _isSuppressingObserver = true;
            try
            {
                source.Text = newText;
            }
            finally
            {
                _isSuppressingObserver = false;
                _editorSubject.ResetState(source.Text);
            }
        }

        // Передає поточний текст і шлях файлу суб'єкту при зміні вмісту поля
        private void source_TextChanged(object sender, EventArgs e)
        {
            if (_isSuppressingObserver) return;
            _editorSubject.ProcessTextChanged(source.Text, currentFilePath);
        }

        private void UpdateFileNameDisplay()
        {
            filenameLabel.Visible = filenameTextBox.Visible = true;
            filenameTextBox.Text = string.IsNullOrEmpty(currentFilePath) ? string.Empty : Path.GetFileName(currentFilePath);
        }

        #region ZNU News Downloader

        private async void loadNewsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int newsLimit;
            using (NewsInputDialog dialog = new NewsInputDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                newsLimit = dialog.InputValue;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                if (!httpClient.DefaultRequestHeaders.Contains("User-Agent"))
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

                string htmlContent = await httpClient.GetStringAsync("https://www.znu.edu.ua/cms/index.php?action=news/view&start=0&site_id=27&lang=ukr");
                string parsedNews = ExtractNews(htmlContent, newsLimit);

                if (string.IsNullOrWhiteSpace(parsedNews))
                {
                    MessageBox.Show("Не вдалося знайти новини на сторінці.", "Loading news ZNU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Вставляємо новини без виклику спостерігача на кожен рядок і число
                SetEditorTextSilent(parsedNews);

                currentFilePath = "ZNU-news.txt";
                UpdateFileNameDisplay();

                MessageBox.Show($"Успішно завантажено {newsLimit} новин.", "Loading news ZNU", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Loading news ZNU", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private string ExtractNews(string html, int limit)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"[Новини ЗНУ]: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n");

            var matches = Regex.Matches(html, @"<a\s+[^>]*href=[""']([^""']*action=news/view_details[^""']*)[""'][^>]*>(.*?)</a>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            int count = 0;
            HashSet<string> addedTitles = new HashSet<string>();

            foreach (Match match in matches)
            {
                if (count >= limit) break;
                string rawTitle = match.Groups[2].Value;

                if (rawTitle.Contains("<img") || rawTitle.Contains("<i ")) continue;

                string title = CleanHtml(rawTitle);
                if (string.IsNullOrWhiteSpace(title) || title.Length < 8 || !addedTitles.Add(title)) continue;

                int titleIndex = match.Index + match.Length;
                string htmlAfterTitle = html.Substring(titleIndex, Math.Min(1200, html.Length - titleIndex));

                string annotation = "Анотація відсутня.";
                Match annotationMatch = Regex.Match(htmlAfterTitle, @"^(.*?)(?=\d+\s+переглядів|\d{2}\.\d{2}\.\d{4}|</div>)", RegexOptions.Singleline | RegexOptions.IgnoreCase);

                if (annotationMatch.Success)
                {
                    string cleanText = CleanHtml(annotationMatch.Groups[1].Value);
                    if (cleanText.Length > 10) annotation = cleanText;
                }

                count++;
                sb.AppendLine($"{count}. {title.ToUpper()}\n{annotation}\n");
            }

            return sb.ToString();
        }

        private string CleanHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            string noHtml = Regex.Replace(input, @"<[^>]+>|&nbsp;", " ");
            return Regex.Replace(WebUtility.HtmlDecode(noHtml), @"\s+", " ").Trim();
        }

        #endregion

        #region File Menu Operations

        // Фільтр доступних форматів для діалогів відкриття та збереження
        private const string SupportedFileFilter =
            "All supported (*.txt;*.html;*.bin)|*.txt;*.html;*.bin|" +
            "Text files (*.txt)|*.txt|" +
            "HTML files (*.html)|*.html|" +
            "Binary files (*.bin)|*.bin|" +
            "All files (*.*)|*.*";

        // Очищає редактор і скидає шлях до нового незбереженого файлу
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Очищаємо поле без спрацьовування автозбереження та скидаємо лічильники
            SetEditorTextSilent(string.Empty);
            currentFilePath = "NewFile.txt";
            UpdateFileNameDisplay();
        }

        // Відкриває файл через фабрику відповідного формату та завантажує текст
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = SupportedFileFilter })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = dialog.FileName;
                    UpdateFileNameDisplay();

                    // Підбираємо фабрику за розширенням і створюємо потрібний завантажувач
                    IFileFactory factory = FileFactoryResolver.GetFactory(currentFilePath);
                    IFileLoader loader = factory.CreateLoader();
                    // Завантажуємо вміст файлу без зайвих сповіщень на наявні числа й рядки
                    SetEditorTextSilent(loader.Load(currentFilePath));
                }
            }
        }

        // Зберігає поточний файл; для нового файлу перемикає на "Save As"
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || currentFilePath == "NewFile.txt")
            {
                saveAsToolStripMenuItem_Click(sender, e);
                return;
            }

            // Отримуємо зберігач під поточний формат і записуємо вміст редактора
            IFileFactory factory = FileFactoryResolver.GetFactory(currentFilePath);
            IFileSaver saver = factory.CreateSaver();
            saver.Save(currentFilePath, source.Text);
        }

        // Вибирає шлях збереження та записує файл через фабрику обраного формату
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = SupportedFileFilter,
                FileName = string.IsNullOrEmpty(currentFilePath)
                    ? "NewFile.txt"
                    : Path.GetFileName(currentFilePath),
                DefaultExt = "txt",
                AddExtension = true
            })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = dialog.FileName;
                    UpdateFileNameDisplay();

                    IFileFactory factory = FileFactoryResolver.GetFactory(currentFilePath);
                    IFileSaver saver = factory.CreateSaver();
                    saver.Save(currentFilePath, source.Text);
                }
            }
        }

        // Закриває програму
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        #endregion

        #region Edit Menu Operations

        private void undoToolStripMenuItem_Click(object sender, EventArgs e) { if (source.CanUndo) source.Undo(); }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e) => source.Cut();
        private void copyToolStripMenuItem_Click(object sender, EventArgs e) => source.Copy();
        private void pasteToolStripMenuItem_Click(object sender, EventArgs e) => source.Paste();
        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e) => source.SelectAll();

        private void removeExtraSpaces_Click(object sender, EventArgs e)
        {
            var cleanLines = Regex.Replace(source.Text, @"[ \t]+", " ")
                                  .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                                  .Select(line => line.Trim())
                                  .Where(line => !string.IsNullOrWhiteSpace(line));

            // Записуємо очищений текст без хибних спрацьовувань спостерігача
            SetEditorTextSilent(string.Join(Environment.NewLine, cleanLines));
            MessageBox.Show("Зайві пробіли та порожні рядки видалено!", "[Очищення]:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void changeSelectedCase_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(source.SelectedText))
            {
                MessageBox.Show("Помилка! Виділіть фрагмент тексту для зміни регістру.", "[Редагування]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            source.SelectedText = new string(source.SelectedText.Select(c => char.IsUpper(c) ? char.ToLower(c) : char.IsLower(c) ? char.ToUpper(c) : c).ToArray());
        }

        #endregion

        #region Regex Operations

        private void findFirstFullName_Click(object sender, EventArgs e)
        {
            Match match = Regex.Match(source.Text, @"\b[A-ZА-ЯІЇЄҐ][a-zа-яіїєґ']*\s[A-ZА-ЯІЇЄҐ][a-zа-яіїєґ']*\b");
            ShowRegexMatch(match, $"Знайдено перше ім'я та прізвище: \"{match.Value}\"", "Ім'я та прізвище не знайдено.");
        }

        private void findInitials_Click(object sender, EventArgs e)
        {
            Match match = Regex.Match(source.Text, @"\b[A-ZА-ЯІЇЄҐ][a-zа-яіїєґ']*\s[A-ZА-ЯІЇЄҐ]\.[A-ZА-ЯІЇЄҐ]\.");
            ShowRegexMatch(match, $"Знайдено прізвище з ініціалами: \"{match.Value}\"", "Прізвище з ініціалами не знайдено.");
        }

        private void findAllEmails_Click(object sender, EventArgs e)
        {
            var matches = Regex.Matches(source.Text, @"\b[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\b").Cast<Match>().Select(m => m.Value).Distinct().ToList();
            if (matches.Any())
                MessageBox.Show($"Знайдено коректні Email-адреси ({matches.Count} унікальних):\n\n{string.Join("\n", matches)}", "[Regex Пошук]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Коректні Email-адреси не знайдено.", "[Regex Пошук]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowRegexMatch(Match match, string successMsg, string failMsg)
        {
            if (match.Success)
            {
                source.Select(match.Index, match.Length);
                source.Focus();
                MessageBox.Show(successMsg, "[Regex Пошук]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(failMsg, "[Regex Пошук]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Word Analysis Operations

        private void findTop10LongestWords_Click(object sender, EventArgs e)
        {
            var words = Regex.Matches(source.Text, @"\b[a-zA-Zа-яА-ЯіІїЇєЄґҐ'’'-]+\b")
                             .Cast<Match>()
                             .Select(m => m.Value)
                             .Where(w => w.Any(char.IsLetter))
                             .Distinct(StringComparer.OrdinalIgnoreCase)
                             .OrderByDescending(w => w.Length)
                             .Take(10)
                             .ToList();

            if (words.Any())
                MessageBox.Show($"10 найдовших слів у тексті:\n\n{string.Join("\n", words.Select((w, i) => $"{i + 1}. {w} ({w.Length} букв)"))}", "[Аналіз слів]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("У тексті не знайдено слів.", "[Аналіз слів]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void findUniqueWords_Click(object sender, EventArgs e)
        {
            var wordGroups = Regex.Matches(source.Text, @"\b[a-zA-Zа-яА-ЯіІїЇєЄґҐ'’'-]+\b")
                                  .Cast<Match>()
                                  .Select(m => m.Value.ToLower())
                                  .GroupBy(w => w)
                                  .Where(g => g.Count() == 1)
                                  .Select(g => g.Key)
                                  .ToList();

            if (wordGroups.Any())
            {
                string preview = string.Join(", ", wordGroups.Take(25));
                string extra = wordGroups.Count > 25 ? $"\n... та ще {wordGroups.Count - 25} слів." : "";
                MessageBox.Show($"Знайдено унікальних слів (зустрічаються 1 раз): {wordGroups.Count}\n\nПриклад:\n{preview}{extra}", "[Аналіз слів]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Слів, що зустрічаються лише 1 раз, не знайдено.", "[Аналіз слів]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Statistics Operations

        private void textInfo_Click(object sender, EventArgs e)
        {
            string content = source.Text;
            double fileSizeKb = (!string.IsNullOrEmpty(currentFilePath) && File.Exists(currentFilePath))
                ? new FileInfo(currentFilePath).Length / 1024.0
                : Encoding.UTF8.GetByteCount(content) / 1024.0;

            string[] lines = source.Lines;
            int emptyLinesCount = lines.Count(string.IsNullOrWhiteSpace);

            const string vowelsLatin = "aeiouyAEIOUY";
            const string vowelsCyrillic = "аеєиіїоуюяАЕЄИІЇОУЮЯ";

            int latinVowels = content.Count(c => vowelsLatin.Contains(c));
            int latinLetters = content.Count(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));
            int cyrillicVowels = content.Count(c => vowelsCyrillic.Contains(c));
            int cyrillicLetters = content.Count(c => (c >= 'а' && c <= 'я') || (c >= 'А' && c <= 'Я') || "ґєіїҐЄІЇ".Contains(c));

            string statsResult = $"[Загальна інформація]:\n" +
                                 $"Розмір файлу: {fileSizeKb:F2} КБ\n" +
                                 $"Кількість символів: {content.Length}\n" +
                                 $"Абзаців: {lines.Length - emptyLinesCount}\n" +
                                 $"Порожніх рядків: {emptyLinesCount}\n" +
                                 $"Авторських сторінок: {content.Length / 1800.0:F2}\n\n" +
                                 $"[Кількість літер]:\n" +
                                 $"Кирилиця: {cyrillicLetters} (Голосні: {cyrillicVowels}, Приголосні: {cyrillicLetters - cyrillicVowels})\n" +
                                 $"Латиниця: {latinLetters} (Голосні: {latinVowels}, Приголосні: {latinLetters - latinVowels})\n\n" +
                                 $"[Інші символи]:\n" +
                                 $"Цифри: {content.Count(char.IsDigit)}\n" +
                                 $"Знаки пунктуації: {content.Count(char.IsPunctuation)}\n" +
                                 $"Спеціальні символи: {content.Count(char.IsSymbol)}";

            MessageBox.Show(statsResult, "[Статистика тексту]:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region About Operations

        private void aboutProgramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Текстовий редактор\n\nПрограма підтримує редагування тексту, розширене збирання статистики, Regex-пошук, аналіз слів та завантаження новин з сайту ЗНУ.", "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        private void TextEditor_Load(object sender, EventArgs e)
        {
            foreach (var item in menuStrip1.Items.OfType<ToolStripMenuItem>())
            {
                if (item.DropDown is ToolStripDropDownMenu dropDown)
                {
                    dropDown.ShowImageMargin = false;
                    dropDown.ShowCheckMargin = false;
                }
            }
        }
    }

    public class NewsInputDialog : Form
    {
        private CustomNumericUpDown numericInput;
        private Button btnOk, btnCancel;
        private Label labelPrompt;

        public int InputValue => (int)numericInput.Value;

        public NewsInputDialog()
        {
            InitializeComponent();

            if (numericInput.Controls.Count > 0)
                numericInput.Controls[0].Visible = false;
        }

        private void InitializeComponent()
        {
            labelPrompt = new Label { AutoSize = true, Location = new Point(12, 12), Text = "Введіть кількість новини\nдля завантаження [від 1 до 10]:" };
            numericInput = new CustomNumericUpDown { Location = new Point(15, 48), Minimum = 1, Maximum = 10, Value = 1, Size = new Size(70, 25) };
            btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(95, 48), Size = new Size(60, 25), Text = "ОК" };
            btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(160, 48), Size = new Size(70, 25), Text = "Відмінити" };

            ((System.ComponentModel.ISupportInitialize)numericInput).BeginInit();
            SuspendLayout();

            ClientSize = new Size(245, 90);
            Controls.AddRange(new Control[] { labelPrompt, numericInput, btnOk, btnCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Loading news ZNU";
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            ((System.ComponentModel.ISupportInitialize)numericInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }

    public class CustomNumericUpDown : NumericUpDown
    {
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (e is HandledMouseEventArgs hme) hme.Handled = true;
        }
    }
}