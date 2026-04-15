using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Frijas_MidtermLabAct2
{
    public class CombinedOutputForm : Form
    {
        private TextBox txtOutput;
        private Button btnClose;
        private Button btnSave;

        public CombinedOutputForm(string content)
        {
            this.Text = "Combined Records";
            this.Size = new Size(800, 600);
            InitializeComponents();
            txtOutput.Text = content ?? string.Empty;
        }

        private void InitializeComponents()
        {
            txtOutput = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                WordWrap = false
            };

            btnClose = new Button { Text = "Close", Width = 80, Height = 28 };
            btnClose.Click += (s, e) => this.Close();

            btnSave = new Button { Text = "Save As...", Width = 90, Height = 28 };
            btnSave.Click += BtnSave_Click;

            var panel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            btnSave.Left = 10;
            btnSave.Top = 6;
            btnClose.Left = 110;
            btnClose.Top = 6;
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);

            this.Controls.Add(txtOutput);
            this.Controls.Add(panel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.FileName = $"CombinedRecords_{DateTime.Now:yyyyMMddHHmmss}.txt";
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, txtOutput.Text);
                        MessageBox.Show(this, "Saved combined output.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, $"Save failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
