using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Sample6
{
    enum SDCmd : ushort
    {
        SD_FIND = 1,		//Find SecureDongle
        SD_FIND_NEXT = 2,		//Find next
        SD_OPEN = 3,			//Open SecureDongle
        SD_CLOSE = 4,			//Close SecureDongle
        SD_READ,			//Read SecureDongle
        SD_WRITE,			//Write SecureDongle
        SD_RANDOM,			//Generate random
        SD_SEED,			//Generate seed
        SD_READ_USERID = 10,	//Read UID
        SD_CHECK_MODULE = 12,	//Check Module
        SD_CALCULATE1 = 14,	//Calculate1
        SD_CALCULATE2,		//Calculate1
        SD_CALCULATE3,		//Calculate1
        SD_WRITE_ARITHMETIC = 13, //Write Arithmetic
    };

    enum SDErrCode : uint
    {
        ERR_SUCCESS = 0,							//No error
        ERR_NO_PARALLEL_PORT = 0x80300001,		//(0x80300001)No parallel port
        ERR_NO_DRIVER,							//(0x80300002)No drive
        ERR_NO_DONGLE,							//(0x80300003)No SecureDongle
        ERR_INVALID_pWORD,					//(0x80300004)Invalid pword
        ERR_INVALID_pWORD_OR_ID,				//(0x80300005)Invalid pword or ID
        ERR_SETID,								//(0x80300006)Set id error
        ERR_INVALID_ADDR_OR_SIZE,				//(0x80300007)Invalid address or size
        ERR_UNKNOWN_COMMAND,					//(0x80300008)Unkown command
        ERR_NOTBELEVEL3,						//(0x80300009)Inner error
        ERR_READ,								//(0x8030000A)Read error
        ERR_WRITE,								//(0x8030000B)Write error
        ERR_RANDOM,								//(0x8030000C)Generate random error
        ERR_SEED,								//(0x8030000D)Generate seed error
        ERR_CALCULATE,							//(0x8030000E)Calculate error
        ERR_NO_OPEN,							//(0x8030000F)The SecureDongle is not opened
        ERR_OPEN_OVERFLOW,						//(0x80300010)Open SecureDongle too more(>16)
        ERR_NOMORE = 17,								//(0x80300011)No more SecureDongle
        ERR_NEED_FIND,							//(0x80300012)Need Find before FindNext
        ERR_DECREASE,							//(0x80300013)Dcrease error
        ERR_AR_BADCOMMAND,						//(0x80300014)Band command
        ERR_AR_UNKNOWN_OPCODE,					//(0x80300015)Unkown op code
        ERR_AR_WRONGBEGIN,						//(0x80300016)There could not be constant in first instruction in arithmetic 
        ERR_AR_WRONG_END,						//(0x80300017)There could not be constant in last instruction in arithmetic 
        ERR_AR_VALUEOVERFLOW,					//(0x80300018)The constant in arithmetic overflow
        ERR_UNKNOWN = 0x8030ffff,					//(0x8030FFFF)Unkown error
        ERR_RECEIVE_NULL = 0x80300100,			//(0x80300100)Receive null
        ERR_PRNPORT_BUSY = 0x80300101				//(0x80300101)Parallel port busy
    };

    public partial class Form1 : Form
    {
        //Declare variable
        byte[] buffer = new byte[1024];
        uint[] TempHID = new uint[16];
        ushort handle = 0;
        ushort p1 = 0;
        ushort p2 = 0;
        ushort p3 = 0;
        ushort p4 = 0;
        uint lp1 = 0;
        uint lp2 = 0;
        ulong ret = 1;

        Securedongle.SecuredongleControl SD = new Securedongle.SecuredongleControl();

        public Form1()
        {
            InitializeComponent(); // auto genarate
            CustomUI();
        }

        private void CustomUI()
        {
            statusTextBox.ReadOnly = true;
            HIDTextBox.ReadOnly = true;
            //Icon icon = Icon.ExtractAssociatedIcon("Resources/icon.ico");

            string imagePath = @"" + AppDomain.CurrentDomain.BaseDirectory + "Resources/icon.ico";
            using (var stream = File.OpenRead(imagePath))
            {
                this.Icon = new Icon(stream);
            }

            Text = "Write USB License software";



           
this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Set the MaximizeBox to false to remove the maximize box.
            this.MaximizeBox = false;

            // Set the MinimizeBox to false to remove the minimize box.
            this.MinimizeBox = false;

            // Set the start position of the form to the center of the screen.
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        
        private void buttonOpenSecureDongle_Click(object sender, EventArgs e)
        {
            findDongleSecure();
            openDongleSecure();
        }

        private void findDongleSecure()
        {

            //Find SecureDongle
            //SecureDongle Password
            p1 = 0x890F;
            p2 = 0x1A74;
            p3 = 0x9844;    //advance password. Must set to 0 for end user application
            p4 = 0xC60A;    //advance password. Must set to 0 for end user application

            ret = SD.SecureDongle((ushort)SDCmd.SD_FIND, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);

            if (ret != 0)
            {
                HIDTextBox.Text = string.Format("No SecureDongle found, error code: {0}", ret);
                statusTextBox.Text = "Open Secure Dongle failed";
                return;
            } 
            else
            {
                HIDTextBox.Text = string.Format("{0:X8}", lp1);
                TempHID[0] = lp1; //store HID value
            }

            //Find next SecureDongle
            int i = 1;

            while (ret == 0)
            {
                ret = SD.SecureDongle((ushort)SDCmd.SD_FIND_NEXT, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);

                if (ret == 0)
                {
                    TempHID[i] = lp1; //store HID value
                    i += 1;
                }
                else if (ret == 17) //no more dongle
                {
                    break;
                }
            }
        }

        private void openDongleSecure()
        {
            //Open SecureDongle
            //SecureDongle Password
            p1 = 0x890F;
            p2 = 0x1A74;
            p3 = 0x9844;    //advance password. Must set to 0 for end user application
            p4 = 0xC60A;    //advance password. Must set to 0 for end user application

            ret = SD.SecureDongle((ushort)SDCmd.SD_OPEN, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);

            if (ret != 0)
            {
                statusTextBox.Text = "Open Secure Dongle failed";
                writeLicenseButton.Enabled = false;
                return;
            }
            else
            {
                statusTextBox.Text = "Open Secure Dongle Successfully";
                writeLicenseButton.Enabled = true;
            }
        }

        private void buttonWriteLicense_Click(object sender, EventArgs e)
        {
            if(writeData() && writeArithmetic())
            {
                statusTextBox.Text = "Write License Successfully";
            }
            else
            {
                statusTextBox.Text = "Write License failed";
            }
        }

        private bool writeData()
        {
            //Write User Data Zone(UDZ)
            byte[] buffer = new byte[1024];
            buffer[0] = 0x54;
            buffer[1] = 0x02;
            buffer[2] = 0x01;

            ushort p1 = 500;  //Offset of UDZ (UDZ memory position)
            //[500] Rynan 0x54
            //[501] 0x01 Basler camera, 0x02 Cognex camera
            //[502] support level
            //[503] 
            ushort p2 = 4;
            ushort p3 = 0;
            ushort p4 = 0;
            ret = SD.SecureDongle((ushort)SDCmd.SD_WRITE, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);
            if (ret != 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool writeArithmetic()
        {
            //write arithmetic 1
            String arith1 = "B=B&D, A=A+B, C=C-A, D=D|C"; //Arithmetic
            p1 = 0; //start position
            buffer = System.Text.UTF8Encoding.UTF8.GetBytes(arith1);
            ret = SD.SecureDongle((ushort)SDCmd.SD_WRITE_ARITHMETIC, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);
            if (ret != 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SD.SecureDongle((ushort)SDCmd.SD_CLOSE, ref handle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer);
        }
    }
}