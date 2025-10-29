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
    public partial class ClosureReport : Form
    {
        private Manager mgr = new Manager();
        public ClosureReport()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilter.SelectedIndex == 0)
            {
                txtCustLoanNo.Visible = true;
              //  txtCustId.Visible = false;

            }
            if (cmbFilter.SelectedIndex == 1)
            {
               // txtCustId.Visible = true;
                txtCustLoanNo.Visible = true;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int count;
                DateTime value;
                if (cmbFilter.SelectedIndex == 0)
                {
                    if (txtCustLoanNo.Text != "")
                    {
                        txtCustLoanNo.Visible = true;
                        DataGridView item = this.dataGridView1;
                        Manager manager = this.mgr;
                        string str = "SELECT * FROM tbl_ClosureAcknowledgements WHERE [CustomerLoan_No] = '" + txtCustLoanNo.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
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
                    if (txtCustLoanNo.Text != "")
                    {
                        txtCustLoanNo.Visible = true;
                        DataGridView item = this.dataGridView1;
                        Manager manager = this.mgr;
                        string str = "SELECT * FROM tbl_ClosureAcknowledgements WHERE [CustomerID]='" + txtCustLoanNo.Text.Trim() + "' and CreatedDate Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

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
                if (cmbFilter.SelectedIndex == -1)
                {
                    DataGridView item = this.dataGridView1;
                    Manager manager = this.mgr;
                    string str = "SELECT * FROM tbl_ClosureAcknowledgements ";
                    item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                    Label label = this.lblDataCount;
                    count = this.dataGridView1.Rows.Count;
                    label.Text = count.ToString();
                }

            }
            catch (Exception exception)
            {
                Exception ex = exception;
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
    }
}
