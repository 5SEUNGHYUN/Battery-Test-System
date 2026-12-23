using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls.StageStatus.SubControl
{
    public partial class ChamberInfoControl : UserControl
    {
        public ChamberInfoControl()
        {
            InitializeComponent();
        }

        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            if (GlobalClass.GetChamberIndex() >= 0)
            {
                frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[GlobalClass.GetChamberIndex()].Box.recipe);
                frc.StartPosition = FormStartPosition.CenterScreen;
                frc.ShowDialog();
                frc.Dispose();
                frc = null;
            }
        }

        private void btnRTCodeList_Click(object sender, EventArgs e)
        {
            frmErrorPack fer = new frmErrorPack();
            fer.StartPosition = FormStartPosition.CenterScreen;
            fer.Show();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            string path = string.Empty;
            bool select = false;
            bool ret = false;
            bool msg = false;
            string exception = string.Empty;
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                //saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                saveFileDialog.InitialDirectory = SettingInfoClass.LocalPath;
                saveFileDialog.Filter = "CSV file (*.csv)|*.csv";
                DialogResult result = saveFileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    select = true;
                    path = Path.Combine(Path.GetDirectoryName(saveFileDialog.FileName), saveFileDialog.FileName);
                    Console.WriteLine("선택한 파일 경로: " + path);
                }
            }

            if (select) // save
            {
                // 24.09.09 Capture 기능 추가 - yth
                var chamber = GlobalClass.Chamber[GlobalClass.GetChamberIndex()].Box.mnt;

                FileStream fs = null;
                StreamWriter sw = null;
                Encoding ec = null;
                try
                {
                    if (File.Exists(path)) File.Delete(path);

                    fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                    ec = new UTF8Encoding(false);
                    sw = new StreamWriter(fs, ec);

                    string writeColumn = string.Empty;
                    writeColumn = "InsertedDate";
                    writeColumn += ",Vacuum1,Vacuum2,Vacuum3";

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Step_num";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Operation_mode";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Stop_condition";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Error_code";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Complete";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Cur_operation_mode";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Voltage";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Current";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Capacity";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_PM_Voltage";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_PV_Resistance";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Board_Temperature";
                        writeColumn += ",Ch" + (i + 1).ToString() + "_Battery_Temperature";
                    }
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);

                    DateTime sdt = GlobalFunctionClass.time_t2DateTime(chamber.st.time);
                    DateTime cdt = GlobalFunctionClass.time_t2DateTime(chamber.cur.time);
                    int sms = chamber.st.millitm;
                    int cms = chamber.cur.millitm;
                    TimeSpan dateDiff = cdt - sdt;
                    int msDiff = (cms - sms);
                    if (msDiff < 0) msDiff = (msDiff + 1000) % 1000;
                    string str = dateDiff.ToString("hh':'mm':'ss") + "." + msDiff.ToString("D3");

                    string formattedTime = $"T{str}";
                    string writeData = string.Empty;

                    writeData = formattedTime;
                    writeData += "," + chamber.smc_value[0].ToString("F1");
                    writeData += "," + chamber.smc_value[1].ToString("F1");
                    writeData += "," + chamber.smc_value[2].ToString("F1");

                    string ch_data = string.Empty;
                    for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                    {
                        ch_data = string.Empty;
                        ch_data += "," + chamber.ch[ch].step_num.ToString();
                        ch_data += "," + chamber.ch[ch].operation_mode.ToString();
                        ch_data += "," + chamber.ch[ch].stop_condition.ToString();
                        ch_data += "," + chamber.ch[ch].error_code.ToString();
                        ch_data += "," + chamber.ch[ch].complete.ToString();
                        ch_data += "," + chamber.ch[ch].cur_operation_mode.ToString();
                        ch_data += "," + (chamber.ch[ch].voltage / 10.0).ToString("F1");
                        ch_data += "," + (chamber.ch[ch].current / 10.0).ToString("F1");
                        ch_data += "," + (chamber.ch[ch].capacity / 10.0).ToString("F1");
                        ch_data += "," + (chamber.ch[ch].prevoltage / 10.0).ToString("F1");
                        ch_data += "," + (chamber.ch[ch].interfacial_resistance / 10.0).ToString("F1");
                        ch_data += "," + (chamber.ch[ch].temperature / 10.0).ToString("F1");
                        ch_data += "," + (chamber.batttemperature[ch]).ToString("F1");
                        writeData += ch_data;
                    }
                    sw.WriteLine(writeData);
                    fs.Seek(0, SeekOrigin.End);

                    sw.Flush();
                    ret = true;
                }
                catch (IOException)
                {
                    ret = false;
                    msg = true;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    Console.WriteLine("frmChartOptionView CSV_Create() Exception ex : " + ex.ToString());
                }
                finally
                {
                    if (fs != null)
                    {
                        sw.Close();
                        sw.Dispose();
                    }
                    if (sw != null)
                    {
                        fs.Close();
                        fs.Dispose();
                    }
                }

                if (!ret)
                {
                    if (msg)
                    {
                        frmMessage fm = new frmMessage("CSV File Save Fail!(Close open files)");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                    else
                    {
                        frmMessage fm = new frmMessage("CSV File Save Fail!(" + exception + ")");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("CSV File Save Successful");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void btnColorChange_Click(object sender, EventArgs e)
        {
            frmColorChange fcc = new frmColorChange((int)ColorChangeIndex.RealTime);
            fcc.StartPosition = FormStartPosition.CenterScreen;
            fcc.Show();
        }

        private void btnLoadResultData_Click(object sender, EventArgs e)
        {
            int chamber_index = GlobalClass.GetChamberIndex();
            DateTime sdt = GlobalFunctionClass.time_t2DateTime(GlobalClass.Chamber[chamber_index].Box.mnt.st.time);
            string starttime = sdt.ToString("HH:mm:ss") + "." + GlobalClass.Chamber[chamber_index].Box.mnt.st.millitm.ToString("D3");
            if (starttime != string.Empty && starttime != "-")
            {
                // 시작시간 체크해서 xml파일 찾기, 있으면 결과데이터 로드해서 결과데이터 화면으로 이동
                //135755 test
                //starttime = "135755";
                //string filepath = SettingInfoClass.ResultPath + "Stage" + (boxsel + 1).ToString("D3") + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + starttime + ".xml";
                string formattedTime = DateTime.ParseExact(starttime, "HH:mm:ss.fff", null).ToString("HHmmss");
                string filepath = SettingInfoClass.ResultPath + "Stage" + (GlobalClass.GetChamberIndex() + 1).ToString("D3") + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + formattedTime + ".xml";
                if (File.Exists(filepath))
                {
                    //frm.Menu_Change(false, col, row, false, (int)PageIndex.DataView, (int)DataSubPageIndex.Result, true, DateTime.Today, starttime + ".xml");
                }
                else
                {
                    frmMessage fm = new frmMessage("Result File Not Found");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            else
            {
                frmMessage fm = new frmMessage("Result File Not Found");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void btnRealtimeChart_Click(object sender, EventArgs e)
        {
            frmRealTimeChart frtc = new frmRealTimeChart(GlobalClass.GetChamberIndex());
            frtc.StartPosition = FormStartPosition.CenterScreen;
            frtc.ShowDialog();
            frtc.Dispose();
            frtc = null;

        }

        private void btnHVMonitor_Click(object sender, EventArgs e)
        {
            frmHVMonitoring fhv = new frmHVMonitoring(GlobalClass.GetChamberIndex());
            fhv.StartPosition = FormStartPosition.CenterScreen;
            fhv.Show();
        }
    }
}
