using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using RBI_DataEntry;

namespace DCB_Bank
{
    public partial class LocationChange : Form
    {
        private Manager mgr = new Manager();

        public LocationChange()
        {
            InitializeComponent();
        }

        private void btnExcelUpload_Click(object sender, EventArgs e)
        {
            int count;
            try
            {
                if (dataGridviewUpload.Rows.Count > 0)
                {
                    MessageBox.Show("File is already Uploaded..!","Wanning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
                else
                {
                    string fname = "";
                    OpenFileDialog fdlg = new OpenFileDialog();

                    fdlg.Title = "Excel File Dialog";
                    fdlg.InitialDirectory = @"c:\Desktop";
                    fdlg.Filter = "All files (*.*)|*.*|All files (*.*)|*.*";
                    fdlg.FilterIndex = 2;
                    fdlg.RestoreDirectory = true;
                    if (fdlg.ShowDialog() == DialogResult.OK)
                    {
                        fname = fdlg.FileName;
                    }
                    textBox3.Text = fdlg.FileName;

                    Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
                    Workbook xlWorkbook = xlApp.Workbooks.Open(fname);
                    _Worksheet xlWorksheet = xlWorkbook.Sheets[1];
                    Range xlRange = xlWorksheet.UsedRange;

                    int rowCount = xlRange.Rows.Count;
                    int colCount = xlRange.Columns.Count;

                    dataGridviewUpload.ColumnCount = colCount;
                    dataGridviewUpload.RowCount = rowCount;

                    for (int i = 1; i <= rowCount; i++)
                    {
                        for (int j = 1; j <= colCount; j++)
                        {
                            if (xlRange.Cells[i, j] != null && xlRange.Cells[i, j].Value2 != null)
                            {
                                dataGridviewUpload.Rows[i - 1].Cells[j - 1].Value = xlRange.Cells[i, j].Value2.ToString();
                            }
                        }
                    }
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                   // Marshal.ReleaseComObject(xlRange);
                   // Marshal.ReleaseComObject(xlWorksheet);
                    xlWorkbook.Close();
                  //  Marshal.ReleaseComObject(xlWorkbook);
                    xlApp.Quit();
                    //  Marshal.ReleaseComObject(xlApp);
                   // Label label = this.lblDataCount;
                    count = this.dataGridviewUpload.Rows.Count-1;
                    lblDataCount.Text = count.ToString();
                }
               
            }
           catch (Exception ex)
            {

            }
        }

        private void btnLocationChange_Click(object sender, EventArgs e)
        {
            Manager manager = this.mgr;
            if (textBox3.Text == "" )
            {
                MessageBox.Show("Please Upload File First..!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (cmbNewlocation.Text == "")
            {
                lblNewLocation.Visible = true;
                return;
            }
            else
            {
                int cou = 0;
                foreach (DataGridViewRow row in dataGridviewUpload.Rows)
                {
                    cou++;
                    if (cou==1)
                    {

                    }
                    else
                    {
                        try
                        {
                            manager.ExecuteQuery("sp_FileTransaction  @mode='FileTransaction', @InwardNumber='" + row.Cells[0].Value + "' ,@FileLocationNewFILE='" + cmbNewlocation.Text.Trim() + "', @CreatedBy=1", "tbl_FileTransaction");
                            string query = "Update tbl_Registration SET FileLocation = '" + cmbNewlocation.Text.Trim() + "' WHERE InwardNumber  IN ('" + row.Cells[0].Value + "')";
                            manager.ExecuteQuery(query, "InsertData");
                        }
                        catch(Exception ex)
                        {
                            //MessageBox.Show("Inward No. Not Register");
                        }
                            
                    }

                }
                MessageBox.Show("New Location Change Successfully....", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridviewUpload_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (e.RowIndex >= 0)
            //    {
            // Manager manager = this.mgr;
            // DataGridViewRow row = dataGridviewUpload.Rows[e.RowIndex];
            // textBox1.Text = row.Cells[0].Value.ToString();
            // string str = string.Concat(new string[] { "SELECT FileLocation from tbl_Registration WHERE InwardNumber='", this.textBox1.Text.Trim(), "'" });
            // System.Data.DataTable dt = this.mgr.ExecuteQuery(str, "").Tables[0];
            // {
            //     this.txtOldLocation.Text = Convert.ToString(dt.Rows[0]["FileLocation"]);
            // }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void LocationChange_Load(object sender, EventArgs e)
        {
            lblNewLocation.Visible = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
