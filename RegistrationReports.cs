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
    public partial class RegistrationReports : Form
    {
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        public RegistrationReports()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            DateTime value;
            int count;
            try
            {
                if (cmbFilter.SelectedIndex==0)
                {
                    if(txtCustLoanNo.Text != "")
                    {
                        DataGridView item = this.dataGridView1;
                        Manager manager = this.mgr;
                        string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE [CustomerLoan_No] = '" + txtCustLoanNo.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                        item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetData").Tables[0];
                        Label label = this.lblDataCount;
                        count = this.dataGridView1.Rows.Count;
                        label.Text = count.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Customer Loan Number....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                   
                }
                else if(cmbFilter.SelectedIndex==1)
                {
                    if(txtCustId.Text!="")
                    {
                        DataGridView dataGridView = this.dataGridView1;
                        Manager manager1 = this.mgr;
                        string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE [CustomerID] = '" + txtCustId.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                        dataGridView.DataSource = manager1.ExecuteQuery(string.Concat(str), "GetData").Tables[0];
                        Label str1 = this.lblDataCount;
                        count = this.dataGridView1.Rows.Count;
                        str1.Text = count.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Customer ID....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
                else if (cmbFilter.SelectedIndex == 2)
                {
                    if( cmbLocation.Text != "")
                    {
                        DataGridView dataGridView = this.dataGridView1;
                        Manager manager1 = this.mgr;
                        string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration WHERE [FileLocation] = '" + cmbLocation.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                        dataGridView.DataSource = manager1.ExecuteQuery(string.Concat(str), "GetData").Tables[0];
                        Label str1 = this.lblDataCount;
                        count = this.dataGridView1.Rows.Count;
                        str1.Text = count.ToString();
                    }
                   else
                    {
                        MessageBox.Show("Please Select Location....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
                else if (cmbFilter.SelectedIndex == -1)
                {
                    DataGridView dataGridView = this.dataGridView1;
                    Manager manager1 = this.mgr;
                    string str = "SELECT InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedDate FROM tbl_Registration";
                    dataGridView.DataSource = manager1.ExecuteQuery(string.Concat(str), "GetData").Tables[0];
                    Label str1 = this.lblDataCount;
                    count = this.dataGridView1.Rows.Count;
                    str1.Text = count.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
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

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbFilter.SelectedIndex == 0)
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
    }
}
