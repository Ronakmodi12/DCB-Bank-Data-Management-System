using RBI_DataEntry;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCB_Bank
{
    public partial class ClosureAcknowledgements : Form
    {
        private Manager mgr = new Manager();
        public ClosureAcknowledgements()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtFileNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CloserReport_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnScanTagID_Click(object sender, EventArgs e)
        {
            if (txtcustLoanNo.Text != "")
            {
                string str1 = "SELECT reg.ID,reg.InwardNumber,reg.CustomerName,reg.CustomerLoan_No,reg.CustomerID,reg.FileLocation,reg.LinkLoan_Account_No1,reg.LinkLoan_Account_No2,reg.LinkLoan_Account_No3,reg.LinkLoan_Account_No4,reg.LinkLoan_Account_No5,reg.LinkLoan_Account_No6,reg.ProductName,reg.SourcingBranch,[tbl_FileRetrieval].RequestorName,[tbl_FileRetrieval].Email_Id FROM tbl_Registration as Reg INNER JOIN[tbl_FileRetrieval] ON Reg.CustomerLoan_No = [tbl_FileRetrieval].CustomerLoan_No Where reg.CustomerLoan_No = '" + txtcustLoanNo.Text + "';";
                DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];
                try
                {
                    if (dt.Rows.Count > 0)
                    {

                        txtInwardNo.Text = dt.Rows[0]["InwardNumber"].ToString();
                        txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                        txtCustomerLoanNo.Text = dt.Rows[0]["CustomerLoan_No"].ToString();
                        txtCustomerID.Text = dt.Rows[0]["CustomerID"].ToString();
                        txtFileLocation.Text = dt.Rows[0]["FileLocation"].ToString();
                        txtLinkLoanACNo1.Text = dt.Rows[0]["LinkLoan_Account_No1"].ToString();
                        txtLinkLoanACNo2.Text = dt.Rows[0]["LinkLoan_Account_No2"].ToString();
                        txtLinkLoanACNo3.Text = dt.Rows[0]["LinkLoan_Account_No3"].ToString();
                        txtLinkLoanACNo4.Text = dt.Rows[0]["LinkLoan_Account_No4"].ToString();
                        txtLinkLoanACNo5.Text = dt.Rows[0]["LinkLoan_Account_No5"].ToString();
                        txtLinkLoanACNo6.Text = dt.Rows[0]["LinkLoan_Account_No6"].ToString();

                        txtProductName.Text = dt.Rows[0]["ProductName"].ToString();
                        txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();

                        txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();
                        txtRequestorName.Text = dt.Rows[0]["RequestorName"].ToString();
                        txtEmailID.Text = dt.Rows[0]["Email_Id"].ToString();

                    }
                    else
                    {
                        MessageBox.Show("This File is Not Retrieve...\n \n Please Rertrive.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {

                    throw;
                }
               
            }
        }
        public void clearall()
        {
            txtcustLoanNo.Clear();
            txtInwardNo.Clear();
            txtCustomerLoanNo.Clear();
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtFileLocation.Clear();
            txtLinkLoanACNo1.Clear();
            txtLinkLoanACNo2.Clear();
            txtLinkLoanACNo3.Clear();
            txtLinkLoanACNo4.Clear();
            txtLinkLoanACNo5.Clear();
            txtLinkLoanACNo6.Clear();
            txtProductName.Clear();
            txtSourcingBranch.Clear();
            txtRequestorName.Clear();
            txtEmailID.Clear();
            txtReturnDate1.Clear();
            
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtcustLoanNo.Text.ToString() == "")
                {
                    MessageBox.Show("Please Enter Cust Loan No...!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    string str1 = "select File_OUT from tbl_FileRetrieval where CustomerLoan_No='" + txtcustLoanNo.Text.Trim() + "' ";
                    DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];
                    if (dt.Rows[0]["File_OUT"].ToString() == "Permenant Out")
                    {
                       
                        string query = "Insert into tbl_ClosureAcknowledgements ([CustomerLoan_No],[InwardNumber],[CustomerName],[CustomerID],[FileLocation],[RequestorName],[Requestor_Email_ID],[Closure_Date],[CreatedDate]) values ('" + txtcustLoanNo.Text.Trim() + "','" + txtInwardNo.Text.Trim() + "','" + txtCustomerName.Text.Trim() + "','" + txtCustomerID.Text.Trim() + "','" + txtFileLocation.Text.Trim() + "','" + txtRequestorName.Text.Trim() + "','" + txtEmailID.Text.Trim() + "','" + dteClosurDate.Text.Trim() + "',getdate())";
                        mgr.ExecuteQuery(query, "InsertData");
                        MessageBox.Show(string.Concat(" File Closure Successfully.. "), "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        clearall();
                    }
                    else
                    {
                        MessageBox.Show("This File is Temporary Out", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtReturnDate_Validating(object sender, CancelEventArgs e)
        {
            //Regex reg = new Regex(@"^(\d{1,2})/(\d{1,2})/(\d{4})$");
            //Match m = reg.Match(txtReturnDate.Text);
            //if (m.Success)
            //{
            //    int dd = int.Parse(m.Groups[1].Value);
            //    int mm = int.Parse(m.Groups[2].Value);
            //    int yyyy = int.Parse(m.Groups[3].Value);
            //    e.Cancel = dd <= 1 || dd >= 31 || mm <= 1 || mm >= 12 || yyyy >= 2012;
            //}
            //else
            //{
            //    MessageBox.Show("Wrong date format. The correct format is dd/mm/yyyy", "Invalid Date Format", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}
        }

        private void txtEmailID_Leave(object sender, EventArgs e)
        {
            Regex mRegxExpression;
            if (txtEmailID.Text.Trim() != string.Empty)
            {
                mRegxExpression = new Regex(@"^([a-zA-Z0-9_\-])([a-zA-Z0-9_\-\.]*)@(\[((25[0-5]|2[0-4][0-9]|1[0-9][0-9]|[1-9][0-9]|[0-9])\.){3}|((([a-zA-Z0-9\-]+)\.)+))([a-zA-Z]{2,}|(25[0-5]|2[0-4][0-9]|1[0-9][0-9]|[1-9][0-9]|[0-9])\])$");
                if (!mRegxExpression.IsMatch(txtEmailID.Text.Trim()))
                {
                    MessageBox.Show("E-mail address format is not correct.", "MojoCRM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmailID.Focus();
                }
            }
        }

        private void txtEmailID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReturnDate_Leave(object sender, EventArgs e)
        {
            //Regex regex = new Regex(@"(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$");

            ////Verify whether date entered in dd/MM/yyyy format.
            //bool isValid = regex.IsMatch(txtReturnDate.Text.Trim());

            ////Verify whether entered date is Valid date.
            //DateTime dt;
            //isValid = DateTime.TryParseExact(txtReturnDate.Text, "dd/MM/yyyy", new CultureInfo("en-GB"), DateTimeStyles.None, out dt);
            //if (!isValid)
            //{
            //    MessageBox.Show("Invalid Date.");
            //}
        }
    }
}
