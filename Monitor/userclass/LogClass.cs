using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading;
using Monitor.userclass;
using Monitor.form;
using System.Globalization;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.SettingInfoClass;

namespace Monitor
{
    class LogClass
    {
        private static Queue<string> LogQueue = new Queue<string>();

        private static Queue<string> MESLogQueue = new Queue<string>();

        private static Queue<string> FMSLogQueue = new Queue<string>();


        private static Thread LogWriteTh = null;

        // 23.07.28 PC Error History 추가
        private static Queue<AlarmPack> AlarmWriteQueue = new Queue<AlarmPack>();

        public static void LogStart()
        {
            if (LogWriteTh == null)
            {
                ChamberFolderCreate();
                LogWriteTh = new Thread(new ThreadStart(LogSave));
                LogWriteTh.IsBackground = true;
                LogWriteTh.Start();
            }
        }
        // setting에서 master b'd count 변경 시 Log Add 추가 필요 + FolderCreate가 폴더가 있을때 덮어쓰기 되는지 확인 필요(기존에 파일이있는 폴더가 있으면? -> 폴더생성안함)
        public static void ChamberFolderCreate()
        {
            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                {
                    GlobalFunctionClass.FolderCreate(SettingInfoClass.ErrorHistoryPath+"Chamber\\" + "SBC" + (i + 1)+"-"+(j+1).ToString() + "\\");
                }
            }
        }

        public static void LogStop()
        {
            if(LogWriteTh!=null)
            {
                if (LogWriteTh.IsAlive)
                {
                    LogQueue.Enqueue("EXIT");
                    LogWriteTh.Join();
                    LogWriteTh = null;
                }
            }
        }

        static object _alarm_save_lock = new object();
        public static void AlarmSave(AlarmPack alarmPack)
        {
            lock (_alarm_save_lock)
            {
                AlarmWriteQueue.Enqueue(alarmPack);
            }
        }

