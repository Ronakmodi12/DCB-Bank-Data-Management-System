using DCB_Bank.Properties;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RBI_DataEntry
{
    internal class Connection
    {
        private SqlConnection con1;
       
        // string cipherStr;
        public SqlConnection Get
        {
            get
            {
                return con1;
            }
            
        }
        public string Decrypt()
        {
            string cipherStr;
            string st = System.Windows.Forms.Application.StartupPath;
                //string sname = System.Environment.MachineName;
                string srtcon = "";
                FileStream fs = new FileStream(st + "\\DCBConfig.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                srtcon = sr.ReadLine();

                //----------Decrypt---------

                string EncryptionKey = "MAKV2SPBNI99212";
                byte[] cipherBytes = Convert.FromBase64String(srtcon);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                    cipherStr = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherStr;
            
        }

        public Connection()
        {
            try
            {
                con1 = new SqlConnection(Decrypt());
                this.con1.Open();
            }
            catch (Exception exception)
            {

            }
        }

        public void Closed()
        {
            this.con1.Close();
        }
    }
}