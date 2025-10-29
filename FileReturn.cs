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
using ReaderB;
using System.Text.RegularExpressions;
using System.Globalization;

namespace DCB_Bank
{
    public partial class FileReturn : Form
    {
        public byte MaskFlag;
        private string TagID;
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        public DataGridViewRow dgvr;
       private int fOpenComIndex;
       private int fCmdRet = 30;
       private byte fComAdr = 0xff;
       private int frmcomportindex;
       private bool fAppClosed;
       private int ferrorcode;
       private byte fBaud;
       private double fdminfre;
       private double fdmaxfre;
       private byte Maskadr;
       private byte MaskLen;
        TextBox Edit_CmdComAddr = new TextBox();
        ComboBox ComboBox_COM = new ComboBox();
        ComboBox ComboBox_baud2 = new ComboBox();
        public static bool ComOpen = false;
        private string strWriteValue;
        private bool lWrite;
        private string strIVValue1;
        private TextBox textbox2 = new TextBox();
        private bool lWriteTag = false;
        private TextBox txtuid;
        private TextBox Edit_WordPtr = new TextBox();
        private TextBox maskadr_textbox = new TextBox();
        private TextBox maskLen_textBox = new TextBox();
        public static byte[] fPassWord = new byte[4];
        public static bool fIsInventoryScan;


        public FileReturn()
        {
            InitializeComponent();
           
        }

