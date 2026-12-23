using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.userclass
{
    public class RecipeInfoClass
    {
        private string recipe_name = string.Empty;
        private bool recipe_file = false;
        private RecipePackData _rcpinfo;
        private RecipePackData _rcpinfo_Buf;
        public RecipePackData rcpinfo 
        { 
            get
            {
                return _rcpinfo;
            }
            set
            {
                _rcpinfo = value;
                recipe_file = false;
            }
        }

        public bool recipe_file_load_check
        {
            get
            {
                return recipe_file;
            }
        }

        public string rcpname
        {
            get
            {
                return recipe_name;
            }
        }
        
        public string modifytime
        {
            get
            {
                if (recipe_name == string.Empty)
                {
                    //return "0000-00-00 00:00:00";
                    return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); //현재시간이 들어간 레시피를 내려줘야지 알람에 발생시간이 적용된다함 -> 유팀장님 요청 251002
                }

                return File.GetLastWriteTime(recipe_name).ToString("yyyy-MM-dd HH:mm:ss"); 
            }
        }

        public string contents
        {
            get
            {
                return IniClass.GetIniValue("NOTE", "CONTENTS", recipe_name); 
            }
        }
        
        public RecipeInfoClass()
        {
            _rcpinfo = new RecipePackData();
            _rcpinfo.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
            _rcpinfo.recipe_cnt = 0;
            _rcpinfo.contact.data = new string[GlobalClass.MAX_CONTACT_LIST];
            _rcpinfo.protection.data = new string[GlobalClass.MAX_PROTECTION_LIST];
            for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
            {
                _rcpinfo.recipe[i].data = new string[GlobalClass.MAX_RECIPE_LIST];
            }
            _rcpinfo_Buf = new RecipePackData();
            _rcpinfo_Buf.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
            _rcpinfo_Buf.recipe_cnt = 0;
            _rcpinfo_Buf.contact.data = new string[GlobalClass.MAX_CONTACT_LIST];
            _rcpinfo_Buf.protection.data = new string[GlobalClass.MAX_PROTECTION_LIST];
            for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
            {
                _rcpinfo_Buf.recipe[i].data = new string[GlobalClass.MAX_RECIPE_LIST];
            }
            Clear();
        }

        public bool Save(string rcp_path)
        {
            try
            {
                recipe_name = string.Empty;
                string recipe_data = string.Empty;
                // recipe
                for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                {
                    recipe_data = string.Empty;
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        recipe_data += _rcpinfo.recipe[i].data[j] + ",";
                    }
                    recipe_data += "}";
                    recipe_data = recipe_data.Replace(",}", "");
                    IniClass.SetIniValue("RECIPE", "RECIPECELL" + (i + 1).ToString(), recipe_data, rcp_path);
                }
                // contact
                for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                {
                    IniClass.SetIniValue("CONTACT", "CONTACTCELL_" + (i + 1).ToString(), _rcpinfo.contact.data[i], rcp_path);
                }
                // protection
                for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                {
                    IniClass.SetIniValue("PROTECTION", "PROTECTIONCELL_" + (i + 1).ToString(), _rcpinfo.protection.data[i], rcp_path);
                }
                IniClass.SetIniValue("VERSION", "RECIPE_VERSION", GlobalClass.RECIPE_VERSION, rcp_path);
                recipe_name = rcp_path;
                return true;
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Save Fail(ex:{ex.Message})");
                return false;
            }
        }

        public void List(AutoCompleteStringCollection acsc)
        {
            if (SettingInfoClass.RecipePath.Length > 0)
            {
                List<string> name = new List<string>();
                DirectoryInfo dir = new DirectoryInfo(SettingInfoClass.RecipePath);
                foreach (FileInfo f in dir.GetFiles("*" + DefineClass.RECIPE_EXTENSION))
                {
                    name.Add(f.Name.Replace(f.Extension, ""));
                }

                string[] ss = name.ToArray();
                acsc.Clear();
                acsc.AddRange(ss);
                name.Clear();
                name = null;
                ss = null;
            }
        }

        public void List(ComboBox cb)
        {
            if (SettingInfoClass.RecipePath.Length > 0)
            {
                List<string> name = new List<string>();
                DirectoryInfo dir = new DirectoryInfo(SettingInfoClass.RecipePath);
                foreach (FileInfo f in dir.GetFiles("*" + DefineClass.RECIPE_EXTENSION))
                {
                    name.Add(f.Name.Replace(f.Extension, ""));
                }
                string[] ss = name.ToArray();
                cb.Items.Clear();
                cb.Items.AddRange(ss);
                name = null;
            }
        }

        public bool Load(string rcp_path)
        {
            Clear();
            bool ret = false;
            
            try
            {
                string read_data = string.Empty;
                if (File.Exists(rcp_path))
                {
                    read_data = IniClass.GetIniValue("RECIPE", "RECIPECELL1", rcp_path);
                    if (read_data != string.Empty)
                    {
                        read_data = IniClass.GetIniValue("VERSION", "RECIPE_VERSION", rcp_path);
                        if (read_data == "3") // 단위 통일 milli
                        {
                            // recipe
                            for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                            {
                                read_data = IniClass.GetIniValue("RECIPE", "RECIPECELL" + (i + 1).ToString(), rcp_path);
                                for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                                {
                                    string[] data_split = read_data.Split(',');
                                    if (j < data_split.Length)
                                    {
                                        _rcpinfo.recipe[i].data[j] = data_split[j];
                                    }
                                }
                                if (_rcpinfo.recipe[i].data[1].CompareTo("NONE") != 0) _rcpinfo.recipe_cnt++;
                            }
                            // contact
                            for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                            {
                                read_data = IniClass.GetIniValue("CONTACT", "CONTACTCELL_" + (i + 1).ToString(), rcp_path);
                                if (read_data == string.Empty) _rcpinfo.contact.data[i] = GlobalClass.ContactDefaultValue[i];
                                else _rcpinfo.contact.data[i] = read_data;
                            }
                            // protection
                            for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                            {
                                read_data = IniClass.GetIniValue("PROTECTION", "PROTECTIONCELL_" + (i + 1).ToString(), rcp_path);
                                if (read_data == string.Empty) _rcpinfo.protection.data[i] = GlobalClass.GlobalSetpointDefaultValue[i];
                                else _rcpinfo.protection.data[i] = read_data;
                            }
                        }
                    }
                    recipe_name = rcp_path;
                    recipe_file = true;
                }
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Load Fail(ex:{ex.Message})");
            }
            return ret;
        }


        public void Clear()
        {
            recipe_name = string.Empty;
            try
            {
                _rcpinfo.recipe_cnt = 0;
                for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                {
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        if (j == 0) _rcpinfo.recipe[i].data[j] = (i + 1).ToString();
                        else if (j == 1) _rcpinfo.recipe[i].data[j] = "NONE";
                        else if (j > (GlobalClass.MAX_RECIPE_SETVALUE - 1))
                        {
                            // 11, 12 // 16, 17 ...
                            // 8 9 10 11 12
                            // 13 14 15 16 17
                            // %5 == 1,2인 경우
                            //if ((j % 5) == 1 || (j % 5) == 2 || (j % 5) == 4) _rcpinfo.recipe[i].data[j] = "1"; // time, count는 default 값 1로 변경 필요
                            if ((j % 5) == 0 || (j % 5) == 2 || (j % 5) == 3) _rcpinfo.recipe[i].data[j] = "1"; // capa 추가 후
                            else _rcpinfo.recipe[i].data[j] = "0";
                        }
                        else _rcpinfo.recipe[i].data[j] = string.Empty;
                    }
                }

                for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                {
                    _rcpinfo.contact.data[i] = GlobalClass.ContactDefaultValue[i];
                }

                for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                {
                    _rcpinfo.protection.data[i] = GlobalClass.GlobalSetpointDefaultValue[i];
                }
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Clear Fail(ex:{ex.Message})");
            }
        }

        public void Copy()
        {
            try
            {
                _rcpinfo_Buf.recipe_cnt = 0;
                // recipe
                for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                {
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        _rcpinfo_Buf.recipe[i].data[j] = _rcpinfo.recipe[i].data[j];
                    }
                    if (_rcpinfo.recipe[i].data[1].CompareTo("NONE") != 0) _rcpinfo_Buf.recipe_cnt++;
                }
                // contact
                for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                {
                    _rcpinfo_Buf.contact.data[i] = _rcpinfo.contact.data[i];
                }
                // protection
                for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                {
                    _rcpinfo_Buf.protection.data[i] = _rcpinfo.protection.data[i];
                }
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Copy Fail(ex:{ex.Message})");
            }
        }

        public void Paste()
        {
            try
            {
                _rcpinfo.recipe_cnt = _rcpinfo_Buf.recipe_cnt;
                // recipe
                for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                {
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        _rcpinfo.recipe[i].data[j] = _rcpinfo_Buf.recipe[i].data[j];
                    }
                }
                // contact
                for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                {
                    _rcpinfo.contact.data[i] = _rcpinfo_Buf.contact.data[i];
                }
                // protection
                for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                {
                    _rcpinfo.protection.data[i] = _rcpinfo_Buf.protection.data[i];
                }
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Paste Fail(ex:{ex.Message})");
            }
        }
    }
}
