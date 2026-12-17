namespace Lab3
{
    partial class TextEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            loadNewsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            undoToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            cutToolStripMenuItem = new ToolStripMenuItem();
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            selectAllToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            cleanSpacesToolStripMenuItem = new ToolStripMenuItem();
            changeSelectedCaseToolStripMenuItem = new ToolStripMenuItem();
            regexToolStripMenuItem = new ToolStripMenuItem();
            findFirstFullNameToolStripMenuItem = new ToolStripMenuItem();
            findInitialsToolStripMenuItem = new ToolStripMenuItem();
            findAllEmailsToolStripMenuItem = new ToolStripMenuItem();
            statisticsToolStripMenuItem = new ToolStripMenuItem();
            showStatsToolStripMenuItem = new ToolStripMenuItem();
            top10LongestWordsToolStripMenuItem = new ToolStripMenuItem();
            uniqueWordsToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            aboutProgramToolStripMenuItem = new ToolStripMenuItem();
            filenameTextBox = new ToolStripTextBox();
            filenameLabel = new ToolStripLabel();
            source = new RichTextBox();

            menuStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, regexToolStripMenuItem, statisticsToolStripMenuItem, aboutToolStripMenuItem, filenameTextBox, filenameLabel });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(684, 25);
            menuStrip1.TabIndex = 0;

            // fileToolStripMenuItem
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, loadNewsToolStripMenuItem, toolStripSeparator4, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 21);
            fileToolStripMenuItem.Text = "File";

            // newToolStripMenuItem
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Size = new Size(174, 22);
            newToolStripMenuItem.Text = "New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;

            // openToolStripMenuItem
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(174, 22);
            openToolStripMenuItem.Text = "Open...";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;

            // saveToolStripMenuItem
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(174, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;

            // saveAsToolStripMenuItem
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(174, 22);
            saveAsToolStripMenuItem.Text = "Save As...";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;

            // toolStripSeparator1
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(171, 6);

            // loadNewsToolStripMenuItem
            loadNewsToolStripMenuItem.Name = "loadNewsToolStripMenuItem";
            loadNewsToolStripMenuItem.Size = new Size(174, 22);
            loadNewsToolStripMenuItem.Text = "Loading news ZNU";
            loadNewsToolStripMenuItem.Click += loadNewsToolStripMenuItem_Click;

            // toolStripSeparator4
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(171, 6);

            // exitToolStripMenuItem
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(174, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;

            // editToolStripMenuItem
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { undoToolStripMenuItem, toolStripSeparator2, cutToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, selectAllToolStripMenuItem, toolStripSeparator3, cleanSpacesToolStripMenuItem, changeSelectedCaseToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 21);
            editToolStripMenuItem.Text = "Edit";

            // undoToolStripMenuItem
            undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            undoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undoToolStripMenuItem.Size = new Size(187, 22);
            undoToolStripMenuItem.Text = "Undo";
            undoToolStripMenuItem.Click += undoToolStripMenuItem_Click;

            // toolStripSeparator2
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(184, 6);

            // cutToolStripMenuItem
            cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            cutToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
            cutToolStripMenuItem.Size = new Size(187, 22);
            cutToolStripMenuItem.Text = "Cut";
            cutToolStripMenuItem.Click += cutToolStripMenuItem_Click;

            // copyToolStripMenuItem
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            copyToolStripMenuItem.Size = new Size(187, 22);
            copyToolStripMenuItem.Text = "Copy";
            copyToolStripMenuItem.Click += copyToolStripMenuItem_Click;

            // pasteToolStripMenuItem
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            pasteToolStripMenuItem.Size = new Size(187, 22);
            pasteToolStripMenuItem.Text = "Paste";
            pasteToolStripMenuItem.Click += pasteToolStripMenuItem_Click;

            // selectAllToolStripMenuItem
            selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            selectAllToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            selectAllToolStripMenuItem.Size = new Size(187, 22);
            selectAllToolStripMenuItem.Text = "Select All";
            selectAllToolStripMenuItem.Click += selectAllToolStripMenuItem_Click;

            // toolStripSeparator3
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(184, 6);

            // cleanSpacesToolStripMenuItem
            cleanSpacesToolStripMenuItem.Name = "cleanSpacesToolStripMenuItem";
            cleanSpacesToolStripMenuItem.Size = new Size(187, 22);
            cleanSpacesToolStripMenuItem.Text = "Clean Extra Spaces";
            cleanSpacesToolStripMenuItem.Click += removeExtraSpaces_Click;

            // changeSelectedCaseToolStripMenuItem
            changeSelectedCaseToolStripMenuItem.Name = "changeSelectedCaseToolStripMenuItem";
            changeSelectedCaseToolStripMenuItem.Size = new Size(187, 22);
            changeSelectedCaseToolStripMenuItem.Text = "Invert Case (Selected)";
            changeSelectedCaseToolStripMenuItem.Click += changeSelectedCase_Click;

            // regexToolStripMenuItem
            regexToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { findFirstFullNameToolStripMenuItem, findInitialsToolStripMenuItem, findAllEmailsToolStripMenuItem });
            regexToolStripMenuItem.Name = "regexToolStripMenuItem";
            regexToolStripMenuItem.Size = new Size(51, 21);
            regexToolStripMenuItem.Text = "Regex";

            // findFirstFullNameToolStripMenuItem
            findFirstFullNameToolStripMenuItem.Name = "findFirstFullNameToolStripMenuItem";
            findFirstFullNameToolStripMenuItem.Size = new Size(210, 22);
            findFirstFullNameToolStripMenuItem.Text = "Find First Name & Surname";
            findFirstFullNameToolStripMenuItem.Click += findFirstFullName_Click;

            // findInitialsToolStripMenuItem
            findInitialsToolStripMenuItem.Name = "findInitialsToolStripMenuItem";
            findInitialsToolStripMenuItem.Size = new Size(210, 22);
            findInitialsToolStripMenuItem.Text = "Find Name with Initials";
            findInitialsToolStripMenuItem.Click += findInitials_Click;

            // findAllEmailsToolStripMenuItem
            findAllEmailsToolStripMenuItem.Name = "findAllEmailsToolStripMenuItem";
            findAllEmailsToolStripMenuItem.Size = new Size(210, 22);
            findAllEmailsToolStripMenuItem.Text = "Find All Email Addresses";
            findAllEmailsToolStripMenuItem.Click += findAllEmails_Click;

            // statisticsToolStripMenuItem
            statisticsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { showStatsToolStripMenuItem, top10LongestWordsToolStripMenuItem, uniqueWordsToolStripMenuItem });
            statisticsToolStripMenuItem.Name = "statisticsToolStripMenuItem";
            statisticsToolStripMenuItem.Size = new Size(65, 21);
            statisticsToolStripMenuItem.Text = "Statistics";

            // showStatsToolStripMenuItem
            showStatsToolStripMenuItem.Name = "showStatsToolStripMenuItem";
            showStatsToolStripMenuItem.ShortcutKeys = Keys.F5;
            showStatsToolStripMenuItem.Size = new Size(195, 22);
            showStatsToolStripMenuItem.Text = "Text Info";
            showStatsToolStripMenuItem.Click += textInfo_Click;

            // top10LongestWordsToolStripMenuItem
            top10LongestWordsToolStripMenuItem.Name = "top10LongestWordsToolStripMenuItem";
            top10LongestWordsToolStripMenuItem.Size = new Size(195, 22);
            top10LongestWordsToolStripMenuItem.Text = "Top 10 Longest Words";
            top10LongestWordsToolStripMenuItem.Click += findTop10LongestWords_Click;

            // uniqueWordsToolStripMenuItem
            uniqueWordsToolStripMenuItem.Name = "uniqueWordsToolStripMenuItem";
            uniqueWordsToolStripMenuItem.Size = new Size(195, 22);
            uniqueWordsToolStripMenuItem.Text = "Once words";
            uniqueWordsToolStripMenuItem.Click += findUniqueWords_Click;

            // aboutToolStripMenuItem
            aboutToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutProgramToolStripMenuItem });
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(52, 21);
            aboutToolStripMenuItem.Text = "About";

            // aboutProgramToolStripMenuItem
            aboutProgramToolStripMenuItem.Name = "aboutProgramToolStripMenuItem";
            aboutProgramToolStripMenuItem.Size = new Size(156, 22);
            aboutProgramToolStripMenuItem.Text = "About Program";
            aboutProgramToolStripMenuItem.Click += aboutProgramToolStripMenuItem_Click;

            // filenameTextBox
            filenameTextBox.Alignment = ToolStripItemAlignment.Right;
            filenameTextBox.BorderStyle = BorderStyle.None;
            filenameTextBox.Margin = new Padding(0, 4, 8, 1);
            filenameTextBox.Name = "filenameTextBox";
            filenameTextBox.ReadOnly = true;
            filenameTextBox.ShortcutsEnabled = false;
            filenameTextBox.Size = new Size(158, 16);

            // filenameLabel
            filenameLabel.Alignment = ToolStripItemAlignment.Right;
            filenameLabel.Margin = new Padding(0, 2, 4, 0);
            filenameLabel.Name = "filenameLabel";
            filenameLabel.Size = new Size(61, 19);
            filenameLabel.Text = "File name:";

            // source
            source.BorderStyle = BorderStyle.None;
            source.Dock = DockStyle.Fill;
            source.Font = new Font("Consolas", 11F);
            source.Location = new Point(0, 25);
            source.Margin = new Padding(3, 2, 3, 2);
            source.Name = "source";
            source.Size = new Size(684, 336);
            source.TabIndex = 1;
            source.Text = "";

            // TextEditor
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 361);
            Controls.Add(source);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(422, 250);
            Name = "TextEditor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Text Editor";
            Load += TextEditor_Load;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem loadNewsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem cutToolStripMenuItem;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;
        private ToolStripMenuItem selectAllToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem cleanSpacesToolStripMenuItem;
        private ToolStripMenuItem changeSelectedCaseToolStripMenuItem;
        private ToolStripMenuItem regexToolStripMenuItem;
        private ToolStripMenuItem findFirstFullNameToolStripMenuItem;
        private ToolStripMenuItem findInitialsToolStripMenuItem;
        private ToolStripMenuItem findAllEmailsToolStripMenuItem;
        private ToolStripMenuItem statisticsToolStripMenuItem;
        private ToolStripMenuItem showStatsToolStripMenuItem;
        private ToolStripMenuItem top10LongestWordsToolStripMenuItem;
        private ToolStripMenuItem uniqueWordsToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem aboutProgramToolStripMenuItem;
        private ToolStripLabel filenameLabel;
        private RichTextBox source;
        private ToolStripTextBox filenameTextBox;
    }
}