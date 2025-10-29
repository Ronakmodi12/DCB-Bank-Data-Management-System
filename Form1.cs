using RBI_DataEntry;
using ReaderB;
using System;
using System.Data;
using System.DirectoryServices.AccountManagement;
using System.Drawing;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DCB_Bank
{
    public partial class Form1 : Form
    {
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        string userName = Environment.UserName;
        public static string username = "";
        public static string Name = "";
        public static int id = 0;

        string cipherText;

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            lblUsername.Text = userName;

            //lblUsername.Text = Login.Name;
            panel1.Size = new System.Drawing.Size(231, 637);
            panel2.Size = new System.Drawing.Size(1380, 67);
            panel3.Width = 231;
           // UserNameCheck();
            //if (DoesUserExist(userName))
            //{
               
            //}
            //else
            //{
            //    MessageBox.Show("User is not a domain user.", "Unknown user", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    Application.Exit();
            //}
            //return;
        }

        public bool DoesUserExist(string userName)
        {
            //string connectedServer = "RONAK";
            bool exists = false;
            bool isValid = false;
            string ipAddress = "";
            if (Dns.GetHostAddresses(Dns.GetHostName()).Length > 0)
            {
                ipAddress = Dns.GetHostAddresses(Dns.GetHostName())[0].ToString();
            }

            try
            {
                using (var domainContext = new PrincipalContext(ContextType.Domain, Properties.Settings.Default.domainName))
                {
                    using (var foundUser = UserPrincipal.FindByIdentity(domainContext, IdentityType.SamAccountName, userName))
                    {
                        exists = true;
                    }
                }
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 Logging.WriteToLog(ex.Message);
            }

            //using (var domainContext = new PrincipalContext(ContextType.Machine))
            //{
            //    using (var foundUser = UserPrincipal.FindByIdentity(domainContext, IdentityType.SamAccountName, userName))
            //    {
            //        exists = true;
            //    }
            //}
            return exists;
        }

        private void UserNameCheck()
        {
                try
                {
                    DataTable dtUser = this.mgr.ExecuteQuery(string.Concat(new string[] { "SELECT * FROM tbl_UserRegistration where UserName='", this.lblUsername.Text.Trim(), "'" }), "").Tables[0];
                    if (dtUser.Rows.Count > 0)
                    {
                        // MessageBox.Show(string.Concat("Welcome : ", this.txtUserName.Text.Trim()), "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        //Form1 smf = new Form1();
                        id = Convert.ToInt16(dtUser.Rows[0][0]);
                        username = Convert.ToString(dtUser.Rows[0][1]);
                        Name = string.Concat(dtUser.Rows[0][2]);
                        ud.Registration = Convert.ToBoolean(dtUser.Rows[0][5]);
                        ud.FileDetailsReport = Convert.ToBoolean(dtUser.Rows[0][6]);
                        ud.FileRetrieval = Convert.ToBoolean(dtUser.Rows[0][7]);
                        ud.FileReturn = Convert.ToBoolean(dtUser.Rows[0][8]);
                        ud.FileRetrievalReport = Convert.ToBoolean(dtUser.Rows[0][9]);
                        ud.FileSearchReport = Convert.ToBoolean(dtUser.Rows[0][10]);
                        //ud.ReaderMaster = Convert.ToBoolean(dtUser.Rows[0][12]);
                       // ud.Inventory = Convert.ToBoolean(dtUser.Rows[0][15]);
                        ud.RegistrationReport = Convert.ToBoolean(dtUser.Rows[0][13]);
                        ud.LocationChanged = Convert.ToBoolean(dtUser.Rows[0][15]);
                        ud.BulkUpload = Convert.ToBoolean(dtUser.Rows[0][13]);
                        ud.LocationTransferReport = Convert.ToBoolean(dtUser.Rows[0][16]);
                        ud.Usermgmt = Convert.ToBoolean(dtUser.Rows[0][3]);
                        ud.UpdateTime = Convert.ToDateTime(dtUser.Rows[0][4]);
                        ud.ClosureAcknowledgements = Convert.ToBoolean(dtUser.Rows[0][17]);
                        ud.ClosureReport = Convert.ToBoolean(dtUser.Rows[0][18]);
                        ud.ExcelForHandled = Convert.ToBoolean(dtUser.Rows[0][19]);
                        //smf.Show();


                    }
                    else
                    {
                        MessageBox.Show("UserName is Not valid...!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   
                    }
                return;
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Database Connection Error..!\nClick OK to Open Database Connection Setting Page","Database Error",MessageBoxButtons.OK);
                
                    showForm(new DatabaseSetting());

                }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }
        private Form lastForm;
  

        private void showForm(Form frm)
        {
            frm.FormClosed += (sender, ea) =>
            {
                if (object.ReferenceEquals(lastForm, sender)) lastForm = null;

            };
            frm.MdiParent = this;
            frm.Show();

            if (lastForm != null) lastForm.Close();
            lastForm = frm;
            frm.Location = new Point(260,80);
        }

        
        private void btnRegistration_Click(object sender, EventArgs e)
        {
            if (!this.ud.Registration)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                showForm(new Registration());
            }
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAllData_Click(object sender, EventArgs e)
        {

            showForm(new AllData());
        }

        private void btnFileMovementReport_Click(object sender, EventArgs e)
        {
            if (!this.ud.FileDetailsReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
              //  base.Hide();
                //rpt.ShowDialog();
             //   base.Show();
                showForm(new FileDetailsReport());
            }
           
        }

        private void btnTemporaryOutPendingReport_Click(object sender, EventArgs e)
        {
            showForm(new TemporaryOut_Pending_Report());
        }

        private void btnViolationReport_Click(object sender, EventArgs e)
        {

            if (!this.ud.ViolationReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
               // base.Hide();
                //rpt.ShowDialog();
               // base.Show();
                showForm(new ViolationReport());
            }
        }

        private void btnTemporaryOutReport_Click(object sender, EventArgs e)
        {

            if (!this.ud.LocationTransferReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                //base.Hide();
                //rpt.ShowDialog();
               // base.Show();
                showForm(new FileTransferReport());
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {

            if (!this.ud.RegistrationReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
             
                showForm(new RegistrationReports());
            }
        }

        private void btnLocationMaster_Click(object sender, EventArgs e)
        {

            if (!this.ud.ReaderMaster)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
              //  base.Hide();
                //rpt.ShowDialog();
              //  base.Show();
                showForm(new ReaderMaster());
            }
        }

        private void btnUserMgmt_Click(object sender, EventArgs e)
        {
            if (!this.ud.Usermgmt)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                showForm(new UserManagement());
            }

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure want to Logout..?", "Information", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void btnInventoryData_Click(object sender, EventArgs e)
        {

            if (!this.ud.Inventory)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
              //  base.Hide();
                //rpt.ShowDialog();
              //  base.Show();
                showForm(new Inventory());
            }
        }

        private void btnPermanentoutPendingReport_Click(object sender, EventArgs e)
        {
           // showForm(new FileRetrievalReport());
        }

        private void btnFileRetrievalReport_Click(object sender, EventArgs e)
        {
            if (!this.ud.FileRetrievalReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
              //  base.Hide();
                //rpt.ShowDialog();
              //  base.Show();
                showForm(new FileRetrieval_Report());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            showForm(new UpdateTagID());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!this.ud.FileSearchReport)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
               // base.Hide();
                //rpt.ShowDialog();
               // base.Show();
                showForm(new SearchMyfile());
            }

            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

           // pictureBox2.Show();
           //pictureBox1.Hide();
           // if (panel1.Width == 231 && panel3.Width == 231)
           // {
           //     panel1.Width = 46;
           //     panel3.Width = 46;
           // }
           // else
           // {
           //     panel1.Width = 231;
           //     panel3.Width = 231;
           // }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           //pictureBox1.Show();
           // pictureBox2.Hide();
           // if (panel1.Width == 231 && panel3.Width == 231)
           // {
           //     panel1.Width = 46;
           //     panel3.Width = 46;
                
           // }
           // else
           // {
           //     panel1.Width = 231;
           //     panel3.Width = 231;
           // }

        }
        public void DissconnectReader()
        {
            StaticClassReaderB.CloseComPort();
        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnFileIssue_Return_Click(object sender, EventArgs e)
        {
            if (!this.ud.FileRetrieval)
            {
                MessageBox.Show("Permission denied...", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                //  base.Hide();
                // rpt.ShowDialog();
                //  base.Show();
                              
                showForm(new FileRetrieval());
                   
            }
        }

        private void btnApproved_Click(object sender, EventArgs e)
        {
             
            if (!this.ud.FileReturn)
            {
                MessageBox.Show("Permission denied...", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
              //  base.Hide();
                //rpt.ShowDialog();
              //  base.Show();
                showForm(new FileReturn());
            }
          
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btnCloserReport_Click(object sender, EventArgs e)
        {
            if (!this.ud.ClosureReport)
            {
                MessageBox.Show("Permission denied...", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                //  base.Hide();
                //rpt.ShowDialog();
                //  base.Show();
                showForm(new ClosureReport());
            }
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBulkUpload_Click(object sender, EventArgs e)
        {

            if (!this.ud.BulkUpload)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
               // base.Hide();
                //rpt.ShowDialog();
               // base.Show();
                showForm(new BulkUpload());
            }
        }

        private void btnLocationChange_Click(object sender, EventArgs e)
        {

            if (!this.ud.LocationChanged)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
               // base.Hide();
                //rpt.ShowDialog();
                //base.Show();
                showForm(new LocationChange());
            }
        }

        private void btnCLoserAckment_Click(object sender, EventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnCLoserAckment_Click_1(object sender, EventArgs e)
        {
            if (!this.ud.ClosureAcknowledgements)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                showForm(new ClosureAcknowledgements());
            }
        }

        private void btnExcelForHandled_Click(object sender, EventArgs e)
        {
            if (!this.ud.ExcelForHandled)
            {
                MessageBox.Show("Permission denied...", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                Form1 rpt = new Form1();
                rpt.lblUsername.Text = this.lblUsername.Text.Trim();
                rpt.ud = this.ud;
                showForm(new Export_Excel_Handled());
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}