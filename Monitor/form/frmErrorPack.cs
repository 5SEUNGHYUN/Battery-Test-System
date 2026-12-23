using DeepL;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmErrorPack : Form
    {
        public frmErrorPack()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvErrorpack, true);
        }

        async public Task<string> runTranslator(string text, string from, string to)
        {
            try
            {
                //var options = new TranslatorOptions { sendPlatformInfo = false };
                var translator = new Translator(SettingInfoClass.DEEPL_AI_API);
                DeepL.Model.TextResult textResult = await translator.TranslateTextAsync(text, from, to);
                return textResult.Text;
            }
            catch (Exception ex)
            {
                // 오류처리는 self
                throw new Exception($"deepL error : {ex.Message}");
            }
        }

        private void frmErrorPack_Load(object sender, EventArgs e)
        {
#if false //노스볼트용
            dgvErrorpack.SuspendLayout();
            dgvErrorpack.Rows.Clear();
            dgvErrorpack.Rows.Add(GlobalClass.ErrorCodeConvert_NORTHVOLT.Count);
            int index = 0;
            for (int i=0; i < (int)EnumClass.ALARM_CODE.END_FAIL; i++)
            {
                if (GlobalClass.ErrorCodeConvert_NORTHVOLT.TryGetValue(i , out (int id, int val, int cat) unit))
                {
                    dgvErrorpack.Rows[index].Cells[0].Value = i.ToString();
                    dgvErrorpack.Rows[index].Cells[1].Value = unit.id.ToString();
                    dgvErrorpack.Rows[index].Cells[2].Value = unit.val.ToString();
                    dgvErrorpack.Rows[index].Cells[3].Value = unit.cat.ToString();

                    if (i < (int)EnumClass.ALARM_CODE.SBC_FAIL)
                    {
                        if (i < DescriptionClass.ALARM_CODE_DESCRIPTION.Length)
                            dgvErrorpack.Rows[index].Cells[4].Value = DescriptionClass.ALARM_CODE_DESCRIPTION[i];
                    }
                    else if (i < (int)EnumClass.ALARM_CODE.PLC_FAIL)
                    {
                        if (DescriptionClass.SBC_ALARM_DESCRIPTION.TryGetValue(i - (int)EnumClass.ALARM_CODE.SBC_FAIL, out (string des, int trou) unit_sbc))
                        {
                            dgvErrorpack.Rows[index].Cells[4].Value = unit_sbc.des;
                            dgvErrorpack.Rows[index].Cells[5].Value = unit_sbc.trou > 0 ? "Stop" : "Channel Stop";
                        }
                    }
                    else
                    {
                        if (GlobalClass.ERROR_PACK_PLC.TryGetValue(i - (int)EnumClass.ALARM_CODE.PLC_FAIL, out (string des, string trou) unit_plc))
                        {
                            dgvErrorpack.Rows[index].Cells[4].Value = unit_plc.des;
                            dgvErrorpack.Rows[index].Cells[5].Value = unit_plc.trou;
                        }
                    }

                    //var filePath = @"AITranslatorDescription.xml";
                    //if (dgvErrorpack.Rows[index].Cells[4].Value.ToString().Length > 0)
                    //{
                    //    //AI 번역
                    //    string control_text = dgvErrorpack.Rows[index].Cells[4].Value.ToString();
                    //    string eng = string.Empty;
                    //    string kor = string.Empty;
                    //    string swe = string.Empty;
                    //    if (GlobalFunctionClass.GetEntryByName(filePath, control_text, ref eng, ref kor, ref swe))
                    //    {
                            
                    //        if (SettingInfoClass.LANG.CompareTo(LanguageCode.Korean) == 0) dgvErrorpack.Rows[index].Cells[4].Value = kor;
                    //        else if (SettingInfoClass.LANG.CompareTo(LanguageCode.Swedish) == 0) dgvErrorpack.Rows[index].Cells[4].Value = swe;
                    //        else if (SettingInfoClass.LANG.CompareTo(LanguageCode.English) == 0) dgvErrorpack.Rows[index].Cells[4].Value = eng;
                    //    }
                    //    else
                    //    {
                    //        var task = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Korean));
                    //        task.Wait();  // 기다림. 이거 없으면 코드 계속 실행

                    //        var task1 = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Swedish));
                    //        task1.Wait();  // 기다림. 이거 없으면 코드 계속 실행
                    //        if (task.Result != null)
                    //        {
                    //            GlobalFunctionClass.AddEntryToXml(filePath, "description", control_text, task.Result, task1.Result);
                    //            if (SettingInfoClass.LANG.CompareTo(LanguageCode.Korean) == 0) dgvErrorpack.Rows[index].Cells[4].Value = task.Result;
                    //            else if (SettingInfoClass.LANG.CompareTo(LanguageCode.Swedish) == 0) dgvErrorpack.Rows[index].Cells[4].Value = task1.Result;
                    //        }
                    //    }
                    //}
                    index++;
                }
                //dgvErrorpack.Rows[i].Cells[3].Value = data.cat.ToString();

            }
            dgvErrorpack.ResumeLayout();

            /*
            dgvErrorpack.Rows.Clear();
            dgvErrorpack.Rows.Add(GlobalClass.ERROR_PACK.Count);
            dgvPLCAlarm.Rows.Clear();
            //dgvPLCAlarm.Rows.Add(GlobalClass.PLC_Alarm_Pack.Count);

            // 행 별로 추가 2중 for문
            
            dgvInterlock.Rows.Clear();
            //dgvInterlock.Rows.Add(GlobalClass.PLC_Interlock_Cause_List.Length);

            dgvErrorpack.SuspendLayout();
            dgvPLCAlarm.SuspendLayout();
            dgvInterlock.SuspendLayout();
            int cnt = 0;
            foreach (var error in GlobalClass.ERROR_PACK)
            {
                // code, type, description, policy, point of occurrence
                // 0, 2 열은 dictionary 사용
                // 1,3,4 열은 fix 해두기
                int code = error.Key;
                string[] error_split = error.Value.Split('|');
                object[] temp = new object[4];
                temp[0] = code; // code
                temp[1] = code < 20 ? "basic" : (code < GlobalClass.SafetyMaxIndex ? (code < 96 ? "GP" : "OP") : "fault"); // type
                temp[2] = error_split[0]; // description
                temp[3] = error_split[1]; // policy
                dgvErrorpack.Rows[cnt++].SetValues(temp);
                temp = null;
            }
            cnt = 0;
            */
            /*
            foreach (var error in GlobalClass.PLC_Alarm_Pack)
            {
                // code, description
                int code = error.Key;
                object[] temp = new object[2];
                temp[0] = error.Key;// code
                temp[1] = error.Value; // description
                dgvPLCAlarm.Rows[cnt++].SetValues(temp);
                temp = null;
            }
            int rowCnt = 0;
            bool gray = false;
            for (int i = 0; i < GlobalClass.PLC_Interlock_Cause_List.Length; i++)
            {
                if (GlobalClass.PLC_Interlock_Output_List[i] != string.Empty)
                {
                    gray = !gray;
                    dgvInterlock.Rows.Add(GlobalClass.PLC_Interlock_Cause_List[i].Split(',').Length);
                    string[] causeList = GlobalClass.PLC_Interlock_Cause_List[i].Split(',');
                    for (int j = 0; j < causeList.Length; j++)
                    {
                        object[] temp = new object[3];
                        if (j == 0)
                        {

                            temp[0] = (i + 1);// code
                            temp[1] = GlobalClass.PLC_Interlock_Output_List[i]; // description
                        }
                        else
                        {
                            temp[0] = "";// code
                        }
                        temp[2] = causeList[j].Trim();
                        dgvInterlock.Rows[rowCnt].SetValues(temp);
                        if (gray)
                        {
                            dgvInterlock.Rows[rowCnt].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                        }
                        else
                        {
                            dgvInterlock.Rows[rowCnt].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.LightGray);
                        }
                        rowCnt++;
                        temp = null;
                    }
                }
            }*/

            //dgvErrorpack.ResumeLayout();
            //dgvPLCAlarm.ResumeLayout();
            //dgvInterlock.ResumeLayout();

#else //제이스텍용
            dgvErrorpack.SuspendLayout();
            dgvErrorpack.Rows.Clear();

            // 키(인덱스)가 있는 sbc알람
            var sbcKeys = DescriptionClass.SBC_ALARM_DESCRIPTION.Keys
                            .Where(k => k >= 0)
                            .OrderBy(k => k)
                            .ToList();

            int alarmCount = DescriptionClass.ALARM_CODE_DESCRIPTION.Length - 160; // 인덱스 160번 부터 제이스텍 PC 알람
            int JasTechAlarmStartIndex = Math.Max(0, DescriptionClass.ALARM_CODE_DESCRIPTION.Length - alarmCount);

            var JasTechAlarmList = new List<string>();
            for (int i = JasTechAlarmStartIndex; i < DescriptionClass.ALARM_CODE_DESCRIPTION.Length; i++)
            {
                string s = DescriptionClass.ALARM_CODE_DESCRIPTION[i];
                if (!string.IsNullOrEmpty(s))
                    JasTechAlarmList.Add(s);
            }

            int totalRows = sbcKeys.Count + JasTechAlarmList.Count;
            dgvErrorpack.Rows.Add(totalRows);
            int row = 0;

            foreach (var key in sbcKeys)
            {
                var (description, troubleshooting) = DescriptionClass.SBC_ALARM_DESCRIPTION[key];

                dgvErrorpack.Rows[row].Cells[0].Value = key.ToString();
                dgvErrorpack.Rows[row].Cells[4].Value = description;
                dgvErrorpack.Rows[row].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                //dgvErrorpack.Rows[row].Cells[5].Value = (troubleshooting > 0) ? "Channel Stop" : "All Channel Stop";
                row++;
            }

            foreach (var description in JasTechAlarmList)
            {
                dgvErrorpack.Rows[row].Cells[0].Value = "-";
                dgvErrorpack.Rows[row].Cells[4].Value = description;
                dgvErrorpack.Rows[row].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                row++;
            }
            dgvErrorpack.ResumeLayout();
#endif
        }
    }
}
