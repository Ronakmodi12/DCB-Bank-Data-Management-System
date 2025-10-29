using RBI_DataEntry;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

using System.Text.RegularExpressions;
using System.Globalization;
using ReaderB;

namespace DCB_Bank
{
    public partial class FileRetrieval : Form
    {
        private string TagID;
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        public DataGridViewRow dgvr;
       private int fOpenComIndex;
       private int fCmdRet = 30;
       private byte fComAdr = 255;
        private  int frmcomportindex;
        private  bool fAppClosed;
        private  int ferrorcode;
        private  byte fBaud;
        private  double fdminfre;
        private  double fdmaxfre;
        private  byte Maskadr;
        private  byte MaskLen;
        private TextBox Edit_WordPtr = new TextBox();
        TextBox Edit_CmdComAddr = new TextBox();
        ComboBox ComboBox_COM = new ComboBox();
        ComboBox ComboBox_baud2 = new ComboBox();
        private TextBox txtuid;
        public static bool ComOpen = false;
        private string strWriteValue;
        private bool lWrite;
        private bool lWriteTag = false;
        private string strIVValue1;
        private TextBox textbox2 = new TextBox();
        private string MatchTagID = "0";
        public byte MaskFlag;
        public bool fIsInventoryScan;
        public bool fisinventoryscan_6B;
        public byte[] fOperEPC = new byte[36];
        public byte[] fPassWord = new byte[4];
        public byte[] fOperID_6B = new byte[8];
        public int CardNum1 = 0;
        public bool fTimer_6B_ReadWrite;
        public string fInventory_EPC_List;
        private TextBox txtWriteEPC;
        private Button btnWriteEPC;
        private Button button2;
        private GroupBox gBoxEPCWrite;
        private GroupBox gBoxReaderConnect;
        private Button button3;
        private TextBox txtport;
        private string fExtension;
        private Button btnRead;
        private int WriteIndex = 0;
        private TextBox maskadr_textbox = new TextBox();
        private TextBox maskLen_textBox = new TextBox();

