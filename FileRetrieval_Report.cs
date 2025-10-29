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
    public partial class FileRetrieval_Report : Form
    {
        private Manager mgr = new Manager();

        public FileRetrieval_Report()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbLocation.Text == "")
            {
                MessageBox.Show("Please Select Location..", "Failed..", MessageBoxButtons.OK, MessageBoxIcon.Hand);

            }
            else
            {
                int count;
                this.dataGridView1.DataSource = this.mgr.ExecuteQuery(string.Concat("SELECT * from [tbl_FileRetrieval] where [FileLocation] = '" + this.cmbLocation.Text + "' and [RetrievalDate] Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'"), "GetData").Tables[0];
                Label str = this.lblDataCount;
                count = this.dataGridView1.Rows.Count;
                str.Text = count.ToString();
            }
           
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {

        }

        
        private void FileRetrieval_Report_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //foreach (DataGridViewRow row in dataGridView1.Rows)
            //{
            //    string a = Convert.ToString(row.Cells[10].Value);
            //    if(a=="") 
            //    {
            //        row.Cells[2].Style.BackColor = Color.Red;
            //        row.Cells[2].Style.ForeColor = Color.White;

            //    }
            //    else
            //    {
            //        row.Cells[2].Style.BackColor = Color.Green;
            //        row.Cells[2].Style.ForeColor = Color.White;
            //    }
            //}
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radiobtnPermnt_Click(object sender, EventArgs e)
        {
            int count;
            this.dataGridView1.DataSource = this.mgr.ExecuteQuery(string.Concat("SELECT [ID],[TagID],[InwardNumber],[CustomerName],[CustomerLoan_No],[CustomerID],[FileLocation],[RequestorName],[RetrievalDate],[ApprovalFrom],[Return_Date],[LinkLoan_Account_No1],[LinkLoan_Account_No2],[LinkLoan_Account_No3],[LinkLoan_Account_No4],[LinkLoan_Account_No5],[LinkLoan_Account_No6],[ProductName],[SourcingBranch],[File_OUT],[Email_Id],[Remarks],[ExpectedReturn_Date] from [tbl_FileRetrieval] where [File_OUT] = '" + radiobtnPermnt.Text.ToString() + "' "), "GetData").Tables[0];
            Label str = this.lblDataCount;
            count = this.dataGridView1.Rows.Count;
            str.Text = count.ToString();
        }

        private void radiobtnTempry_Click(object sender, EventArgs e)
        {
            int count;
            this.dataGridView1.DataSource = this.mgr.ExecuteQuery(string.Concat("SELECT [ID],[TagID],[InwardNumber],[CustomerName],[CustomerLoan_No],[CustomerID],[FileLocation],[RequestorName],[RetrievalDate],[ApprovalFrom],[Return_Date],[LinkLoan_Account_No1],[LinkLoan_Account_No2],[LinkLoan_Account_No3],[LinkLoan_Account_No4],[LinkLoan_Account_No5],[LinkLoan_Account_No6],[ProductName],[SourcingBranch],[File_OUT],[Email_Id],[Remarks],[ExpectedReturn_Date] from [tbl_FileRetrieval] where [File_OUT] = '" + radiobtnTempry.Text.ToString() + "' "), "GetData").Tables[0];
            Label str = this.lblDataCount;
            count = this.dataGridView1.Rows.Count;
            str.Text = count.ToString();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void radiobtnTempry_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radiobtnAll_Click(object sender, EventArgs e)
        {
             int count;
            this.dataGridView1.DataSource = this.mgr.ExecuteQuery(string.Concat("SELECT [ID],[TagID],[InwardNumber],[CustomerName],[CustomerLoan_No],[CustomerID],[FileLocation],[RequestorName],[RetrievalDate],[ApprovalFrom],[Return_Date],[LinkLoan_Account_No1],[LinkLoan_Account_No2],[LinkLoan_Account_No3],[LinkLoan_Account_No4],[LinkLoan_Account_No5],[LinkLoan_Account_No6],[ProductName],[SourcingBranch],[File_OUT],[Email_Id],[Remarks],[ExpectedReturn_Date] from [tbl_FileRetrieval]"), "GetData").Tables[0];
            Label str = this.lblDataCount;
            count = this.dataGridView1.Rows.Count;
            str.Text = count.ToString();
        }
    }
}

