using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    public partial class UserAccountSettingControl : UserControl
    {
        public object Globalclass { get; private set; }
        frmMain frm;
        public UserAccountSettingControl(frmMain frm)
        {
            InitializeComponent();

            List<UserAccountGrade> tempGrade = new List<UserAccountGrade>();
            List<UserAccountData> tempUser = new List<UserAccountData>();
            LoadUserGrade(out tempGrade);
            if (tempGrade.Count > 0) GlobalClass.UserAccountGradeInfo = tempGrade.ToList();
            LoadUserData(out tempUser);
            if (tempUser.Count > 0) GlobalClass.UserAccountInfo = tempUser.ToList();
            tempUser = null;
            tempGrade = null;

            for (int i = 0; i < GlobalClass.UserAccountGradeInfo.Count; i++)
            {
                object[] obj = new object[2];
                obj[0] = dgvGrade.Rows.Count + 1;
                obj[1] = GlobalClass.UserAccountGradeInfo[i].Name;
                dgvGrade.Rows.Add(obj);
                obj = null;
            }
            for (int i = 0; i < GlobalClass.UserAccountInfo.Count; i++)
            {
                object[] obj = new object[5];
                obj[0] = GlobalClass.UserAccountInfo[i].ID;
                obj[1] = GlobalClass.UserAccountInfo[i].Password;
                obj[2] = GlobalClass.UserAccountInfo[i].Name;
                obj[3] = GlobalClass.UserAccountInfo[i].Department;
                obj[4] = GlobalClass.UserAccountInfo[i].Grade;
                dgvUserList.Rows.Add(obj);
                obj = null;
            }
        }

        public void AccountEnable(int sel, bool enable)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    switch (sel)
                    {
                        case (int)ACCOUNT_GRADE_OBJECT.ACCOUNT: // account
                            tableLayoutPanel1.Enabled = enable;
                            break;
                    }
                });
            }
            catch (Exception ex)
            {
                Trace.WriteLine("FacilityManagementControl AccountEnable Exception : " + ex.Message);
            }
        }

        private void btGradeAdd_Click(object sender, EventArgs e)
        {
            UserAccountGrade grade = new UserAccountGrade();
            grade.UsedObject = new bool[GlobalClass.MAX_GRADE_OBJECT];
            grade.Name = tbGradeName.Text;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.STAGE_STATUS] = tbStageStatus.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.REALTIME_CHANNEL] = tbRealtimeChannel.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MAINTENANCE] = tbMaintenance.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MANAGEMENT] = tbManagement.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.PACKML] = tbPackML.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.DATA_VIEW] = tbDataView.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RESULT_DATA] = tbResultData.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA] = tbContactData.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RECIPE_EDIT] = tbRecipeEdit.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.START_STOP] = tbStartStop.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ERROR_LOG] = tbErrorLog.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.EQUIPMENT_MANAGEMENT] = tbEquipmentManagement.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CALIBRATION] = tbCalibration.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL] = tbFanControl.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.SETTING] = tbSetting.Checked;
            grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ACCOUNT] = tbAccount.Checked;
            GlobalClass.UserAccountGradeInfo.Add(grade);
            SaveUserGrade(GlobalClass.UserAccountGradeInfo);

            object[] obj = new object[2];
            obj[0] = dgvGrade.Rows.Count + 1;
            obj[1] = tbGradeName.Text;
            dgvGrade.Rows.Add(obj);
            obj = null;

            // ini save

        }

        private void btGradeDel_Click(object sender, EventArgs e)
        {
            int index = dgvGrade.SelectedRows[0].Index;
            dgvGrade.Rows.RemoveAt(index);
            GlobalClass.UserAccountGradeInfo.RemoveAt(index);
            SaveUserGrade(GlobalClass.UserAccountGradeInfo);
        }

        private void cbGrade_DropDown(object sender, EventArgs e)
        {
            cbGrade.Items.Clear();
            foreach (UserAccountGrade grade in GlobalClass.UserAccountGradeInfo)
            {
                cbGrade.Items.Add(grade.Name);
            }
        }

        private void dgvGrade_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dgv = sender as DataGridView;

            UserAccountGrade grade = GlobalClass.UserAccountGradeInfo[dgv.SelectedRows[0].Index];
            tbStageStatus.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.STAGE_STATUS];
            tbRealtimeChannel.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.REALTIME_CHANNEL];
            tbMaintenance.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MAINTENANCE];
            tbManagement.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MANAGEMENT];
            tbPackML.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.PACKML];
            tbDataView.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.DATA_VIEW];
            tbResultData.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RESULT_DATA];
            tbContactData.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA];
            tbRecipeEdit.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RECIPE_EDIT];
            tbStartStop.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.START_STOP];
            tbErrorLog.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ERROR_LOG];
            tbEquipmentManagement.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.EQUIPMENT_MANAGEMENT];
            tbCalibration.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CALIBRATION];
            tbFanControl.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL];
            tbSetting.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.SETTING];
            tbAccount.Checked = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ACCOUNT];
        }

        private void btUserAdd_Click(object sender, EventArgs e)
        {
            if (cbGrade.SelectedIndex > -1)
            {
                UserAccountData uad = new UserAccountData();
                object[] obj = new object[5];
                obj[0] = uad.ID = tbID.Text;
                obj[1] = uad.Password = tbPassword.Text;
                obj[2] = uad.Name = tbName.Text;
                obj[3] = uad.Department = tbDepartment.Text;
                obj[4] = uad.Grade = cbGrade.SelectedItem.ToString();
                GlobalClass.UserAccountInfo.Add(uad);
                SaveUserData(GlobalClass.UserAccountInfo);
                dgvUserList.Rows.Add(obj);
                obj = null;
            }
            else
            {
                frmMessage fm = new frmMessage("Please select Grade.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void btUserDel_Click(object sender, EventArgs e)
        {
            int index = dgvUserList.SelectedRows[0].Index;
            dgvUserList.Rows.RemoveAt(index);
            GlobalClass.UserAccountInfo.RemoveAt(index);
            SaveUserData(GlobalClass.UserAccountInfo);
        }

        private void dgvUserList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUserList.Columns[e.ColumnIndex].Name == "PasswordColumn" && e.RowIndex >= 0)
            {
                string passwordValue = new string('*', e.Value.ToString().Length);
                e.Value = passwordValue;
            }
        }

        public static void SaveUserData(List<UserAccountData> userDataList)
        {
            SaveData(userDataList, SettingInfoClass.LocalPath + "userAccount.uai");
        }

        public static void SaveUserGrade(List<UserAccountGrade> userGradeList)
        {
            SaveData(userGradeList, SettingInfoClass.LocalPath + "userGrade.uai");
        }

        public static void LoadUserData(out List<UserAccountData> userDataList)
        {
            LoadData(out userDataList, SettingInfoClass.LocalPath + "userAccount.uai", true);
        }

        public static void LoadUserGrade(out List<UserAccountGrade> userGradeList)
        {
            LoadData(out userGradeList, SettingInfoClass.LocalPath + "userGrade.uai", false);
        }

        private static void SaveData<T>(List<T> dataList, string filePath)
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    binaryFormatter.Serialize(fileStream, dataList);
                }

                Console.WriteLine($"데이터가 성공적으로 저장되었습니다. 경로: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"데이터 저장 중 오류 발생: {ex.Message}");
            }
        }

        private static void LoadData<T>(out List<T> dataList, string filePath, bool account)
        {
            dataList = new List<T>();

            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    dataList = (List<T>)binaryFormatter.Deserialize(fileStream);
                }

                Console.WriteLine($"데이터가 성공적으로 로드되었습니다. 경로: {filePath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"저장된 파일이 없습니다. 새로운 파일을 생성합니다. 경로: {filePath}");

                if (account)
                {
                    string gradeName = "Empty";
                    if (GlobalClass.UserAccountGradeInfo.Count > 0)
                    {
                        UserAccountGrade grade = GlobalClass.UserAccountGradeInfo[0];
                        gradeName = grade.Name;
                    }
                    UserAccountData uad = new UserAccountData();
                    object[] obj = new object[5];
                    obj[0] = uad.ID = "admin";
                    obj[1] = uad.Password = "admin";
                    obj[2] = uad.Name = "admin";
                    obj[3] = uad.Department = "SW";
                    obj[4] = uad.Grade = gradeName;
                    GlobalClass.UserAccountInfo.Add(uad);
                    SaveData(GlobalClass.UserAccountInfo, filePath);
                }
                else
                {
                    UserAccountGrade grade = new UserAccountGrade();
                    grade.UsedObject = new bool[GlobalClass.MAX_GRADE_OBJECT];
                    grade.Name = "admin";
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.STAGE_STATUS] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.REALTIME_CHANNEL] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MAINTENANCE] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.MANAGEMENT] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.PACKML] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.DATA_VIEW] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RESULT_DATA] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RECIPE_EDIT] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.START_STOP] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ERROR_LOG] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.EQUIPMENT_MANAGEMENT] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CALIBRATION] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.SETTING] = true;
                    grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ACCOUNT] = true;
                    GlobalClass.UserAccountGradeInfo.Add(grade);
                    SaveData(GlobalClass.UserAccountGradeInfo, filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"데이터 로드 중 오류 발생: {ex.Message}");
            }
        }
    }
}
