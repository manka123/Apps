using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Notepad
{
    public partial class Form1 : Form
    {
        private int stringPosition = 0;
        int opened = 0;
        private bool savestatefirst = false;
        private bool savestatebase = false;
        private string currenttext = string.Empty;
        private bool savingproccess = false;

        private string currentfilepath = "";

        public Form1()
        {
            InitializeComponent();
            this.Text = "Новый файл";
            // savefiledialog
            saveFileDialog1.Filter = "Текстовые файлы (*.rtf)|*.rtf";
            saveFileDialog1.DefaultExt = ".rtf";
            // openfiledialog
            openFileDialog1.Filter = "Текстовые файлы (*.rtf)|*.rtf";
            // fontdialog
            fontDialog1.ShowApply = true;
            fontDialog1.ShowColor = true;
        } 

        private string NameProcessor(string filename)
        {
            string currentname = filename;
            string fileNameOnly = Path.GetFileName(currentname);
            return fileNameOnly; 
        }

        private void SaveTextToFileStream(string filename)
        {
            using (StreamWriter writer = new StreamWriter(currentfilepath, false))
            {
                writer.Write(currenttext);
                writer.Close();
            }
            this.Text = NameProcessor(filename);
        }

        private void toolStripStatusLabel2_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            currenttext = richTextBox1.Rtf;
            savestatebase = false;
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog(this);
        }

        private void OkPressed(object sender, CancelEventArgs e)
        {
            Stream openedfile = openFileDialog1.OpenFile();
            this.Text = NameProcessor(openFileDialog1.FileName);
            currentfilepath = openFileDialog1.FileName;
            StreamReader readedfile = new StreamReader(openedfile);
            richTextBox1.Rtf = readedfile.ReadToEnd();
            currenttext = readedfile.ReadToEnd();
            savestatefirst = true;
            savestatebase = true;
            readedfile.Close();

        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            savestatefirst = false;
            savestatebase = false;
            currenttext = richTextBox1.Rtf;
            this.Text = "Новый файл";

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (savestatebase == false)
            {
                using (var dialog = new CloseForm())
                {
                    DialogResult result = dialog.ShowDialog();
                    if (result == DialogResult.Yes)
                    {
                        if (savestatefirst  == false)
                        {
                            saveFileDialog1.FileName = this.Text;
                            saveFileDialog1.ShowDialog();
                        }
                        else
                        {
                            SaveTextToFileStream(currentfilepath);
                        }
                    }
                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                    }
                    }

                }
            }
        

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (savestatefirst == false) 
            {
                saveFileDialog1.FileName = this.Text;
                saveFileDialog1.ShowDialog();
            }
            else
            {
                SaveTextToFileStream(currentfilepath);
            }
        }

        private void SaveOk(object sender, CancelEventArgs e)
        {
                currentfilepath = saveFileDialog1.FileName;
                SaveTextToFileStream(currentfilepath);
                savestatefirst = true;
                savestatebase = true;
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }

        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = fontDialog1.Font;
                    richTextBox1.SelectionColor = fontDialog1.Color;
                }
                else
                {
                    richTextBox1.Font = fontDialog1.Font;
                    richTextBox1.ForeColor = fontDialog1.Color;
                }
            }
            


        }

        private void FontApply(object sender, EventArgs e)
        {
            richTextBox1.Font = fontDialog1.Font;
            richTextBox1.ForeColor = fontDialog1.Color;
        }

        private void распечататьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;

            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(e.MarginBounds.Width, e.MarginBounds.Height);
            richTextBox1.DrawToBitmap(bmp, new Rectangle(0, 0, e.MarginBounds.Width, e.MarginBounds.Height));
            e.HasMorePages = false;
            e.Graphics.DrawImage(bmp, e.MarginBounds.Location);
        }

        private void contextmenu_Opening(object sender, CancelEventArgs e)
        {
            foreach (ToolStripItem function in contextmenu.Items)
            {
                if (function.Text == "Копировать")
                {
                    if (richTextBox1.SelectionLength > 0)
                    {
                        function.Enabled = true;
                    }
                    else
                    {
                        function.Enabled = false;
                    }
                }
               if  (function.Text == "Вставить")
                {
                    if (Clipboard.ContainsText())
                    {
                        function.Enabled = true;
                    }
                    else
                    {
                        function.Enabled = false;
                    }
                        
                    }
                if (function.Text == "Вырезать")
                {
                    if (richTextBox1.SelectionLength > 0)
                    {
                        function.Enabled = true;
                    }
                    else
                    {
                        function.Enabled = false;
                    }
                }
                if (function.Text == "Удалить")
                {
                    if (richTextBox1.SelectionLength > 0)
                    {
                        function.Enabled = true;
                    }
                    else
                    {
                        function.Enabled = false;
                    }
                }
            }
            }

        private void CopyClick(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void PasteClick(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void CutClick(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void RemoveClick(object sender, EventArgs e)
        {
            richTextBox1.SelectedRtf = richTextBox1.SelectedRtf.Remove(0, richTextBox1.SelectedRtf.Length);
        }
    }
}
    
