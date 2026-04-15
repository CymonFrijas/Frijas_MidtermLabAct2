using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Frijas_MidtermLabAct2
{
    public class PatientForm : Form, ISavable
    {
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtAddress;
        private TextBox txtDiagnosis;
        private Button btnClose;
        private Button btnSave;

        public PatientForm()
        {
            this.Text = "Patient Record";
            this.Size = new Size(360, 240);
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lblName = new Label { Text = "Patient Name:", Left = 10, Top = 15, AutoSize = true };
            txtName = new TextBox { Left = 120, Top = 12, Width = 200 };

            var lblAge = new Label { Text = "Age:", Left = 10, Top = 45, AutoSize = true };
            txtAge = new TextBox { Left = 120, Top = 42, Width = 80 };

            var lblAddress = new Label { Text = "Address:", Left = 10, Top = 75, AutoSize = true };
            txtAddress = new TextBox { Left = 120, Top = 72, Width = 200 };

            var lblDiagnosis = new Label { Text = "Diagnosis:", Left = 10, Top = 105, AutoSize = true };
            txtDiagnosis = new TextBox { Left = 120, Top = 102, Width = 200 };

            btnClose = new Button { Text = "Close", Left = 245, Top = 140, Width = 75 };
            btnClose.Click += (s, e) => this.Close();

            btnSave = new Button { Text = "Save", Left = 160, Top = 140, Width = 75 };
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
            this.Controls.Add(lblAge);
            this.Controls.Add(txtAge);
            this.Controls.Add(lblAddress);
            this.Controls.Add(txtAddress);
            this.Controls.Add(lblDiagnosis);
            this.Controls.Add(txtDiagnosis);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnClose);
        }

        public string SaveData()
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HospitalRecords", "Patients");
            Directory.CreateDirectory(dir);

            var name = string.IsNullOrWhiteSpace(txtName.Text) ? "unknown" : txtName.Text.Trim();
            var safeName = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"Patient_{safeName}_{DateTime.Now:yyyyMMddHHmmss}.txt";
            var path = Path.Combine(dir, fileName);

            using (var sw = new StreamWriter(path, false))
            {
                sw.WriteLine($"Patient Name: {txtName.Text}");
                sw.WriteLine($"Age: {txtAge.Text}");
                sw.WriteLine($"Address: {txtAddress.Text}");
                sw.WriteLine($"Diagnosis: {txtDiagnosis.Text}");
                sw.WriteLine($"Saved On: {DateTime.Now}");
            }

            return path;
        }
    }
}