        private bool ConnectReader107()
        {
            int num = 0;
            int num1 = 30;
            this.Edit_CmdComAddr.Text = "FF";
            fComAdr = Convert.ToByte(this.Edit_CmdComAddr.Text, 16);
            try
            {
                if (this.ComboBox_COM.SelectedIndex == 0)
                {
                    fBaud = Convert.ToByte(this.ComboBox_baud2.SelectedIndex);
                    if (fBaud > 2)
                    {
                        fBaud = Convert.ToByte(fBaud + 2);
                    }
                    num1 = StaticClassReaderB.AutoOpenComPort(ref num, ref fComAdr, fBaud, ref frmcomportindex);
                    fOpenComIndex = frmcomportindex;
                    if (num1 == 0)
                    {
                        ComOpen = true;
                        if (fCmdRet == 53 || fCmdRet == 48)
                        {
                            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
                            ComOpen = false;
                            MessageBox.Show("Serial Communication Error or Occupied", "Information");
                            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
                            ComOpen = false;

                        }
                        else
                        {
                            toolStripStatusLabel1.Text = "Reader Connected";
                            // MessageBox.Show("Reader 107 Connected \nClick OK");
                        }

                    }
                    else
                    {
                        toolStripStatusLabel1.Text = "Reader Not Connected";
                        // MessageBox.Show("Reader Not 107 Connected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
            finally
            {
            }
            return ComOpen;

        }
        private string ByteArrayToHexString(byte[] data)
        {
            StringBuilder sb = new StringBuilder(data.Length * 3);
            foreach (byte b in data)
            {
                sb.Append(Convert.ToString(b, 16).PadLeft(2, '0'));
                //sb.Append(Convert.ToString(b, 16));
            }
            return sb.ToString().ToUpper();
        }


        string EPC;
        string str1;
        public string GetRFIDTagID()
        {
            TagID = "";
            int num = 0;
            int num1 = 0;
            byte[] numArray = new byte[5000];
            byte num2 = 0;
            byte num3 = 0;
            byte num4 = 0;
            ListViewItem listViewItem = new ListViewItem();
            fCmdRet = StaticClassReaderB.Inventory_G2(ref fComAdr, num2, num3, num4, numArray, ref num1, ref num, frmcomportindex);
            if (fCmdRet == 1 | fCmdRet == 2 | fCmdRet == 3 | fCmdRet == 4 | fCmdRet == 251)
            {
                byte[] numArray1 = new byte[num1];
                Array.Copy(numArray, 1, numArray1, 0, num1);
                string tag = this.ByteArrayToHexString(numArray1);
                if (tag.Length > 24)
                {
                    this.TagID = tag.Substring(0, 24);
                    EPC = TagID;
                    str1 = EPC.Substring(4, 20);
                }
                else
                {
                    this.TagID = tag;
                }

            }
            return this.TagID;
        }


        private void btnScanTagID_Click(object sender, EventArgs e)
        {
            txtBoxTagID.Clear();
            clearall();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBoxTagID.Text.ToString() == "")
                {
                    MessageBox.Show("Please Scan TagID..!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    string str1 = "select File_OUT from tbl_FileRetrieval where TagID='" + txtBoxTagID.Text.Trim()+"' ";
                    DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];

                    if (dt.Rows[0]["File_OUT"].ToString() != "Permenant Out")
                    {
                        
                        string query = "UPDATE [tbl_FileRetrieval] SET[Return_Date] = '" + dteReturnDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' WHERE TagID = '" + txtBoxTagID.Text.Trim() + "'";
                        mgr.ExecuteQuery(query, "InsertData");
                        MessageBox.Show(string.Concat(" File Return Successfully.. "), "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        WriteTagValue();
                        clearall();
                    }
                    else
                    {
                        MessageBox.Show("This File is Permenant Out","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    }

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something Went Wrong..!");
            }
        }

        private void FileReturn_Load(object sender, EventArgs e)
        {
            fOpenComIndex = -1;
            fComAdr = 0;
            ferrorcode = -1;
            fBaud = 5;
            ComboBox_COM.Items.Clear();
            ComboBox_COM.Items.Add(" AUTO");
            for (int i = 1; i < 13; i++)
                ComboBox_COM.Items.Add(" COM" + Convert.ToString(i));
            ComboBox_COM.SelectedIndex = 0;
            ComboBox_baud2.Items.Add("9600bps");
            ComboBox_baud2.Items.Add("19200bps");
            ComboBox_baud2.Items.Add("38400bps");
            ComboBox_baud2.Items.Add("57600bps");
            ComboBox_baud2.Items.Add("115200bps");
            ComboBox_baud2.SelectedIndex = 3;

            ConnectReader107();
            GetInformation();
            timerReader.Start();
        }


        private void GetInformation()
        {
            string hex1;
            string str;
            int length;
            int i;

            str = "";
            for (i = 0; i < 1; i++)
            {
                str = string.Concat(str, "B4");
            }
            this.strWriteValue = string.Concat(str);
            textbox2.Text = strWriteValue;

        }

        private byte[] HexStringToByteArray(string s)
        {
            s = s.Replace(" ", "");
            byte[] num = new byte[s.Length / 2];
            for (int i = 0; i < s.Length; i = i + 2)
            {
                num[i / 2] = Convert.ToByte(s.Substring(i, 2), 16);
            }
            return num;
        }

        private bool WriteDatFileDataInTag(string p)
        {
            bool flag;
            byte Mem = 0;
            byte num1 = 0;
            byte EPClength = 0;
            byte Writedatalen = 0;
            int WrittenDataNum = 0;
            this.MaskFlag = 0;
            this.maskadr_textbox.Text = "00";
            this.maskLen_textBox.Text = "00";
            byte[] numArray = new byte[320];
            byte[] numArray1 = new byte[230];
            if ((this.maskadr_textbox.Text == "" ? false : !(this.maskLen_textBox.Text == "")))
            {
                Maskadr = Convert.ToByte(this.maskadr_textbox.Text, 16);
                MaskLen = Convert.ToByte(this.maskLen_textBox.Text, 16);
                string str = TagID;

                byte ENum = Convert.ToByte(str.Length / 4);
                EPClength = Convert.ToByte(ENum * 2);
                byte[] EPC = new byte[ENum];
                EPC = this.HexStringToByteArray(str);
                Mem = 1;
                this.Edit_WordPtr.Text = "02";
                string str1 = p;
                this.textbox2.Text = "1";
                byte WordPtr = Convert.ToByte(this.Edit_WordPtr.Text, 16);
                Convert.ToByte(this.textbox2.Text);
                fPassWord = this.HexStringToByteArray("00000000");
                num1 = Convert.ToByte(str1.Length / 4);
                byte[] Writedata = new byte[num1 * 2];
                Writedata = this.HexStringToByteArray(str1);
                Writedatalen = Convert.ToByte(num1 * 2);
                int num7 = 0;
                while (!this.lWrite)
                {
                    fCmdRet = StaticClassReaderB.WriteCard_G2(ref fComAdr, EPC, Mem, WordPtr, Writedatalen, Writedata, fPassWord, Maskadr, MaskLen, this.MaskFlag, WrittenDataNum, EPClength, ref ferrorcode, frmcomportindex);
                    if (fCmdRet != 0)
                    {
                        if (num7 == 25)
                        {
                            this.lWrite = true;
                            MessageBox.Show("Tag Does not Write, so write again");
                            this.lWriteTag = false;
                            str1 = "";
                        }
                        num7++;
                    }
                    else
                    {
                        this.lWrite = true;
                       // MessageBox.Show("Tag Write Successfully");
                        // InsertDB();
                        //WriteCompanySettings();
                        //this.CreatePDFFileName();

                        this.lWriteTag = true;
                       // this.txtuid.Text = "";
                        str1 = "";
                        //txtsqlsno.Text = "";
                        //clear();
                    }
                }
                flag = this.lWriteTag;
            }
            else
            {
                FileReturn.fIsInventoryScan = false;
                flag = this.lWriteTag;
            }
            return flag;
        }
        private void timerReader_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBoxTagID.Text))
            {
                string strTAGId ="";
                strTAGId = GetRFIDTagID();
                if (strTAGId.Length==24)
                {
                    txtBoxTagID.Text = strTAGId.Substring(4, 20);
                }
            }
            return;
        }
        
        private void FileReturn_FormClosing(object sender, FormClosingEventArgs e)
        {
            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
            
        }

        private void WriteTagValue()
        {
            try
            {
                this.lWrite = false;
                if ((this.strWriteValue == "" ? true : this.strWriteValue == null))
                {
                    MessageBox.Show("Search again or RFID Tag Not Found");
                }
                else
                {
                    this.strIVValue1 = "";
                    string str = "";
                    int length = 128 - this.strWriteValue.Length;
                    for (int i = 0; i < 2; i++)
                    {
                        str = string.Concat(str, "0");
                    }
                    this.strIVValue1 = string.Concat(this.strWriteValue, str);
                    if (this.WriteDatFileDataInTag(this.strIVValue1))
                    {
                        this.textbox2.Text = this.strIVValue1;
                        this.strIVValue1 = "";
                        this.strWriteValue = "";
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Some error found try again");
            }
        }
        public void clearall()
        {
            txtBoxTagID.Clear();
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
            txtaprovalForm.Clear();
            txtRetrievalDate.Clear();
            txtReturnDate1.Clear();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReturnDate_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void txtReturnDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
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

        private void txtBoxTagID_TextChanged(object sender, EventArgs e)
        {
            if (txtBoxTagID.Text != "")
            {
                string str1 = "Select * from tbl_FileRetrieval Where TagID = '" + txtBoxTagID.Text + "' and Return_Date Is Null";
                DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];
                if (this.mgr.ExecuteQuery(str1, "GetData").Tables[0].Rows.Count > 0)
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
                    txtRetrievalDate.Text = dt.Rows[0]["RetrievalDate"].ToString();
                    txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();
                    txtRequestorName.Text = dt.Rows[0]["RequestorName"].ToString();

                    txtaprovalForm.Text = dt.Rows[0]["ApprovalFrom"].ToString();
                    //dteReturnDate.Text = dt.Rows[0]["Remark"].ToString();
                }
                else
                {
                    MessageBox.Show("TagID is not Register...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void FileReturn_FormClosed(object sender, FormClosedEventArgs e)
        {
            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
        }
    }
}