        public static void LogSave()
        {
            bool thexit = false;
            string logcmd = "";
            while (!thexit)
            {
                if (LogQueue.Count > 0)
                {
                    logcmd = LogQueue.Dequeue();
                    if (logcmd != null)
                    {
                        if (logcmd.CompareTo("EXIT") == 0)
                        {
                            thexit = true;
                        }
                        else
                        {
                            string path = SettingInfoClass.LogPath + "\\" + "sys\\syslog_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                            FileStream fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                            fs.Seek(0, SeekOrigin.End);
                            StreamWriter sw = new StreamWriter(fs, Encoding.Default);

                            sw.WriteLine(logcmd);
                            int cnt = LogQueue.Count;
                            //while (LogQueue.Count > 0)
                            for (int i = 0; i < cnt; i++)
                            {
                                logcmd = LogQueue.Dequeue();
                                if (logcmd != null)
                                {
                                    if (logcmd.CompareTo("EXIT") == 0)
                                    {
                                        thexit = true;
                                        break;
                                    }
                                    else sw.WriteLine(logcmd);
                                }
                            }

                            sw.Flush();

                            sw.Close();
                            sw.Dispose();
                            fs.Close();
                            fs.Dispose();
                        }
                    }
                }
                else if (MESLogQueue.Count > 0)
                {
                    logcmd = MESLogQueue.Dequeue();
                    if (logcmd != null)
                    {
                        if (logcmd.CompareTo("EXIT") == 0)
                        {
                            thexit = true;
                        }
                        else
                        {
                            string path = SettingInfoClass.LogPath + "\\" + "mes\\meslog_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                            FileStream fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                            fs.Seek(0, SeekOrigin.End);
                            StreamWriter sw = new StreamWriter(fs, Encoding.Default);
                            sw.WriteLine(logcmd);
                            while (MESLogQueue.Count > 0)
                            {
                                logcmd = MESLogQueue.Dequeue();
                                if (logcmd != null)
                                {
                                    if (logcmd.CompareTo("EXIT") == 0)
                                    {
                                        thexit = true;
                                        break;
                                    }
                                    else sw.WriteLine(logcmd);
                                }
                            }
                            sw.Flush();
                            sw.Close();
                            sw.Dispose();
                            fs.Close();
                            fs.Dispose();
                        }
                    }
                }
                else if (FMSLogQueue.Count > 0)
                {
                    logcmd = FMSLogQueue.Dequeue();
                    if (logcmd != null)
                    {
                        if (logcmd.CompareTo("EXIT") == 0)
                        {
                            thexit = true;
                        }
                        else
                        {
                            string path = SettingInfoClass.LogPath + "\\" + "fms\\fmslog_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                            FileStream fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                            fs.Seek(0, SeekOrigin.End);
                            StreamWriter sw = new StreamWriter(fs, Encoding.Default);
                            sw.WriteLine(logcmd);
                            while (FMSLogQueue.Count > 0)
                            {
                                logcmd = FMSLogQueue.Dequeue();
                                if (logcmd != null)
                                {
                                    if (logcmd.CompareTo("EXIT") == 0)
                                    {
                                        thexit = true;
                                        break;
                                    }
                                    else sw.WriteLine(logcmd);
                                }
                            }
                            sw.Flush();
                            sw.Close();
                            sw.Dispose();
                            fs.Close();
                            fs.Dispose();
                        }
                    }
                }
                else if (AlarmWriteQueue.Count > 0)
                {
                    string str = @"log\alarm\alarmlog_" + $"{DateTime.Now.ToString("yyyyMMdd")}" + ".csv";
                    string Path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, str);
                    int cnt = AlarmWriteQueue.Count;
                    for(int i=0;i<cnt;i++)
                    {
                        var alarmPack = AlarmWriteQueue.Dequeue(); 
                        try
                        {
                            object[] tmp = new object[9];
                            alarmPack.clear_time = DateTime.Now;

                            tmp[0] = alarmPack.clear_time.ToString("yyyy-MM-dd HH:mm:ss");
                            tmp[1] = alarmPack.occur_time.ToString("yyyy-MM-dd HH:mm:ss");
                            tmp[2] = alarmPack.bay.ToString() + "-" + alarmPack.floor.ToString();
                            tmp[3] = alarmPack.source;
                            tmp[4] = alarmPack.fbs;//FBS
                            tmp[5] = alarmPack.id.ToString();
                            tmp[6] = alarmPack.value.ToString();
                            tmp[7] = alarmPack.category.ToString();
                            tmp[8] = alarmPack.description;

                            using (StreamWriter file = new StreamWriter(Path, append: true))
                            {
                                string str_tmp = tmp[0] + "," + tmp[1] + "," + tmp[2] + "," + tmp[3] + "," + tmp[4] + "," + tmp[5] + "," + tmp[6] + "," + tmp[7]+"," + tmp[8];

                                file.WriteLine(str_tmp);
                            }
                        }
                        catch (IOException)
                        {

                        }
                    }
                }

                Thread.Sleep(10);
            }
        }

        private static object _lock = new object();

        // 24.05.13 History Level에 따른 LogQueue 추가 여부 선택 
        public static void LogAdd(string msg, HISTORY_LEVEL hl)
        {
            lock (_lock)
            {
                if ((HistoryLogLevelValue == HISTORY_LEVEL.HIGH && hl == HISTORY_LEVEL.MIDDLE) || (HistoryLogLevelValue == HISTORY_LEVEL.HIGH && hl == HISTORY_LEVEL.LOW))
                {
                    return;
                }
                else if (HistoryLogLevelValue == HISTORY_LEVEL.MIDDLE && hl == HISTORY_LEVEL.LOW)
                {
                    return;
                }

                LogQueue.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss.ffff") + "]" + msg);
            }
        }

        private static object _meslock = new object();
        public static void MESLogAdd(string resource, bool response, string msg)
        {
            lock (_meslock)
            {
                MESLogQueue.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss.ffff") + "]" + (response? "> Received: " :"< Sent: ") + resource + "\n" + msg);
            }
        }

        private static object _fmslock = new object();
        public static void FMSLogAdd(string resource, bool response, string msg)
        {
            lock (_fmslock)
            {
                FMSLogQueue.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss.ffff") + "]" + (response ? "> Received: " : "< Sent: ") + resource + "\n" + msg);
            }
        }


        public static void LogPeriodSummery(LogPeriod period)
        {
            string[] logFiles = Directory.GetFiles(SettingInfoClass.LogPath);
            for (int i = 0; i < logFiles.Length; i++)
            {
                string fileName = Path.GetFileNameWithoutExtension(logFiles[i]);
                if (fileName.Split('_').Length == 2)
                {
                    string oldDate = fileName.Split('_')[1];
                    if (DateTime.TryParseExact(oldDate, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                    {
                        if (result < DateTime.Today)
                        {
                            string destPath = SettingInfoClass.LogOldPath + result.ToString("yyyy-MM-dd") + "\\";
                            if (!Directory.Exists(destPath)) GlobalFunctionClass.FolderCreate(destPath);

                            File.Move(logFiles[i], destPath + fileName + DefineClass.CONFIG_EXTENSION);
                        }
                    }
                }
            }
            logFiles = null;

            // log delete
            DateTime Time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            bool infinty_log = false;
            switch (period)
            {
                case LogPeriod.INFINITY:
                    infinty_log = true;
                    break;
                case LogPeriod.WEEK:
                    Time = DateTime.Now.AddDays(-7);
                    break;
                case LogPeriod.MONTH:
                    Time = DateTime.Now.AddMonths(-1);
                    break;
                case LogPeriod.YEAR:
                    Time = DateTime.Now.AddYears(-1);
                    break;
                default: break;
            }
            if (!infinty_log)
            {
                string[] folders = Directory.GetDirectories(SettingInfoClass.LogOldPath);
                for (int i = 0; i < folders.Length; i++)
                {
                    string folderName = Path.GetFileName(folders[i]);
                    if (DateTime.TryParseExact(folderName, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                    {
                        if (DateTime.Compare(Time, result) > 0)
                        {
                            try
                            {
                                Directory.Delete(folders[i], recursive: true);
                            }
                            catch { }
                        }
                    }
                }
            }
        }
        public static void LogPeriodDelete(LogPeriod period)
        {
            System.DateTime Time = new System.DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            bool infinty_log = false;
            switch (period)
            {
                case LogPeriod.INFINITY:
                    infinty_log = true;
                    break;
                case LogPeriod.WEEK:
                    Time = DateTime.Now.AddDays(-7);
                    break;
                case LogPeriod.MONTH:
                    Time = DateTime.Now.AddMonths(-1);
                    break;
                case LogPeriod.YEAR:
                    Time = DateTime.Now.AddYears(-1);
                    break;
                default: break;
            }
            if (!infinty_log)
            {
                DirectoryInfo dir = new DirectoryInfo(GlobalClass.LogPath);
                foreach (FileInfo f in dir.GetFiles())
                {
                    if (f.Name.Contains("mainlog_"))
                    {
                        string s = f.Name.Replace("mainlog_", "").Replace(".txt", "");
                        DateTime Time1 = new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)));
                        if (DateTime.Compare(Time, Time1) > 0)
                            File.Delete(f.FullName);
                    }
                }
                dir = null;
            }
        }
    }
}


