namespace WinFormsApp6
{
    partial class Form1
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblDirectory = new Label();
            txtDirectory = new TextBox();
            btnBrowse = new Button();
            lblWord = new Label();
            txtWord = new TextBox();
            btnSearch = new Button();
            btnCancel = new Button();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            lblPercentage = new Label();
            txtReport = new TextBox();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(30, 64, 175);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(650, 56);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Text = "Directory Word Search";

            lblDirectory.AutoSize = true;
            lblDirectory.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDirectory.Location = new Point(20, 72);
            lblDirectory.Text = "Directory Path:";

            txtDirectory.Font = new Font("Segoe UI", 9.5F);
            txtDirectory.Location = new Point(20, 94);
            txtDirectory.Name = "txtDirectory";
            txtDirectory.Size = new Size(505, 24);

            btnBrowse.BackColor = Color.FromArgb(226, 232, 240);
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBrowse.Location = new Point(535, 93);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(95, 26);
            btnBrowse.Text = "Browse...";
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.Click += btnBrowse_Click;

            lblWord.AutoSize = true;
            lblWord.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblWord.Location = new Point(20, 130);
            lblWord.Text = "Search Word:";

            txtWord.Font = new Font("Segoe UI", 9.5F);
            txtWord.Location = new Point(20, 152);
            txtWord.Name = "txtWord";
            txtWord.Size = new Size(390, 24);

            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(420, 150);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 28);
            btnSearch.Text = "Search";
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += btnSearch_Click;

            btnCancel.BackColor = Color.FromArgb(239, 68, 68);
            btnCancel.Enabled = false;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(535, 150);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 28);
            btnCancel.Text = "Cancel";
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += btnCancel_Click;

            progressBar.Location = new Point(20, 194);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(610, 20);
            progressBar.Style = ProgressBarStyle.Continuous;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(20, 220);
            lblStatus.Text = "Ready";

            lblPercentage.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPercentage.ForeColor = Color.FromArgb(37, 99, 235);
            lblPercentage.Location = new Point(550, 220);
            lblPercentage.Size = new Size(80, 18);
            lblPercentage.Text = "0%";
            lblPercentage.TextAlign = ContentAlignment.MiddleRight;

            txtReport.BackColor = Color.White;
            txtReport.Font = new Font("Consolas", 9.5F);
            txtReport.Location = new Point(20, 248);
            txtReport.Multiline = true;
            txtReport.Name = "txtReport";
            txtReport.ReadOnly = true;
            txtReport.ScrollBars = ScrollBars.Vertical;
            txtReport.Size = new Size(610, 240);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(650, 505);
            Controls.Add(txtReport);
            Controls.Add(lblPercentage);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnCancel);
            Controls.Add(btnSearch);
            Controls.Add(txtWord);
            Controls.Add(lblWord);
            Controls.Add(btnBrowse);
            Controls.Add(txtDirectory);
            Controls.Add(lblDirectory);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Practical Exam - Word Search";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblDirectory;
        private TextBox txtDirectory;
        private Button btnBrowse;
        private Label lblWord;
        private TextBox txtWord;
        private Button btnSearch;
        private Button btnCancel;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Label lblPercentage;
        private TextBox txtReport;
    }
}
