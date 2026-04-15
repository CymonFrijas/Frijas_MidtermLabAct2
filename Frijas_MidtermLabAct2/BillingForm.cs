using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Frijas_MidtermLabAct2
{
    public class BillingForm : Form, ISavable
    {
        private TextBox txtPatientName;
        private TextBox txtAmount;
        private ComboBox cmbPaymentStatus;
        private Button btnClose;
        private Button btnSave;

        public BillingForm()
        {
            this.Text = "Billing";
            this.Size = new Size(360, 200);
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lblPatient = new Label { Text = "Patient Name:", Left = 10, Top = 15, AutoSize = true };
            txtPatientName = new TextBox { Left = 120, Top = 12, Width = 200 };

            var lblAmount = new Label { Text = "Amount:", Left = 10, Top = 45, AutoSize = true };
            txtAmount = new TextBox { Left = 120, Top = 42, Width = 100 };

            var lblStatus = new Label { Text = "Payment Status:", Left = 10, Top = 75, AutoSize = true };
            cmbPaymentStatus = new ComboBox { Left = 120, Top = 72, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
          
            cmbPaymentStatus.Items.AddRange(new[] { "Paid", "Unpaid" });
            
            cmbPaymentStatus.SelectedIndex = 1;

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

            btnSave = new Button { Text = "Save", Left = 160, Top = 110, Width = 75 };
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

            this.Controls.Add(lblPatient);
            this.Controls.Add(txtPatientName);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbPaymentStatus);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnClose);
        }

        public string SaveData()
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HospitalRecords", "Billing");
            Directory.CreateDirectory(dir);

            var name = string.IsNullOrWhiteSpace(txtPatientName.Text) ? "unknown" : txtPatientName.Text.Trim();
            var safeName = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"Billing_{safeName}_{DateTime.Now:yyyyMMddHHmmss}.txt";
            var path = Path.Combine(dir, fileName);

            using (var sw = new StreamWriter(path, false))
            {
                sw.WriteLine($"Patient Name: {txtPatientName.Text}");
                sw.WriteLine($"Amount: {txtAmount.Text}");
                sw.WriteLine($"Payment Status: {cmbPaymentStatus.SelectedItem}");
                sw.WriteLine($"Saved On: {DateTime.Now}");
            }

            return path;
        }
    }
}
