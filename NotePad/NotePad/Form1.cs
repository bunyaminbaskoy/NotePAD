using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NotePad
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private bool isModified = false;

        public Form1()
        {
            InitializeComponent();
            UpdateStatusBar();
        }

        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveBeforeNew())
            {
                richTextBox1.Clear();
                currentFilePath = null;
                isModified = false;
                this.Text = "Not Defteri";
                UpdateStatusBar();
            }
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckSaveBeforeNew())
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        richTextBox1.Text = File.ReadAllText(openFileDialog1.FileName, Encoding.UTF8);
                        currentFilePath = openFileDialog1.FileName;
                        isModified = false;
                        this.Text = "Not Defteri - " + Path.GetFileName(currentFilePath);
                        UpdateStatusBar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya açılırken hata oluştu: " + ex.Message, "Hata", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                farklıKaydetToolStripMenuItem_Click(sender, e);
            }
            else
            {
                SaveFile(currentFilePath);
            }
        }

        private void farklıKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveFile(saveFileDialog1.FileName);
                currentFilePath = saveFileDialog1.FileName;
                this.Text = "Not Defteri - " + Path.GetFileName(currentFilePath);
            }
        }

        private void SaveFile(string filePath)
        {
            try
            {
                File.WriteAllText(filePath, richTextBox1.Text, Encoding.UTF8);
                isModified = false;
                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilirken hata oluştu: " + ex.Message, "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void geriAlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanUndo)
            {
                richTextBox1.Undo();
            }
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.Cut();
            }
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.Copy();
            }
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                richTextBox1.Paste();
            }
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectedText = "";
            }
        }

        private void tümünüSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void tarihSaatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectionStart = richTextBox1.SelectionStart;
            string dateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            richTextBox1.Text = richTextBox1.Text.Insert(selectionStart, dateTime);
            richTextBox1.SelectionStart = selectionStart + dateTime.Length;
            richTextBox1.Focus();
        }

        private void sözcükKaydırmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = sözcükKaydırmaToolStripMenuItem.Checked;
        }

        private void yazıTipiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
            }
        }

        private void durumÇubuğuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip1.Visible = durumÇubuğuToolStripMenuItem.Checked;
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Defteri v1.0\n\nBasit bir metin düzenleme uygulaması.\n\n" +
                "Özellikler:\n" +
                "- Dosya açma/kaydetme\n" +
                "- Metin düzenleme (Kes, Kopyala, Yapıştır)\n" +
                "- Yazı tipi değiştirme\n" +
                "- Sözcük kaydırma\n" +
                "- Durum çubuğu", 
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            isModified = true;
            UpdateStatusBar();
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            int line = richTextBox1.GetLineFromCharIndex(richTextBox1.SelectionStart) + 1;
            int column = richTextBox1.SelectionStart - richTextBox1.GetFirstCharIndexFromLine(line - 1) + 1;
            int totalLines = richTextBox1.Lines.Length;
            int totalChars = richTextBox1.TextLength;

            string status = $"Satır: {line}, Sütun: {column}";
            if (isModified)
            {
                status += " (Değiştirildi)";
            }

            toolStripStatusLabel1.Text = status;
        }

        private bool CheckSaveBeforeNew()
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Değişiklikler kaydedilmedi. Kaydetmek ister misiniz?",
                    "Not Defteri",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    kaydetToolStripMenuItem_Click(null, null);
                    return !isModified;
                }
                else if (result == DialogResult.Cancel)
                {
                    return false;
                }
            }
            return true;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!CheckSaveBeforeNew())
            {
                e.Cancel = true;
            }
        }
    }
}
