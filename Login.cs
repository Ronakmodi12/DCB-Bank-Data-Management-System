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
    public partial class Login : Form
    {
        private Manager mgr = new Manager();

         
        public static string username = "";
        public static string Name = "";
        public static int id = 0;

        public Login()
        {
            InitializeComponent();
            
        }

        private void Login_Load(object sender, EventArgs e)
        {
           // string userName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            string userName = Environment.UserName;

            //string str = userName.Substring(0,5);
            txtUserName.Text = userName;
        }
        private void lblShow_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.lblShow.ForeColor != Color.DarkGray)
                {
                    this.txtPassword.PasswordChar = '\0';
                    this.lblShow.ForeColor = Color.DarkGray;
                }
                else
                {
                    this.txtPassword.PasswordChar = '\u25CF';
                    this.lblShow.ForeColor = Color.DimGray;
                }
            }
            catch (Exception exception)
            {
            }

        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
           
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (this.txtUserName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter User-Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else  
            {
                try
                {
                    DataTable dtUser = this.mgr.ExecuteQuery(string.Concat(new string[] { "SELECT * FROM tbl_UserRegistration where UserName='", this.txtUserName.Text.Trim(), "'" }), "").Tables[0];
                    if (dtUser.Rows.Count > 0)
                    {
                        // MessageBox.Show(string.Concat("Welcome : ", this.txtUserName.Text.Trim()), "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        Form1 smf = new Form1();
                        id = Convert.ToInt16(dtUser.Rows[0][0]);
                        username = Convert.ToString(dtUser.Rows[0][1]);
                        Name = string.Concat(dtUser.Rows[0][2]);
                        smf.ud.Registration = Convert.ToBoolean(dtUser.Rows[0][5]);
                        smf.ud.FileDetailsReport = Convert.ToBoolean(dtUser.Rows[0][6]);
                        smf.ud.FileRetrieval = Convert.ToBoolean(dtUser.Rows[0][7]);
                        smf.ud.FileReturn = Convert.ToBoolean(dtUser.Rows[0][8]);
                        smf.ud.FileRetrievalReport = Convert.ToBoolean(dtUser.Rows[0][9]);
                        smf.ud.FileSearchReport = Convert.ToBoolean(dtUser.Rows[0][10]);
                        smf.ud.ReaderMaster = Convert.ToBoolean(dtUser.Rows[0][12]);
                        smf.ud.Inventory = Convert.ToBoolean(dtUser.Rows[0][15]);
                        smf.ud.RegistrationReport = Convert.ToBoolean(dtUser.Rows[0][13]);
                        smf.ud.LocationChanged = Convert.ToBoolean(dtUser.Rows[0][16]);
                        smf.ud.BulkUpload = Convert.ToBoolean(dtUser.Rows[0][14]);
                        smf.ud.LocationTransferReport = Convert.ToBoolean(dtUser.Rows[0][16]);
                        smf.ud.Usermgmt = Convert.ToBoolean(dtUser.Rows[0][3]);
                        smf.ud.UpdateTime = Convert.ToDateTime(dtUser.Rows[0][4]);
                        smf.ud.ClosureAcknowledgements = Convert.ToBoolean(dtUser.Rows[0][17]);
                        smf.ud.ClosureReport = Convert.ToBoolean(dtUser.Rows[0][18]);
                        smf.ud.ExcelForHandled = Convert.ToBoolean(dtUser.Rows[0][19]);
                        smf.Show();
                       
                        this.txtUserName.Clear();
                        this.txtPassword.Clear();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("UserName Or Password is Wrong..!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
            }
             
        }
    }
}

