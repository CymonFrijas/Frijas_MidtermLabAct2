using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Frijas_MidtermLabAct2
{
    public class DoctorForm : Form, ISavable
    {
        private TextBox txtName;
        private TextBox txtSpecialization;
        private Button btnClose;
        private Button btnSave;

        public DoctorForm()
        {
            this.Text = "Doctor Profile";
            this.Size = new Size(320, 180);
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lblName = new Label { Text = "Doctor Name:", Left = 10, Top = 15, AutoSize = true };
            txtName = new TextBox { Left = 120, Top = 12, Width = 160 };

            var lblSpec = new Label { Text = "Specialization:", Left = 10, Top = 45, AutoSize = true };
            txtSpecialization = new TextBox { Left = 120, Top = 42, Width = 160 };

            btnClose = new Button { Text = "Close", Left = 205, Top = 105, Width = 75 };
            btnClose.Click += (s, e) => this.Close();

            btnSave = new Button { Text = "Save", Left = 120, Top = 105, Width = 75 };
            btnSave.Click += (s, e) =>
            {
                try
                {
                    var path = SaveData();
                    MessageBox.Show($"Saved: {path}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Save failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnSave = new Button { Text = "Save", Left = 120, Top = 75, Width = 75 };
            btnSave.Click += (s, e) =>
            {
                try
                {
                    var path = SaveData();
                    MessageBox.Show($"Saved: {path}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Save failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblSpec);
            this.Controls.Add(txtSpecialization);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnClose);
        }

        public string SaveData()
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HospitalRecords", "Doctors");
            Directory.CreateDirectory(dir);

            var name = string.IsNullOrWhiteSpace(txtName.Text) ? "unknown" : txtName.Text.Trim();
            var safeName = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"Doctor_{safeName}_{DateTime.Now:yyyyMMddHHmmss}.txt";
            var path = Path.Combine(dir, fileName);

            using (var sw = new StreamWriter(path, false))
            {
                sw.WriteLine($"Doctor Name: {txtName.Text}");
                sw.WriteLine($"Specialization: {txtSpecialization.Text}");
                sw.WriteLine($"Saved On: {DateTime.Now}");
            }

            return path;
        }
    }
}
