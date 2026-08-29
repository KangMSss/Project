using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MOM_manage
{
    public partial class Join : Form
    {
        public Boolean User_ID_Check = false;
        public Join()
        {
            InitializeComponent();
            ComboBoxSet();

            if (UserData.SerchCheck)
                SetUserData();
        }

        public void SetUserData()
        {
            User_ID_Check = true;
            txtUserID.Text = UserData.gSerchData.serch_ID;
            txtUserName.Text = UserData.gSerchData.serch_Name;
            comUserAge.Text = UserData.gSerchData.serch_Age;
            txtUserPhone.Text = UserData.gSerchData.serch_Phone;
            txtUserHeight.Text = UserData.gSerchData.serch_Height;
            txtUserWeight.Text = UserData.gSerchData.serch_Weight;
            txtUserBMI.Text = UserData.gSerchData.serch_BMI;

            if (UserData.gSerchData.serch_Gender == "M")
                Rbtn1.Checked = true;
            else
                Rbtn2.Checked = true;
        }

        public void ComboBoxSet()
        {
            for (int i = 1; i < 100; i++)
            {
                comUserAge.Items.Add("" + i);
            }
        }

        private void btnIDCheck_Click(object sender, EventArgs e)
        {
            if (!MysqlControl.Join_CheckUSerID(txtUserID.Text.ToString()))
            {
                User_ID_Check = true;
                MessageBox.Show("사용가능한 아이디 입니다");
            }
            else
                MessageBox.Show("이미 등록된 아이디 입니다");
        }

        private void btnJoins_Click(object sender, EventArgs e)
        {
            string str;
            string gender;
            Boolean joinCheck = false;
            if (!UserData.SerchCheck)
            {
                if (User_ID_Check)
                {
                    if (Rbtn1.Checked)
                        gender = "M";
                    else
                        gender = "W";

                    str = "INSERT INTO USER_INFO(USER_ID ,USER_PWD ,USER_NAME ,USER_AGE ,USER_GENDER ,USER_WEIGHT , USER_HEIGHT, USER_BMI ,USER_PHONE ,REG_DT) VALUE('" + txtUserID.Text.ToString() + "' , '"
                        + txtUserPWD1.Text.ToString() + "' , '" + txtUserName.Text.ToString() + "' , " + comUserAge.Text.ToString() + " , '" + gender + "' , " + txtUserWeight.Text.ToString() + " , " + txtUserHeight.Text.ToString() + " , "
                        + txtUserBMI.Text.ToString() + " , '" + txtUserPhone.Text.ToString() + "' , NOW() );";

                    MysqlControl.InsertDB_Data(str);

                    str = "create table " + txtUserID.Text.ToString() + "_TRN_ACT("
                        + "NO int AUTO_INCREMENT,"
                        + "USER_ID char(20),"
                        + "TRN_ID int,"
                        + "WEIGHT double,"
                        + "REP_NO int,"
                        + "SET_NO int,"
                        + "TRN_SPEED double,"
                        + "TRN_PEAK_POWER int,"
                        + "REG_DT datetime,"
                        + "USER_SET char(10),"
                        + "PRIMARY KEY (NO) );";

                    MysqlControl.InsertDB_Data(str);
                    joinCheck = true;
                }
                else
                    MessageBox.Show("아이디 중복 확인을 하세요");

                if (joinCheck)
                {
                    MessageBox.Show("회원 가입이 완료 되었습니다");
                    this.Close();
                }
            }
            else
                MessageBox.Show("회원가입이 되어 있습니다");
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            string str = "";
            if (UserData.SerchCheck)
            {
                str = "";
                //MysqlControl.InsertDB_Data(str);
            }
            else
                MessageBox.Show("회원가입이 되어있지 않습니다");
        }

        private void Join_FormClosed(object sender, FormClosedEventArgs e)
        {
            UserData.SerchCheck = false;
        }
    }
}
