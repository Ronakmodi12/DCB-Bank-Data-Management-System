using ClosedXML.Excel;
using RBI_DataEntry;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCB_Bank
{
    public partial class FileTransferReport : Form
    {
        private Manager mgr = new Manager();
        public FileTransferReport()
        {
            InitializeComponent();
        }

        private void TemporaryOutReport_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime value;
            int count;
            if (cmbLocation.Text != "")
            {
                cmbLocation.Visible = true;
                DataGridView item = this.dataGridView1;
                Manager manager = this.mgr;
                string str = "SELECT InwaredNumber,CustomerName,CustomeID,Old_FileLocation,New_FileLocation,Createddate FROM [tbl_FileTransfer] where New_FileLocation='" + cmbLocation.Text.Trim()+"'and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                Label label = this.lblDataCount;
                count = this.dataGridView1.Rows.Count;
                label.Text = count.ToString();
            }
            else
            {
                MessageBox.Show("Please Select Location", "Error", MessageBoxButtons.OK,MessageBoxIcon.Hand);

            }
            ////  if (this.txtInwardNo.Text.Trim() != "")
            //{
            //    try
            //    {
            //        DataGridView item = this.dataGridView1;
            //        Manager manager = this.mgr;
            //        string str = "SELECT * FROM tbl_FileTransaction where CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            //        item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
            //        Label label = this.lblDataCount;
            //        count = this.dataGridView1.Rows.Count;
            //        label.Text = count.ToString();
            //    }
            //    catch (Exception exception)
            //    {
            //        Exception ex = exception;
            //        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            //    }
        
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = null;
                DataTable dttl = this.dataGridView1.DataSource as DataTable;
                if ((dttl == null ? true : dttl.Rows.Count == 0))
                {
                    MessageBox.Show("No Data to Export...", "Empty Table", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (this.saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    fileName = this.saveFileDialog1.FileName;
                    XLWorkbook wb = new XLWorkbook();
                    wb.Worksheets.Add(dttl, "WorksheetName");
                    wb.SaveAs(string.Concat(fileName, ".xlsx"));
                    MessageBox.Show("Data Exported Successfully..", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Error during Exporting...Data!!!", "Failed..", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
