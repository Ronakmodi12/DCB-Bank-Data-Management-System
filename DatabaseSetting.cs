using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCB_Bank
{
    public partial class DatabaseSetting : Form
    {

        string strcon;
        
        public DatabaseSetting()
        {
            InitializeComponent();
        }

        private void DatabaseSetting_Load(object sender, EventArgs e)
        {
            cmbAutenticationType.SelectedIndex = 1;
            cmbDatabseTpe.SelectedIndex = 0;
            //string st = System.Environment.MachineName;
            //txtDatabse_DSN_Name.Text = st.Trim();
        }

        private void btnTestConn_Click(object sender, EventArgs e)
        {
            string strcon = "server=" + txtDatabse_DSN_Name.Text + ";uid=" + txtUserName.Text + ";pwd=" + txtPassword.Text + ";database=" + txtDatabaseName.Text + ";Min Pool Size=20;Max Pool Size=600;Connection Timeout=50";
            SqlConnection con = new SqlConnection(strcon);
            try
            {
                con.Open();
                MessageBox.Show("Connection Created");
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string clearText;

            string st = System.Windows.Forms.Application.StartupPath;
            strcon = "server=" + txtDatabse_DSN_Name.Text + ";uid=" + txtUserName.Text + ";pwd=" + txtPassword.Text + ";database=" + txtDatabaseName.Text + " ;Min Pool Size=20;Max Pool Size=600;Connection Timeout=50";

            //-----------Encryption---------//

            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(strcon);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            FileStream fs = new FileStream(st + "\\DCBConfig.txt", FileMode.Create, FileAccess.Write);
            StreamWriter wr = new StreamWriter(fs);
            wr.WriteLine(clearText);
            wr.Flush();
            wr.Close();
            MessageBox.Show("Settings Saved Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtDatabse_DSN_Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDatabaseName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbAutenticationType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
