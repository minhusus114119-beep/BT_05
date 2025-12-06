using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BT04B_02
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private bool isBold = false, isItalic = false, isUnderline = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load fonts system
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                toolStripComboBoxFont.Items.Add(font.Name);
            }

            // Font size list as specified
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                toolStripComboBoxSize.Items.Add(size.ToString());
            }

            // Default font & size
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBoxFont.Text = "Tahoma";
            toolStripComboBoxSize.Text = "14";

            UpdateWordCount();
        }

        private void tạoMớiToolStripMenuItem_Click(object sender, EventArgs e) => CreateNewDocument();
        private void toolStripButtonNew_Click(object sender, EventArgs e) => CreateNewDocument();

        private void CreateNewDocument()
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBoxFont.Text = "Tahoma";
            toolStripComboBoxSize.Text = "14";
            currentFilePath = null;
            UpdateWordCount();
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e) => OpenFile();
        private void toolStripButtonOpen_Click(object sender, EventArgs e) => OpenFile();

        private void OpenFile()
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;
                try
                {
                    if (filePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                        richTextBox1.LoadFile(filePath, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                    currentFilePath = filePath;
                    UpdateFontUI();
                    UpdateWordCount();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lưuNộiDungToolStripMenuItem_Click(object sender, EventArgs e) => SaveFile();
        private void toolStripButtonSave_Click(object sender, EventArgs e) => SaveFile();

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog1.FileName;
                }
                else
                {
                    return;
                }
            }

            try
            {
                if (currentFilePath.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateWordCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDlg = new FontDialog())
            {
                fontDlg.ShowColor = true;
                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.ShowHelp = true;

                if (fontDlg.ShowDialog() != DialogResult.Cancel)
                {
                    richTextBox1.SelectionFont = fontDlg.Font;
                    richTextBox1.SelectionColor = fontDlg.Color;
                    UpdateFontUI();
                }
            }
        }

        // Cập nhật ComboBox theo selection hiện tại
        private void UpdateFontUI()
        {
            if (richTextBox1.SelectionFont != null)
            {
                toolStripComboBoxFont.Text = richTextBox1.SelectionFont.FontFamily.Name;
                toolStripComboBoxSize.Text = richTextBox1.SelectionFont.Size.ToString();
                toolStripButtonBold.Checked = richTextBox1.SelectionFont.Bold;
                toolStripButtonItalic.Checked = richTextBox1.SelectionFont.Italic;
                toolStripButtonUnderline.Checked = richTextBox1.SelectionFont.Underline;
            }
        }

        // Handle combo changes
        private void toolStripComboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toolStripComboBoxFont.SelectedItem != null && toolStripComboBoxSize.SelectedItem != null)
            {
                string fontName = toolStripComboBoxFont.Text;
                float size = float.Parse(toolStripComboBoxSize.Text);
                Font current = richTextBox1.SelectionFont;
                FontStyle style = FontStyle.Regular;
                if (current != null) style = current.Style;

                richTextBox1.SelectionFont = new Font(fontName, size, style);
            }
        }

        private void toolStripComboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toolStripComboBoxFont.SelectedItem != null && toolStripComboBoxSize.SelectedItem != null)
            {
                string fontName = toolStripComboBoxFont.Text;
                float size = float.Parse(toolStripComboBoxSize.Text);
                Font current = richTextBox1.SelectionFont;
                FontStyle style = FontStyle.Regular;
                if (current != null) style = current.Style;

                richTextBox1.SelectionFont = new Font(fontName, size, style);
            }
        }

        // Bold, Italic, Underline
        private void toolStripButtonBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold, toolStripButtonBold.Checked);
        }

        private void toolStripButtonItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic, toolStripButtonItalic.Checked);
        }

        private void toolStripButtonUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline, toolStripButtonUnderline.Checked);
        }

        private void ToggleFontStyle(FontStyle style, bool enable)
        {
            Font current = richTextBox1.SelectionFont;
            if (current == null) return;

            FontStyle newStyle = current.Style;
            if (enable)
                newStyle |= style;
            else
                newStyle &= ~style;

            richTextBox1.SelectionFont = new Font(current, newStyle);
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateFontUI();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateWordCount();
        }

        private void UpdateWordCount()
        {
            string text = richTextBox1.Text.Trim();
            int wordCount = text.Length == 0 ? 0 : text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            toolStripStatusLabelWordCount.Text = $"Từ: {wordCount}";
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
