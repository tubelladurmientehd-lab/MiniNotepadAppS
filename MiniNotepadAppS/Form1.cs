using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MiniNotepadApp
{
    public class Form1 : Form
    {
        private TextBox txt;
        private string currentFile = null;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Mini Notepad";
            Size = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("File");
            var miOpen = new ToolStripMenuItem("Open");
            var miSave = new ToolStripMenuItem("Save");
            var miSaveAs = new ToolStripMenuItem("Save As");
            miOpen.Click += MiOpen_Click;
            miSave.Click += MiSave_Click;
            miSaveAs.Click += MiSaveAs_Click;
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { miOpen, miSave, miSaveAs });
            menu.Items.Add(fileMenu);
            Controls.Add(menu);

            txt = new TextBox { Multiline = true, Location = new Point(10, 30), Size = new Size(860, 580), ScrollBars = ScrollBars.Both, Font = new Font("Consolas", 12) };

            Controls.Add(txt);
        }

        private void MiOpen_Click(object s, EventArgs e)
        {
            using var of = new OpenFileDialog { Filter = "Text files|*.txt|All files|*.*" };
            if (of.ShowDialog() == DialogResult.OK)
            {
                currentFile = of.FileName;
                txt.Text = File.ReadAllText(currentFile);
            }
        }

        private void MiSave_Click(object s, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile)) { MiSaveAs_Click(s, e); return; }
            File.WriteAllText(currentFile, txt.Text);
            MessageBox.Show("Saved.");
        }

        private void MiSaveAs_Click(object s, EventArgs e)
        {
            using var sf = new SaveFileDialog { Filter = "Text files|*.txt|All files|*.*" };
            if (sf.ShowDialog() == DialogResult.OK)
            {
                currentFile = sf.FileName;
                File.WriteAllText(currentFile, txt.Text);
                MessageBox.Show("Saved.");
            }
        }
    }
}