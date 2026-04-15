using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frijas_MidtermLabAct2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            this.IsMdiContainer = true;
            
            this.ContextMenuStrip = this.Options;

            
            this.newPatientToolStripMenuItem.Click += NewPatientToolStripMenuItem_Click;
            this.newDoctorToolStripMenuItem.Click += NewDoctorToolStripMenuItem_Click;
            this.newBillingToolStripMenuItem.Click += NewBillingToolStripMenuItem_Click;
            this.exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;

            
            this.cascadeToolStripMenuItem.Click += CascadeToolStripMenuItem_Click;
            this.tileHorizontalToolStripMenuItem.Click += TileHorizontalToolStripMenuItem_Click;
            this.tileVerticalToolStripMenuItem.Click += TileVerticalToolStripMenuItem_Click;

            
            this.toolStripButton2.Click += ToolStripButton2_Click; 
            this.toolStripButton1.Click += ToolStripButton1_Click; 
            this.toolStripButton3.Click += ToolStripButton3_Click; 
            this.toolStripButton4.Click += ToolStripButton4_Click; 

            
            this.openPatientFormToolStripMenuItem.Click += OpenPatientFormToolStripMenuItem_Click;
            this.openDoctorFormToolStripMenuItem.Click += OpenDoctorFormToolStripMenuItem_Click;
            this.closeAllWindowToolStripMenuItem.Click += CloseAllWindowToolStripMenuItem_Click;

           
            var saveAllItem = new ToolStripMenuItem("Save All");
            saveAllItem.Click += SaveAllToolStripMenuItem_Click;
            
            this.menuStripToolStripMenuItem.DropDownItems.Insert(3, saveAllItem);
            
            
            var arrangeMenu = new ContextMenuStrip();
            var miCascade = new ToolStripMenuItem("Cascade");
            var miTileH = new ToolStripMenuItem("Tile Horizontal");
            var miTileV = new ToolStripMenuItem("Tile Vertical");
            miCascade.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);
            miTileH.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            miTileV.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);
            arrangeMenu.Items.AddRange(new ToolStripItem[] { miCascade, miTileH, miTileV });

            
            this.toolStripButton4.Tag = arrangeMenu;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void toolStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        
        private void NewPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void NewDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void NewBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void ToolStripButton2_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void ToolStripButton1_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void ToolStripButton3_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void ToolStripButton4_Click(object sender, EventArgs e)
        {
            
            if (this.toolStripButton4?.Tag is ContextMenuStrip cms)
            {
                cms.Show(this, this.PointToClient(Cursor.Position));
                return;
            }

            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void OpenPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void OpenDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void CloseAllWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
        }

        private void SaveAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAllOpenChildForms();
        }

        private void OpenPatientForm()
        {
            var pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void OpenDoctorForm()
        {
            var df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void OpenBillingForm()
        {
            var bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        private void CloseAllChildForms()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void SaveAllOpenChildForms()
        {
            var results = new StringBuilder();
            bool anySaved = false;
            
            var combinedDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HospitalRecords", "All");
            Directory.CreateDirectory(combinedDir);
            var combinedPath = Path.Combine(combinedDir, $"AllRecords_{DateTime.Now:yyyyMMddHHmmss}.txt");

            using (var combinedWriter = new StreamWriter(combinedPath, false))
            {
                combinedWriter.WriteLine($"Combined Hospital Records - Saved On: {DateTime.Now}");
                combinedWriter.WriteLine(new string('=', 60));

                foreach (Form child in this.MdiChildren)
                {
                    if (child is ISavable savable)
                    {
                        try
                        {
                            var path = savable.SaveData();
                            results.AppendLine($"Saved: {child.Text} -> {path}");
                            anySaved = true;

                            
                            try
                            {
                                if (File.Exists(path))
                                {
                                    combinedWriter.WriteLine($"\n---- {child.Text} ({path}) ----\n");
                                    var content = File.ReadAllText(path);
                                    combinedWriter.WriteLine(content);
                                    combinedWriter.WriteLine(new string('-', 60));
                                }
                                else
                                {
                                    combinedWriter.WriteLine($"{child.Text} saved to {path}, but file not found to append.");
                                }
                            }
                            catch (Exception exAppend)
                            {
                                combinedWriter.WriteLine($"Failed to append {path}: {exAppend.Message}");
                            }
                        }
                        catch (Exception ex)
                        {
                            results.AppendLine($"Failed: {child.Text} -> {ex.Message}");
                        }
                    }
                    else
                    {
                        results.AppendLine($"Skipped (no save): {child.Text}");
                    }
                }

                combinedWriter.Flush();
            }

            if (!anySaved)
            {
                MessageBox.Show("No savable child forms were open.", "Save All", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                results.AppendLine();
                results.AppendLine($"Combined file: {combinedPath}");
                MessageBox.Show(results.ToString(), "Save All Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
