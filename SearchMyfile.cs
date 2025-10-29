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
    public partial class SearchMyfile : Form
    {
        private Manager mgr = new Manager();
        public SearchMyfile()
        {
            InitializeComponent();
        }

     
       
        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            int count;
            Manager manager = this.mgr;
            try
            {
                if (cmbFilter.SelectedIndex==0)
                {
                    if (txtCustLoanNo.Text != "")
                    {
                        
                        DataGridView item = this.dataGridView1;

                        string strReport = "Select [ID],[InwardNumber],[CustomerName],[CustomerLoan_No],[CustomerID],[FileLocation],[LinkLoan_Account_No1],[LinkLoan_Account_No2],[LinkLoan_Account_No3],[LinkLoan_Account_No4],[LinkLoan_Account_No5],[LinkLoan_Account_No6],[ProductName],[SourcingBranch],TagID,RackLocation from [tbl_Registration] where CustomerLoan_No='" + txtCustLoanNo.Text.Trim() + "'";

                        item.DataSource = manager.ExecuteQuery(string.Concat(strReport), "GetSearchedRecords").Tables[0];
                        Label label = this.lblCount;
                        count = this.dataGridView1.Rows.Count;
                        label.Text = count.ToString();
                        if (count < 1)
                        {
                            MessageBox.Show("Customer Loan No. doesnot exists in database");
                        }
                        
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Customer Loan Number....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }

                }
                if (cmbFilter.SelectedIndex == 1)
                {
                    if (txtCustId.Text != "")
                    {
                        txtCustLoanNo.Visible = true;
                        DataGridView item = this.dataGridView1;
                      
                        string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate,RackLocation FROM tbl_Registration WHERE [CustomerID]='" + txtCustId.Text.Trim() + "'";

                        item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                        Label label = this.lblCount;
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

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        private void cmbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilter.SelectedIndex == 0)
            {
                txtCustLoanNo.Visible = true;
                txtCustId.Visible = false;
            }
            if (cmbFilter.SelectedIndex == 1)
            {
                txtCustId.Visible = true;
                txtCustLoanNo.Visible = false;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void SearchMyfile_Load(object sender, EventArgs e)
        {

        }
    }
    
}
