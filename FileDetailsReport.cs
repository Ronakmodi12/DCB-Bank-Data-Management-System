using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using RBI_DataEntry;


namespace DCB_Bank
{
    public partial class FileDetailsReport : Form
    {
        private Manager mgr = new Manager();
        

        public FileDetailsReport()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int count;
                DateTime  value;
                if (cmbFilter.SelectedIndex == 0)
                {
                    if (txtCustLoanNo.Text != "")
                    {
                        txtCustLoanNo.Visible = true;
                        DataGridView item = this.dataGridView1;
                        Manager manager = this.mgr;
                        string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE [CustomerLoan_No] = '" + txtCustLoanNo.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                        item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                        Label label = this.lblDataCount;
                        count = this.dataGridView1.Rows.Count;
                        label.Text = count.ToString();
                        if (count < 1)
                        {
                            MessageBox.Show("Customer Loan A/C No. doesnot exists in database");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Loan A/C No...!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
                    if (cmbFilter.SelectedIndex == 1)
                    {
                        if (txtCustId.Text != "")
                        {
                            txtCustLoanNo.Visible = true;
                            DataGridView item = this.dataGridView1;
                            Manager manager = this.mgr;
                            string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE [CustomerID]='" + txtCustId.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

                            item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                            Label label = this.lblDataCount;
                            count = this.dataGridView1.Rows.Count;
                            label.Text = count.ToString();
                            if (count < 1)
                            {
                                MessageBox.Show("Customer ID doesnot exists in database");
                                return;
                            }
                        }

                        else
                        {
                            MessageBox.Show("Please Enter Customer ID...!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);

                        }
                    }

                    if (cmbFilter.SelectedIndex == 2)
                    {
                        if (cmbLocation.Text != "")
                        {
                            cmbLocation.Visible = true;
                            DataGridView item = this.dataGridView1;
                            Manager manager = this.mgr;
                            string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE FileLocation='" + cmbLocation.Text + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

                            item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                            Label label = this.lblDataCount;
                            count = this.dataGridView1.Rows.Count;
                            label.Text = count.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Please Select Location", "", MessageBoxButtons.OK);

                        }
                    }
                    txtCustLoanNo.Clear();
                    txtCustId.Clear();
            }
           
            catch (Exception exception)
            {
                Exception ex = exception;
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
           
        }
        private void btnView_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAllData_Click(object sender, EventArgs e)
        {
            try
            {
                // this.lblUserName.Text.ToUpper();
                this.dataGridView1.DataSource = this.mgr.ExecuteQuery("SELECT * from tbl_Registration", "GetData").Tables[0];
                this.lblDataCount.Text = this.dataGridView1.Rows.Count.ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        

        private void txtInwardNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FileDetailsReport_Load(object sender, EventArgs e)
        {
            txtCustId.Visible = false;
            txtCustLoanNo.Visible = true;
            cmbLocation.Visible = false;
            
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilter.SelectedIndex==0)
            {
                txtCustLoanNo.Visible = true;
                txtCustId.Visible = false;
                cmbLocation.Visible = false;

            }
            if (cmbFilter.SelectedIndex == 1)
            {
                txtCustId.Visible = true;
                txtCustLoanNo.Visible = false;
                cmbLocation.Visible = false;

            }
            if (cmbFilter.SelectedIndex == 2)
            {
                cmbLocation.Visible = true;
                txtCustId.Visible = false;
                txtCustLoanNo.Visible = false;
            }
           
           
            
        }

        private void cmbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
