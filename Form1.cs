using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _cts;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtDirectory.Text = dialog.SelectedPath;
                }
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string directoryPath = txtDirectory.Text.Trim();
            string searchWord = txtWord.Text.Trim();

            if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
            {
                MessageBox.Show("Please enter or select a valid directory path.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(searchWord))
            {
                MessageBox.Show("Please enter a word to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ToggleUI(isRunning: true);
            txtReport.Clear();
            progressBar.Value = 0;
            lblPercentage.Text = "0%";
            lblStatus.Text = "Scanning directories...";

            _cts = new CancellationTokenSource();

            var progress = new Progress<(int percent, string currentFile)>(state =>
            {
                progressBar.Value = state.percent;
                lblPercentage.Text = $"{state.percent}%";
                lblStatus.Text = $"Analyzing: {state.currentFile}";
            });

            try
            {
                string report = await Task.Run(() => SearchWordInDirectoryAsync(directoryPath, searchWord, progress, _cts.Token));

                txtReport.Text = string.IsNullOrEmpty(report)
                    ? "No matches found in any files."
                    : report;

                lblStatus.Text = "Search completed.";
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Search cancelled.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error occurred.";
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                ToggleUI(isRunning: false);
            }
        }

        private async Task<string> SearchWordInDirectoryAsync(
            string rootPath,
            string word,
            IProgress<(int percent, string currentFile)> progress,
            CancellationToken token)
        {
            List<string> allFiles = GetAllFilesSafe(rootPath, token);
            int totalFiles = allFiles.Count;

            if (totalFiles == 0)
            {
                progress.Report((100, "None"));
                return "No files found in the selected directory.";
            }

            StringBuilder reportBuilder = new StringBuilder();
            string pattern = $@"\b{Regex.Escape(word)}\b";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);

            for (int i = 0; i < totalFiles; i++)
            {
                token.ThrowIfCancellationRequested();

                string filePath = allFiles[i];
                string fileName = Path.GetFileName(filePath);

                try
                {
                    string content = await File.ReadAllTextAsync(filePath, token);
                    int count = regex.Matches(content).Count;

                    if (count > 0)
                    {
                        reportBuilder.AppendLine($"File name: {fileName}");
                        reportBuilder.AppendLine($"File path: {filePath}");
                        reportBuilder.AppendLine($"Word occurrences: {count}");
                        reportBuilder.AppendLine(new string('-', 50));
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch
                {
                }

                int percent = (int)(((i + 1) * 100L) / totalFiles);
                progress.Report((percent, fileName));
            }

            return reportBuilder.ToString();
        }

        private List<string> GetAllFilesSafe(string rootPath, CancellationToken token)
        {
            List<string> files = new List<string>();
            Stack<string> dirs = new Stack<string>();
            dirs.Push(rootPath);

            while (dirs.Count > 0)
            {
                token.ThrowIfCancellationRequested();
                string currentDir = dirs.Pop();

                try
                {
                    files.AddRange(Directory.GetFiles(currentDir));
                    foreach (string subDir in Directory.GetDirectories(currentDir))
                    {
                        dirs.Push(subDir);
                    }
                }
                catch
                {
                }
            }

            return files;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            btnCancel.Enabled = false;
            lblStatus.Text = "Cancelling...";
        }

        private void ToggleUI(bool isRunning)
        {
            btnSearch.Enabled = !isRunning;
            btnBrowse.Enabled = !isRunning;
            txtDirectory.Enabled = !isRunning;
            txtWord.Enabled = !isRunning;
            btnCancel.Enabled = isRunning;
        }
    }
}