        public FileRetrieval()
        {
            InitializeComponent();

        }
        string File_OUT = string.Empty;
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (txtBoxTagID.Text.ToString() == "")
            {
                MessageBox.Show("Please Scan TagID..!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtRequestorName.Text.ToString() == "")
            {
                MessageBox.Show("Please Enter Requestor Name..!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtaprovalForm.Text.ToString() == "")
            {
                MessageBox.Show("Please Fill Approval From..!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (RadiobtnPermanent.Checked == false && RadiobtnTemporary.Checked == false)
            {
                MessageBox.Show("Please Select File Out Option..!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //if (txtReturnDate.Text.ToString() == "")
            //{
            //    MessageBox.Show("Please Enter Expected Return Date...!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            if (txtEmailID.Text.ToString() == "")
            {
                MessageBox.Show("Please Enter Email ID...!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {

                string File = string.Empty;
                if (RadiobtnPermanent.Checked)
                {
                    File = "Permenant Out";
                }
                else if (RadiobtnTemporary.Checked)
                {
                    File = "Temporary Out";
                }
                string str1 = "Select * from [tbl_FileRetrieval] Where TagID = '" + txtBoxTagID.Text + "' and Return_Date Is Null";
                DataTable dt = this.mgr.ExecuteQuery(str1, "GetData").Tables[0];
                if (dt.Rows.Count < 1)
                {
                    Manager manager = this.mgr;
                    string query = "INSERT INTO tbl_FileRetrieval(TagID,InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,RequestorName,RetrievalDate,ApprovalFrom,File_OUT,Email_Id,Remarks,ExpectedReturn_Date)VALUES('" + txtBoxTagID.Text.Trim() + "','" + txtInwardNo.Text.Trim() + "','" + txtCustomerName.Text.Trim() + "','" + txtCustomerLoanNo.Text.Trim() + "','" + txtCustomerID.Text.Trim() + "','" + txtFileLocation.Text.Trim() + "','" + txtLinkLoanACNo1.Text.Trim() + "','" + txtLinkLoanACNo2.Text.Trim() + "','" + txtLinkLoanACNo3.Text.Trim() + "','" + txtLinkLoanACNo4.Text.Trim() + "','" + txtLinkLoanACNo5.Text.Trim() + "','" + txtLinkLoanACNo6.Text.Trim() + "','" + txtProductName.Text.Trim() + "','" + txtSourcingBranch.Text.Trim() + "','" + txtRequestorName.Text.Trim() + "','" + dteRetrievalDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "','" + txtaprovalForm.Text.Trim() + "','" + File + "','" + txtEmailID.Text.Trim() + "','" + txtRamark.Text.Trim() + "','" + dteExReturnDate.Value.ToString("yyyy-MM-dd") + "')";
                    manager.ExecuteQuery(query, "InsertData");

                    MessageBox.Show(string.Concat(File + " File Retrieve Successfully.."), "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.WriteTagValue();
                }

                else
                {
                    MessageBox.Show("This File is Already Retrieve", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            Clearall();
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
                this.fPassWord = this.HexStringToByteArray("00000000");
                num1 = Convert.ToByte(str1.Length / 4);
                byte[] Writedata = new byte[num1 * 2];
                Writedata = this.HexStringToByteArray(str1);
                Writedatalen = Convert.ToByte(num1 * 2);
                int num7 = 0;
                while (!this.lWrite)
                {
                     fCmdRet = StaticClassReaderB.WriteCard_G2(ref fComAdr, EPC, Mem, WordPtr, Writedatalen, Writedata, this.fPassWord, Maskadr, MaskLen, this.MaskFlag, WrittenDataNum, EPClength, ref ferrorcode, frmcomportindex);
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
                        //MessageBox.Show("Tag Write Successfully");
                        this.lWriteTag = true;
                        //this.txtuid.Text = "";
                        str1 = "";
                        //txtsqlsno.Text = "";
                        //clear();
                    }
                }
                flag = this.lWriteTag;
            }
            else
            {
                this.fIsInventoryScan = false;
                flag = this.lWriteTag;
            }
            return flag;
        }

        private void FileIssue_Load(object sender, EventArgs e)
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
                str = string.Concat(str, "F4");
            }
            this.strWriteValue = string.Concat(str);
            textbox2.Text = strWriteValue;
        }
        private void btnScanTagID_Click(object sender, EventArgs e)
        {
            Clearall();
            
        }

        private void Clearall()
        {
            txtInwardNo.Clear();
            txtCustomerName.Clear();
            txtCustomerLoanNo.Clear();
            txtCustomerID.Clear();
            txtLinkLoanACNo6.Clear();
            txtLinkLoanACNo5.Clear();
            txtLinkLoanACNo4.Clear();
            txtLinkLoanACNo3.Clear();
            txtLinkLoanACNo2.Clear();
            txtLinkLoanACNo1.Clear();
            txtProductName.Clear();
            txtSourcingBranch.Clear();
            txtBoxTagID.Clear();
            txtRequestorName.Clear();
            txtaprovalForm.Clear();
            txtFileLocation.Clear();
            textBox1.Clear();
            //txtReturnDate.Clear();
            txtEmailID.Clear();
            txtRamark.Clear();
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


            //int port = 0;
            //int openresult;
            //openresult = 30;
            //Cursor = Cursors.WaitCursor;
            //Edit_CmdComAddr.Text = "FF";
            //fComAdr = Convert.ToByte(Edit_CmdComAddr.Text, 16);
            //try
            //{
            //    if (ComboBox_COM.SelectedIndex == 0)//Auto
            //    {
            //        fBaud = Convert.ToByte(ComboBox_baud2.SelectedIndex);
            //        if (fBaud > 2)
            //        {
            //            fBaud = Convert.ToByte(fBaud + 2);
            //        }
            //        openresult = StaticClassReaderB.AutoOpenComPort(ref port, ref fComAdr, fBaud, ref frmcomportindex);
            //        fOpenComIndex = frmcomportindex;
            //    if (openresult == 0)
            //    {
            //        ComOpen = true;
            //        if ((fCmdRet == 0x35) | (fCmdRet == 0x30))
            //        {
            //            MessageBox.Show("Serial Communication Error or Occupied", "Information");
            //            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
            //            ComOpen = false;
            //        }
            //        else
            //        {
            //            toolStripStatusLabel1.Text = "Reader Connected";
            //            // MessageBox.Show("Reader 107 Connected \nClick OK");
            //        }
            //        return;
            //    }
            //    else
            //    {
            //        toolStripStatusLabel1.Text = "Reader Not Connected";
            //        // MessageBox.Show("Reader Not 107 Connected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //}
            //finally
            //{
            //    Cursor = Cursors.Default;
            //}
            //return;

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
                    //EPC = TagID;
                    //str1= EPC.Substring(4, 20);
                }
                else
                {
                    this.TagID = tag;
                }

            }
            return this.TagID;
        }
        private void timerReader_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBoxTagID.Text))
            {
                string strtgID = "";
                strtgID = GetRFIDTagID();
                if (strtgID.Length==24)
                {
                    txtBoxTagID.Text = strtgID.Substring(4, 20);
                }
            } 
        }

        
        private void FileRetrieval_FormClosing(object sender, FormClosingEventArgs e)
        {
            StaticClassReaderB.CloseSpecComPort(frmcomportindex);
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void dteRetrievalDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtRequestorName_KeyPress(object sender, KeyPressEventArgs e)
        {
            lblRetrivalName.Visible = false;

        }

        private void txtaprovalForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            lblApproval.Visible = false;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            //if (dateTimePicker1.Value >= DateTime.Today)
            //{
            //    dateTimePicker1.Value = dateTimePicker1.Value;
            //}
            //else
            //{
            //    MessageBox.Show("You Can Not select Past Date","",MessageBoxButtons.OK,MessageBoxIcon.Hand);
            //    dateTimePicker1.Value = DateTime.Today;
            //}
        }

        private void RadiobtnPermanent_CheckedChanged(object sender, EventArgs e)
        {
            // txtReturnDate.Hide();
            dteExReturnDate.Hide();
            label1.Hide();
            label22.Hide();
        }

        private void RadiobtnTemporary_CheckedChanged(object sender, EventArgs e)
        {
            //txtReturnDate.Visible = true;
            dteExReturnDate.Visible = true;
            label1.Visible = true;
            label22.Visible = true;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Email Attachment";
            fdlg.InitialDirectory = @"c:\";
            fdlg.Filter = "All files (*.*)|*.*|All files (*.*)|*.*";
            fdlg.FilterIndex = 2;
            fdlg.RestoreDirectory = true;
            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fdlg.FileName;
            }
        }

        private void txtEmailID_Leave(object sender, EventArgs e)
        {

        }

        private void txtReturnDate_TextChanged(object sender, EventArgs e)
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

        private void txtEmailID_Leave_1(object sender, EventArgs e)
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

        private void txtBoxTagID_TextChanged(object sender, EventArgs e)
        {
            if (txtBoxTagID.Text != "")
            {
                string str1 = "Select InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch from tbl_Registration Where TagID = '" + txtBoxTagID.Text + "';";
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
                    txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();

                    txtSourcingBranch.Text = dt.Rows[0]["SourcingBranch"].ToString();
                     

                }
                else
                {
                    MessageBox.Show("TagID is not Register...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
