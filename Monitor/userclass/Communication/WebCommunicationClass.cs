using Monitor.Core.DataModels;
using Monitor.Core.DataResults;
using Monitor.userclass;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Json;
using System.Text;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.Signalr
{
    public class WebCommunicationClass
    {
        private string _scheme = "http";
        public string Scheme
        {
            get { return _scheme; }
            set { _scheme = value; }
        }
        private string _address = "0.0.0.0";
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        private int _port = 7900;
        public int Port
        {
            get { return _port; }
            set { _port = value; }
        }

        private string _errormsg = string.Empty;
        public string ErrorMsg
        {
            get { return _errormsg; }
        }

        private string _bayid = "0";
        public string BayId
        {
            get { return _bayid; }
        }

        private string _floorid = "0";
        public string FloorId
        {
            get { return _floorid; }
        }

        private string _fbs = "";
        public string FBS
        {
            get { return _fbs; }
        }

        private string accessToken = string.Empty;

        public string GetAccessToken
        {
            get
            {
                return accessToken;
            }
        }
        public WebCommunicationClass()
        {
        }

        public string Parser(string str, string tag)
        {
            string resultStr = "";
            if (str.Length > 0)
            {
                try
                {
                    JsonTextParser parser = new JsonTextParser();
                    JsonObject obj = parser.Parse(str);
                    JsonObjectCollection col = (JsonObjectCollection)obj;
                    resultStr = (string)col[tag].GetValue();
                    col = null;
                    obj = null;
                    parser = null;
                }
                catch { }
            }
            return resultStr;
        }

        private string DecompressToString(WebResponse response) // 24.10.23 payload decompress function - yth
        {
            Stream responseStream = response.GetResponseStream();
            byte[] readbyte = new byte[response.ContentLength];
            byte[] readbuffer = new byte[1024];
            int readCnt = 0;
            long totalLength = response.ContentLength;
            int timeout = 3000;
            Stopwatch sw = new Stopwatch();

            sw.Start();
            while ((readCnt < totalLength) && (sw.ElapsedMilliseconds < timeout))
            {
                Array.Clear(readbuffer, 0, readbuffer.Length);
                int retLen = responseStream.Read(readbuffer, 0, readbyte.Length);
                Array.Copy(readbuffer, 0, readbyte, readCnt, retLen);
                readCnt += retLen;
            }
            sw.Stop();

            byte[] byteArrayDecompress = GlobalFunctionClass.Decompress(readbyte);
            string resultStr = Encoding.Default.GetString(byteArrayDecompress);

            responseStream.Close();
            readbuffer = null;
            readbyte = null;
            byteArrayDecompress = null;
            sw = null;

            return resultStr;
        }
        public bool Login(string Scheme, string address, int port, string ID, string PW, int index)
        {
            string pathStr = Scheme + "://" + address + ":" + port.ToString() + "/api/account/user/login";
            bool ret = false;
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;

            request.ContentType = "application/json;charset=utf-8";
            //request.Timeout = 500;
            //request.Timeout = 400;
            request.Timeout = 2000;

            var postData =
            new
            {
                userId = ID,
                password = PW
            };
            //Linq to json
            string contentMsg = JsonConvert.SerializeObject(postData);
            //string contentMsg = "{\"userId\":\"admin\",\"password\":\"admin1234!@#$\"}";
            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);
                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                //System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Users.Count > 0)
                {
                    if (jsonObj.Explanation.CompareTo("SUCCESS") == 0)
                    {
                        accessToken = jsonObj.Users[0].AccessToken;
                        _scheme = Scheme;
                        _address = address;
                        _port = port;

                        int bay = int.Parse(jsonObj.Users[0].BayId);
                        int floor = int.Parse(jsonObj.Users[0].FloorId);
                        GlobalClass.Chamber[index].floor = floor;
                        GlobalClass.Chamber[index].bay = bay;
                        _fbs = jsonObj.Users[0].Name;
                        GlobalClass.Chamber[index].fbs = _fbs;
                        GlobalClass.Chamber[index].sbc_fbs = _fbs;
                        GlobalClass.Chamber[index].stage_num = floor + 5 * (bay - 1);
                        // FBS 추가 시 이쪽에서 Chamber FBS, PLC FBS, Channel FBS 정의하기
                        GlobalClass.Chamber[index].plc_fbs = GlobalClass.FBS_FA2_PRECHARGE + (bay + GlobalClass.FBS_Bay_Offset).ToString() + "11" + GlobalClass.FBS_PLC_CPU;
                        GlobalClass.Chamber[index].power_meter_fbs = GlobalClass.FBS_FA2_PRECHARGE + (bay + GlobalClass.FBS_Bay_Offset).ToString() + "11" + GlobalClass.FBS_POWER_METER;

                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            int bdNumber = (i / 8) % 9 + 1;
                            GlobalClass.Chamber[index].channel_fbs[i] = _fbs + GlobalClass.FBS_POWER_SYSTEM + floor.ToString() + "01" + GlobalClass.FBS_POWER_MODULE + floor.ToString() + "0" + bdNumber.ToString() + GlobalClass.FBS_POWER_CHANNEL + (i + 1).ToString();
                        }
                        GlobalClass.Chamber[index].sbc_client = this;
                        _bayid = bay.ToString();
                        _floorid = floor.ToString();

                        //string path = @"\\" + address + @"\data"; //네트워크 드라이브 주소
                        //int state = share1.TryConnectNetwork(path, ID, PW);
                        //TryConnectResult(state);
                        ret = true;
                    }
                }
                /*accessToken=jsonObj.accessToken;
                System.Diagnostics.Trace.WriteLine(accessToken);
                System.Diagnostics.Trace.WriteLine(jsonObj.explanation);
                */

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }
            request = null;

            return ret;
        }

        public bool ConnectionCheck(string Scheme, string address, int port)
        {
            bool ret = false;
            string pathStr = Scheme + "://" + address + ":" + port.ToString() + "/signalr/hubs";
            _errormsg = string.Empty;
            HttpWebRequest myRequest = (HttpWebRequest)WebRequest.Create(pathStr);
            //myRequest.Timeout = 200;
            //myRequest.Timeout = 100;
            myRequest.Timeout = 500;
            try
            {
                HttpWebResponse response = (HttpWebResponse)myRequest.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK) ret = true;
                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }
            myRequest.Abort();
            myRequest = null;
            return ret;
        }

        private string keyadd(string data, string key, string val)
        {
            data += ("\"" + key + "\":\"" + val + "\",");
            return data;
        }

        public string RecipeWrite(RecipePackData rcp, string ch)
        {
            //bool ret = false;
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/recipe/info/write";
            _errormsg = string.Empty;
            int[] vaildStepsIndex = new int[GlobalClass.MAX_RECIPE_STEP_CNT];
            int vaildCnt = 0;

            for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
            {
                if (rcp.recipe[i].data[1] == "NONE") continue;
                else
                {
                    vaildStepsIndex[vaildCnt] = i;
                    vaildCnt++;
                }

            }

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            int content_cnt = rcp.recipe_cnt;
            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "accessToken", accessToken);
            contentMsg = keyadd(contentMsg, "masterKey", "1");
            contentMsg = keyadd(contentMsg, "masterId", "1");
            contentMsg = keyadd(contentMsg, "RecipeRunStop", ch);
            contentMsg = keyadd(contentMsg, "totalStepNo", content_cnt.ToString());

            string rcp_temp = string.Empty;
            string op_temp = string.Empty;
            int step_num = 1;
            for (int i = 0; i < content_cnt; i++)
            {
                rcp_temp = string.Empty;
                op_temp = string.Empty;
                //for (int j = 0; j < rcp.recipe[i].data.Length; j++)
                for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                {
                    // 24.02.07 레시피 contentMsg Length 줄이기, 100step으로 내리는 경우 안 됨, 버전 0.4.0 부터, 그 이하는 호환, 추 후 실 배포시 old_version 쪽 지우고 배포
                    //contentMsg = keyadd(contentMsg, "rc" + (i + 1).ToString("x2"), rcp.recipe[i].data[j]);
                    // 24.02.13 레시피 변경 rc에 8개, op에 25*5 = 125개 따로 넣어서 보내기, _ 없애기, 2번째 hex 없애기
                    // 251020 레시피 변경 rc에 9개
                    if (j == 0)
                    {
                        rcp_temp += step_num + ","; // 251024 None 들어간 레시피 실행 시 None을 건너뛰어서 레시피에 저장된 맨 앞 스텝 번호 틀려짐.
                    }
                    else if (j == 1)
                    {
                        string op_num = string.Empty;
                        switch (rcp.recipe[vaildStepsIndex[i]].data[j]) // vaildStepsIndex[i]에서 i => content_cnt == validCnt. 둘다 써도 됨
                        {
                            case "NONE": op_num = "0"; break;
                            case "Rest": op_num = "1"; break;
                            case "CC Charge": op_num = "2"; break;
                            case "CCCV Charge": op_num = "3"; break;
                            case "CC Discharge": op_num = "4"; break;
                            case "CCCV Discharge": op_num = "5"; break;
                            case "OCV": op_num = "6"; break;
                        }
                        rcp_temp += op_num + ",";
                    }
                    else if (j < 7)
                    {
                        rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : rcp.recipe[vaildStepsIndex[i]].data[j]) + ",";
                    }
                    else if (j == 7) //svr
                    {
                        if (double.TryParse(rcp.recipe[vaildStepsIndex[i]].data[j + 1], out double ss1Enable) && (ss1Enable == 1 || ss1Enable == 0)) //capa 적용 전 기존 레시피 동작
                        {
                            rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : (float.Parse(rcp.recipe[vaildStepsIndex[i]].data[j]) * -100).ToString());
                            contentMsg = keyadd(contentMsg, "rc" + step_num.ToString("x2"), rcp_temp);
                        }
                        else //capa 적용 후
                        {
                            rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : (float.Parse(rcp.recipe[vaildStepsIndex[i]].data[j]) * -100).ToString()) + ",";
                        }
                    }
                    else if (j == 8) //stop capa 251020 추가
                    {
                        if ((double.TryParse(rcp.recipe[vaildStepsIndex[i]].data[j], out double capaValue)) && (capaValue > 1)) //capa 적용 후
                        {
                            rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : rcp.recipe[vaildStepsIndex[i]].data[j]);
                            contentMsg = keyadd(contentMsg, "rc" + step_num.ToString("x2"), rcp_temp);
                        }
                        else //capa 적용 전 기존 레시피 동작
                        {
                            op_temp += rcp.recipe[vaildStepsIndex[i]].data[j] + ",";
                        }
                    }
                    else if (j == (GlobalClass.MAX_RECIPE_LIST - 1))
                    {
                        op_temp += rcp.recipe[vaildStepsIndex[i]].data[j];
                        contentMsg = keyadd(contentMsg, "op" + step_num.ToString("x2"), op_temp);
                    }
                    else
                    {
                        op_temp += rcp.recipe[vaildStepsIndex[i]].data[j] + ",";
                    }
                }
                step_num++;
            }

            for (int i = 0; i < rcp.contact.data.Length; i++)
            {
                contentMsg = keyadd(contentMsg, GlobalClass.RcpContactIndex[i], rcp.contact.data[i]);
            }
            for (int i = 0; i < rcp.protection.data.Length; i++)
            {
                contentMsg = keyadd(contentMsg, "pc_" + (i + 1).ToString("x2"), rcp.protection.data[i]);
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                request.Timeout = 60000;
                request.ReadWriteTimeout = 60000;
                // 24.02.07 timeout 시간 100step인 경우 총 60초정도 걸림

                //request.Timeout = content_cnt * 1000;
                //request.ReadWriteTimeout = content_cnt * 1000;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                //if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                Trace.WriteLine("Recipe Write Exception : " + e.Message);
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }

            request = null;
            return ret;
        }
        public string RecipeWrite(RecipePackData rcp, string ch, int LoopCnt)
        {
            //bool ret = false;
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/recipe/info/write";
            _errormsg = string.Empty;
            int[] vaildStepsIndex = new int[GlobalClass.MAX_RECIPE_STEP_CNT];
            int vaildCnt = 0;

            for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
            {
                if (rcp.recipe[i].data[1] == "NONE") continue;
                else
                {
                    vaildStepsIndex[vaildCnt] = i;
                    vaildCnt++;
                }

            }

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            int content_cnt = rcp.recipe_cnt;
            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "accessToken", accessToken);
            contentMsg = keyadd(contentMsg, "masterKey", "1");
            contentMsg = keyadd(contentMsg, "masterId", "1");
            contentMsg = keyadd(contentMsg, "RecipeRunStop", ch);
            contentMsg = keyadd(contentMsg, "totalStepNo", (content_cnt * LoopCnt).ToString());

            string rcp_temp = string.Empty;
            string op_temp = string.Empty;
            int step_num = 1;
            for (int k = 0; k < LoopCnt; k++)
            {
                for (int i = 0; i < content_cnt; i++)
                {
                    rcp_temp = string.Empty;
                    op_temp = string.Empty;
                    //for (int j = 0; j < rcp.recipe[i].data.Length; j++)
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        // 24.02.07 레시피 contentMsg Length 줄이기, 100step으로 내리는 경우 안 됨, 버전 0.4.0 부터, 그 이하는 호환, 추 후 실 배포시 old_version 쪽 지우고 배포
                        //contentMsg = keyadd(contentMsg, "rc" + (i + 1).ToString("x2"), rcp.recipe[i].data[j]);
                        // 24.02.13 레시피 변경 rc에 8개, op에 25*5 = 125개 따로 넣어서 보내기, _ 없애기, 2번째 hex 없애기
                        // 251020 레시피 변경 rc에 9개
                        if (j == 0)
                        {
                            rcp_temp += step_num + ","; // 251024 None 들어간 레시피 실행 시 None을 건너뛰어서 레시피에 저장된 맨 앞 스텝 번호 틀려짐.
                        }
                        else if (j == 1)
                        {
                            string op_num = string.Empty;
                            switch (rcp.recipe[vaildStepsIndex[i]].data[j]) // vaildStepsIndex[i]에서 i => content_cnt == validCnt. 둘다 써도 됨
                            {
                                case "NONE": op_num = "0"; break;
                                case "Rest": op_num = "1"; break;
                                case "CC Charge": op_num = "2"; break;
                                case "CCCV Charge": op_num = "3"; break;
                                case "CC Discharge": op_num = "4"; break;
                                case "CCCV Discharge": op_num = "5"; break;
                                case "OCV": op_num = "6"; break;
                            }
                            rcp_temp += op_num + ",";
                        }
                        else if (j < 7)
                        {
                            rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : rcp.recipe[vaildStepsIndex[i]].data[j]) + ",";
                        }
                        else if (j == 7) //svr
                        {
                            if (double.TryParse(rcp.recipe[vaildStepsIndex[i]].data[j + 1], out double ss1Enable) && (ss1Enable == 1 || ss1Enable == 0)) //capa 적용 전 기존 레시피 동작
                            {
                                rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : (float.Parse(rcp.recipe[vaildStepsIndex[i]].data[j]) * -100).ToString());
                                contentMsg = keyadd(contentMsg, "rc" + step_num.ToString("x2"), rcp_temp);
                            }
                            else //capa 적용 후
                            {
                                rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : (float.Parse(rcp.recipe[vaildStepsIndex[i]].data[j]) * -100).ToString()) + ",";
                            }
                        }
                        else if (j == 8) //stop capa 251020 추가
                        {
                            if ((double.TryParse(rcp.recipe[vaildStepsIndex[i]].data[j], out double capaValue)) && (capaValue > 1)) //capa 적용 후
                            {
                                rcp_temp += (rcp.recipe[vaildStepsIndex[i]].data[j] == string.Empty ? "0" : rcp.recipe[vaildStepsIndex[i]].data[j]);
                                contentMsg = keyadd(contentMsg, "rc" + step_num.ToString("x2"), rcp_temp);
                            }
                            else //capa 적용 전 기존 레시피 동작
                            {
                                op_temp += rcp.recipe[vaildStepsIndex[i]].data[j] + ",";
                            }
                        }
                        else if (j == (GlobalClass.MAX_RECIPE_LIST - 1))
                        {
                            op_temp += rcp.recipe[vaildStepsIndex[i]].data[j];
                            contentMsg = keyadd(contentMsg, "op" + step_num.ToString("x2"), op_temp);
                        }
                        else
                        {
                            op_temp += rcp.recipe[vaildStepsIndex[i]].data[j] + ",";
                        }
                    }
                    step_num++;
                }
            }
            for (int i = 0; i < rcp.contact.data.Length; i++)
            {
                contentMsg = keyadd(contentMsg, GlobalClass.RcpContactIndex[i], rcp.contact.data[i]);
            }
            for (int i = 0; i < rcp.protection.data.Length; i++)
            {
                contentMsg = keyadd(contentMsg, "pc_" + (i + 1).ToString("x2"), rcp.protection.data[i]);
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                request.Timeout = 60000;
                request.ReadWriteTimeout = 60000;
                // 24.02.07 timeout 시간 100step인 경우 총 60초정도 걸림

                //request.Timeout = content_cnt * 1000;
                //request.ReadWriteTimeout = content_cnt * 1000;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                //if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                Trace.WriteLine("Recipe Write Exception : " + e.Message);
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }

            request = null;
            return ret;
        }
        RecipePackData read_rcp = new RecipePackData();
        public RecipePackData RecipeRead(int read_index)
        {
            ///api/recipe/recipeinfo/read
            ///api/recipe/contactinfo/read
            ///api/recipe/protectioninfo/read

            bool ret = false;
            read_rcp.recipe_cnt = 0;
            read_rcp.recipe = null;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/recipe/";
            for (int readindex = 0; readindex < 3; readindex++)
            {
                ret = false;

                string pathStrCMD = string.Empty;
                string pathStrEnd = "info/read";
                string pathIndexStr = string.Empty;
                switch (read_index)
                {
                    case 1: pathIndexStr = string.Empty; break;
                    case 2: pathIndexStr = "second"; break;
                    case 3: pathIndexStr = "third"; break;
                    case 4: pathIndexStr = "fourth"; break;
                    case 5: pathIndexStr = "fifth"; break;
                    case 6: pathIndexStr = "sixth"; break;
                    case 7: pathIndexStr = "seventh"; break;
                    case 8: pathIndexStr = "eightth"; break;
                    case 9: pathIndexStr = "nineth"; break;
                    case 10: pathIndexStr = "tenth"; break;
                }
                switch (readindex)
                {
                    case (int)ReadRecipeIndex.RECIPE: pathStrCMD = "recipe"; break;
                    case (int)ReadRecipeIndex.CONTACT: pathStrCMD = "contact"; break;
                    case (int)ReadRecipeIndex.PROTECT: pathStrCMD = "protection"; break;
                }
                _errormsg = string.Empty;


                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr + pathStrCMD + pathIndexStr + pathStrEnd);
                request.Method = "POST";
                request.KeepAlive = true;
                request.Accept = "application / json, text / javascript, */*; q = 0.01";
                request.UserAgent = GlobalClass.USER_AGENT;
                request.ContentType = "application/json;charset=utf-8";
                request.ContentLength = 0;
                request.Timeout = SettingInfoClass.WebCommTimeout;
                var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
                try
                {
                    //Linq to json
                    string contentMsg = JsonConvert.SerializeObject(postData);

                    byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                    request.ContentLength = byteArray.Length;
                    Stream dataStream = request.GetRequestStream();
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    dataStream.Close();
                    dataStream.Dispose();
                    byteArray = null;

                    WebResponse response = request.GetResponse();

                    string resultStr = DecompressToString(response);

                    DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);

                    if (jsonObj.Datas.Count > 0)
                    {
                        if (readindex == (int)ReadRecipeIndex.RECIPE)
                        {

                            read_rcp.recipe_cnt = jsonObj.Datas.Count;
                            read_rcp.recipe = new RecipeData[read_rcp.recipe_cnt];

                            for (int i = 0; i < read_rcp.recipe_cnt; i++)
                            {
                                read_rcp.recipe[i].data = new string[11];
                                var jObj = (JObject)jsonObj.Datas[i];
                                foreach (JToken token in jObj.Children())
                                {
                                    if (token is JProperty)
                                    {
                                        var prop = token as JProperty;
                                        //if (prop.Name.CompareTo("scenario_No") == 0) read_rcp.recipe[i].data[0]=(i + 1).ToString();//read_rcp.recipe[i].data[0] = prop.Value.ToString();
                                        if (prop.Name.CompareTo("modeCmd") == 0) read_rcp.recipe[i].data[1] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("setCurrent") == 0) read_rcp.recipe[i].data[2] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("setVoltage") == 0) read_rcp.recipe[i].data[3] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("startVoltage") == 0) read_rcp.recipe[i].data[4] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("stopCurrent") == 0) read_rcp.recipe[i].data[5] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("stopVoltage") == 0) read_rcp.recipe[i].data[6] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("stopTime") == 0) read_rcp.recipe[i].data[7] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("stopCapacity") == 0) read_rcp.recipe[i].data[8] = prop.Value.ToString();
                                        //else if (prop.Name.CompareTo("restTime") == 0) read_rcp.recipe[i].data[9] = prop.Value.ToString();
                                        else if (prop.Name.CompareTo("svr") == 0) read_rcp.recipe[i].data[10] = prop.Value.ToString();
                                    }
                                }
                            }

                        }
                        else if (readindex == (int)ReadRecipeIndex.CONTACT)
                        {
                            read_rcp.contact.data = new string[7];
                            var jObj = (JObject)jsonObj.Datas[0];
                            foreach (JToken token in jObj.Children())
                            {
                                if (token is JProperty)
                                {
                                    var prop = token as JProperty;
                                    if (prop.Name.CompareTo("opCurrent") == 0) read_rcp.contact.data[0] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("opTime") == 0) read_rcp.contact.data[1] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("reTime") == 0) read_rcp.contact.data[2] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("passVoltage") == 0) read_rcp.contact.data[3] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("reverseVoltage") == 0) read_rcp.contact.data[4] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("deltaVmin") == 0) read_rcp.contact.data[5] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("deltaVmax") == 0) read_rcp.contact.data[6] = prop.Value.ToString();
                                }
                            }
                        }
                        else if (readindex == (int)ReadRecipeIndex.PROTECT)
                        {
                            read_rcp.protection.data = new string[6];
                            var jObj = (JObject)jsonObj.Datas[0];
                            foreach (JToken token in jObj.Children())
                            {
                                if (token is JProperty)
                                {
                                    var prop = token as JProperty;
                                    if (prop.Name.CompareTo("ovProtection") == 0) read_rcp.protection.data[0] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("uvProtection") == 0) read_rcp.protection.data[1] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("ocProtection") == 0) read_rcp.protection.data[2] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("otProtection") == 0) read_rcp.protection.data[3] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("ocapaProtection") == 0) read_rcp.protection.data[4] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("transitTime") == 0) read_rcp.protection.data[5] = prop.Value.ToString();
                                }
                            }
                        }
                    }
                    if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;
                    jsonObj = null;
                    response.Close();
                    response.Dispose();

                }
                catch (Exception e)
                {
                    _errormsg = e.Message;
                    break;
                }
                if (!ret) break;
                request = null;
            }
            return read_rcp;
        }

        public bool Safety_OnOff(bool onoff)// on-true, off-false
        {
            bool ret = false;
            MasterModel mmodel = new MasterModel();
            string pathStr = string.Empty;
            if (onoff) pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/safety/on";
            else pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/safety/off";

            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            request.Date = DateTime.Now;

            mmodel.AccessToken = accessToken;
            mmodel.MasterId = "1";
            mmodel.MasterKey = 1;
            mmodel.LineNo = 0;
            mmodel.MasterName = "Master1";
            mmodel.IpcId = 0;
            mmodel.CommandOfOpCmd = 0;
            mmodel.NoOfChannel = 8;
            mmodel.NetworkMode = NetworkMode.MAIN_NETWORK;

            string temp = mmodel.RecipeRunStop;
            try
            {
                string contentMsg = JsonConvert.SerializeObject(mmodel);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;
                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }
            request = null;
            return ret;
        }

        public string BoardFwUpdate(int timeout, string subboard)
        {
            string ret = string.Empty;
            MasterModel mmodel = new MasterModel();
            //string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/ECP1010LV/firmware/update";
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/subboard/firmware/update";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = timeout;
            request.Date = DateTime.Now;


            int index = 0;
            if (subboard.CompareTo("channel") == 0) index = 0;
            else if (subboard.CompareTo("temp") == 0) index = 1;
            else if (subboard.CompareTo("fan") == 0) index = 2;
            else if (subboard.CompareTo("hv") == 0) index = 3;
            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "subboard", index.ToString());
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            System.Diagnostics.Trace.WriteLine("subboard index:" + index.ToString());
            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                ///*
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                //*/
                //if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;
                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Sub Board Ack Timeout(PC)";
                //if (ret == string.Empty) ret = "Sub Board Ack Timeout(Exception:"+e.Message+")";
                QueueClass.FWUpdateEndQueue.Enqueue("End");
            }
            request = null;
            return ret;
        }

        public string calibrationApply(int applyIndex)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/cal/dataset";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            request.Date = DateTime.Now;

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "Apply", applyIndex.ToString()); // 0:미적용, 1:적용
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }

            request = null;
            return ret;
        }

        public string calibrationControl(int option, string ch, int chargeIndex, string[] cellid, int currRangeIndex, int remesureCnt, bool multiMode)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/operator/run/command";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            request.Date = DateTime.Now;

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "RecipeRunStop", ch);
            contentMsg = keyadd(contentMsg, "ControlOption", option.ToString());
            if (option >= (int)ControlOption.CaliStart_Cal_Check)
            {
                contentMsg = keyadd(contentMsg, "caliChargeIndex", chargeIndex.ToString()); // 0:charge, 1:discharge
                                                                                            // volt
                contentMsg = keyadd(contentMsg, "caliVoltCalPointCnt", Program.calSetting.rangeVolt[0].calCPointCnt.ToString());
                contentMsg = keyadd(contentMsg, "caliVoltChkPointCnt", Program.calSetting.rangeVolt[0].checkCPointCnt.ToString());
                for (int i = 0; i < Program.calSetting.rangeVolt[0].calCPointCnt; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliVoltCalPoint" + (i + 1).ToString(), Program.calSetting.rangeVolt[0].calCPoint[i].ToString());
                }

                for (int i = 0; i < Program.calSetting.rangeVolt[0].checkCPointCnt; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliVoltChkPoint" + (i + 1).ToString(), Program.calSetting.rangeVolt[0].checkCPoint[i].ToString());
                }
                contentMsg = keyadd(contentMsg, "caliVoltRangeDA", Program.calSetting.rangeVolt[0].rangeDA.ToString());
                contentMsg = keyadd(contentMsg, "caliVoltRangeAD", Program.calSetting.rangeVolt[0].rangeAD.ToString());
                // 24.04.17 FB 추가
                contentMsg = keyadd(contentMsg, "caliVoltRangeFB", Program.calSetting.rangeVolt[0].rangeFB.ToString());
                // curr - 24.03.12 range 추가
                string currCalCPointCnt = string.Empty, currChkCPointCnt = string.Empty, currCalDcPointCnt = string.Empty, currChkDcPointCnt = string.Empty;
                if (currRangeIndex == 0) // All
                {
                    currCalCPointCnt = Program.calSetting.rangeCurr[0].calCPointCnt.ToString() + "," + Program.calSetting.rangeCurr[1].calCPointCnt.ToString() + "," + Program.calSetting.rangeCurr[2].calCPointCnt.ToString();
                    currChkCPointCnt = Program.calSetting.rangeCurr[0].checkCPointCnt.ToString() + "," + Program.calSetting.rangeCurr[1].checkCPointCnt.ToString() + "," + Program.calSetting.rangeCurr[2].checkCPointCnt.ToString();

                    currCalDcPointCnt = Program.calSetting.rangeCurr[0].calDcPointCnt.ToString() + "," + Program.calSetting.rangeCurr[1].calDcPointCnt.ToString() + "," + Program.calSetting.rangeCurr[2].calDcPointCnt.ToString();
                    currChkDcPointCnt = Program.calSetting.rangeCurr[0].checkDcPointCnt.ToString() + "," + Program.calSetting.rangeCurr[1].checkDcPointCnt.ToString() + "," + Program.calSetting.rangeCurr[2].checkDcPointCnt.ToString();
                }
                else if (currRangeIndex == 1) // range 1
                {
                    currCalCPointCnt = Program.calSetting.rangeCurr[0].calCPointCnt.ToString() + ",0,0";
                    currChkCPointCnt = Program.calSetting.rangeCurr[0].checkCPointCnt.ToString() + ",0,0";

                    currCalDcPointCnt = Program.calSetting.rangeCurr[0].calDcPointCnt.ToString() + ",0,0";
                    currChkDcPointCnt = Program.calSetting.rangeCurr[0].checkDcPointCnt.ToString() + ",0,0";
                }
                else if (currRangeIndex == 2) // range 2
                {
                    currCalCPointCnt = "0," + Program.calSetting.rangeCurr[1].calCPointCnt.ToString() + ",0";
                    currChkCPointCnt = "0," + Program.calSetting.rangeCurr[1].checkCPointCnt.ToString() + ",0";

                    currCalDcPointCnt = "0," + Program.calSetting.rangeCurr[1].calDcPointCnt.ToString() + ",0";
                    currChkDcPointCnt = "0," + Program.calSetting.rangeCurr[1].checkDcPointCnt.ToString() + ",0";
                }
                else if (currRangeIndex == 3) // range 3
                {
                    currCalCPointCnt = "0,0," + Program.calSetting.rangeCurr[2].calCPointCnt.ToString();
                    currChkCPointCnt = "0,0," + Program.calSetting.rangeCurr[2].checkCPointCnt.ToString();

                    currCalDcPointCnt = "0,0," + Program.calSetting.rangeCurr[2].calDcPointCnt.ToString();
                    currChkDcPointCnt = "0,0," + Program.calSetting.rangeCurr[2].checkDcPointCnt.ToString();
                }
                contentMsg = keyadd(contentMsg, "caliCurrChargeCalPointCnt", currCalCPointCnt);
                contentMsg = keyadd(contentMsg, "caliCurrChargeChkPointCnt", currChkCPointCnt);
                contentMsg = keyadd(contentMsg, "caliCurrDischargeCalPointCnt", currCalDcPointCnt);
                contentMsg = keyadd(contentMsg, "caliCurrDischargeChkPointCnt", currChkDcPointCnt);

                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliCurrChargeCalPoint" + (i + 1).ToString(), Program.calSetting.rangeCurr[0].calCPoint[i].ToString() + "," + Program.calSetting.rangeCurr[1].calCPoint[i].ToString() + "," + Program.calSetting.rangeCurr[2].calCPoint[i].ToString());
                }

                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliCurrChargeChkPoint" + (i + 1).ToString(), Program.calSetting.rangeCurr[0].checkCPoint[i].ToString() + "," + Program.calSetting.rangeCurr[1].checkCPoint[i].ToString() + "," + Program.calSetting.rangeCurr[2].checkCPoint[i].ToString());
                }

                // 24.04.18 sbc 전달 시 -는 +로 변경, sbc 변수 : uint
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliCurrDischargeCalPoint" + (i + 1).ToString(), (Program.calSetting.rangeCurr[0].calDcPoint[i] * -1).ToString() + "," + (Program.calSetting.rangeCurr[1].calDcPoint[i] * -1).ToString() + "," + (Program.calSetting.rangeCurr[2].calDcPoint[i] * -1).ToString());
                }

                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                {
                    contentMsg = keyadd(contentMsg, "caliCurrDischargeChkPoint" + (i + 1).ToString(), (Program.calSetting.rangeCurr[0].checkDcPoint[i] * -1).ToString() + "," + (Program.calSetting.rangeCurr[1].checkDcPoint[i] * -1).ToString() + "," + (Program.calSetting.rangeCurr[2].checkDcPoint[i] * -1).ToString());
                }
                contentMsg = keyadd(contentMsg, "caliCurrRangeDA", Program.calSetting.rangeCurr[0].rangeDA.ToString() + "," + Program.calSetting.rangeCurr[1].rangeDA.ToString() + "," + Program.calSetting.rangeCurr[2].rangeDA.ToString());
                contentMsg = keyadd(contentMsg, "caliCurrRangeAD", Program.calSetting.rangeCurr[0].rangeAD.ToString() + "," + Program.calSetting.rangeCurr[1].rangeAD.ToString() + "," + Program.calSetting.rangeCurr[2].rangeAD.ToString());
                contentMsg = keyadd(contentMsg, "caliCurrRangeFB", Program.calSetting.rangeCurr[0].rangeFB.ToString() + "," + Program.calSetting.rangeCurr[1].rangeFB.ToString() + "," + Program.calSetting.rangeCurr[2].rangeFB.ToString());
                // shunt
                contentMsg = keyadd(contentMsg, "caliShuntOhm", Program.calSetting.theoreticalOhm[0].ToString() + "," + Program.calSetting.theoreticalOhm[1].ToString());


                string total_cellid = string.Empty;
                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                {
                    total_cellid = cellid[i] + ",";
                }
                contentMsg = keyadd(contentMsg, "cellID", total_cellid.Remove(total_cellid.Length - 1));
                // 24.04.16 remesurecnt, multimode 추가
                contentMsg = keyadd(contentMsg, "caliReMeasureCnt", remesureCnt.ToString());
                contentMsg = keyadd(contentMsg, "caliMultiMode", (multiMode ? "1" : "0"));
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            //int remesureCnt, bool multiMode
            // 23.11.06 ~ 밑 부분 추가 필요
            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }

            request = null;
            return ret;
        }

        public string StartControl(int option) // 1:pause to start, 2:pause, 3:next, 4:calibration start, 5:cali pause to start, 6: cali pause
        {
            //bool ret = false;
            string ret = string.Empty;
            MasterModel mmodel = new MasterModel();
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/operator/run/command";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            //request.Date = DateTime.UtcNow;
            //request.Headers.Add("X-Amz-Date", String.Format("{0:ddd,' 'dd' 'MMM' 'yyyy' 'HH':'mm':'ss' 'K}", DateTime.Now));
            //offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow);
            request.Date = DateTime.Now;

            mmodel.AccessToken = accessToken;
            // 23.11.03 필요없는 항목 삭제
            //mmodel.MasterId = "1";
            //mmodel.MasterKey = 1;
            //mmodel.LineNo = 0;
            //mmodel.MasterName = "Master1";
            //mmodel.IpcId = 0;
            //mmodel.CommandOfOpCmd = 0;
            //mmodel.NoOfChannel = 8;
            //mmodel.NetworkMode = NetworkMode.MAIN_NETWORK;

            //mmodel.PauseToStart = "1";
            mmodel.ControlOption = option.ToString();
            try
            {
                string contentMsg = JsonConvert.SerializeObject(mmodel);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                ///*
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                //*/
                //if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string Run(string ch, string[] cellid, int repeatCnt = 1)
        {
            //bool ret = false;
            string ret = string.Empty;
            MasterModel mmodel = new MasterModel();
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/operator/run/command";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.RunCMDTimeout;
            //request.Date = DateTime.UtcNow;
            //request.Headers.Add("X-Amz-Date", String.Format("{0:ddd,' 'dd' 'MMM' 'yyyy' 'HH':'mm':'ss' 'K}", DateTime.Now));
            //offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow);
            request.Date = DateTime.Now;

            mmodel.AccessToken = accessToken;
            // 23.11.03 필요없는 항목 삭제
            //mmodel.MasterId = "1";
            //mmodel.MasterKey = 1;
            //mmodel.LineNo = 0;
            //mmodel.MasterName = "Master1";
            //mmodel.IpcId = 0;
            //mmodel.CommandOfOpCmd = 0;
            //mmodel.NoOfChannel = 8;
            //mmodel.NetworkMode = NetworkMode.MAIN_NETWORK;

            mmodel.RecipeRunStop = ch;
            string total_cellid = string.Empty;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                total_cellid += cellid[i] + ",";
            }
            mmodel.cellID = total_cellid.Remove(total_cellid.Length - 1);
            mmodel.RepeatCount = repeatCnt.ToString();
            try
            {
                string contentMsg = JsonConvert.SerializeObject(mmodel);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                //if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                //System.Diagnostics.Trace.WriteLine("Recipe Run Exception :" + e.Message + " " +  DateTime.Now.ToString("HH:mm:ss:fff"));
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }


        public bool Stop()
        {
            bool ret = false;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/operator/stop/command";
            _errormsg = string.Empty;
            //MasterModel mmodel = new MasterModel();

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            //mmodel.AccessToken = accessToken;

            // 23.11.03 필요없는 항목 삭제
            //mmodel.MasterId = "1";
            //mmodel.MasterKey = 1;
            //mmodel.LineNo = 0;
            //mmodel.MasterName = "Master1";
            //mmodel.IpcId = 0;
            //mmodel.CommandOfOpCmd = 0;
            //mmodel.NoOfChannel = 8;
            //mmodel.NetworkMode = NetworkMode.MAIN_NETWORK;

            try
            {
                //string contentMsg = JsonConvert.SerializeObject(mmodel);
                //Byte[] byteArray = Encoding.UTF8.GetBytes(contentMsg);
                //request.ContentLength = byteArray.Length;
                //Stream dataStream = request.GetRequestStream();
                //dataStream.Write(byteArray, 0, byteArray.Length);
                //dataStream.Close();
                //dataStream.Dispose();
                //byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Explanation.CompareTo("SUCCESS") == 0) ret = true;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                System.Diagnostics.Trace.WriteLine("Recipe Stop Fail(Exception:" + _errormsg + ")");
            }

            request = null;
            return ret;
        }

        public string Fan_Read(ref FAN_CONTROL fancontrol)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                // fancontrol
                FanReadDataResult jsonObj = JsonConvert.DeserializeObject<FanReadDataResult>(resultStr);
                if (jsonObj.datas.Count > 0)
                {
                    int low_ch = 0;
                    int high_ch = 0;
                    int condition = 0;
                    for (int i = 0; i < jsonObj.datas.Count; i++)
                    {
                        fancontrol.GroupEnable = jsonObj.datas[i].GroupEnable;
                        fancontrol.BatteryAutoEnable = jsonObj.datas[i].BatteryAutoEnable;
                        fancontrol.AmbientAutoEnable = jsonObj.datas[i].AmbientAutoEnable;

                        string[] grp_data = jsonObj.datas[i].GroupData1.Split(',');
                        if (grp_data.Length > 2)
                        {
                            int.TryParse(grp_data[0], out low_ch);
                            int.TryParse(grp_data[1], out high_ch);
                            int.TryParse(grp_data[2], out condition);
                        }
                        fancontrol.BatteryGroupData1.SensorNumLow = low_ch;
                        fancontrol.BatteryGroupData1.SensorNumHigh = high_ch;
                        fancontrol.BatteryGroupData1.Condition = condition;

                        grp_data = jsonObj.datas[i].GroupData2.Split(',');
                        if (grp_data.Length > 2)
                        {
                            int.TryParse(grp_data[0], out low_ch);
                            int.TryParse(grp_data[1], out high_ch);
                            int.TryParse(grp_data[2], out condition);
                        }
                        fancontrol.BatteryGroupData2.SensorNumLow = low_ch;
                        fancontrol.BatteryGroupData2.SensorNumHigh = high_ch;
                        fancontrol.BatteryGroupData2.Condition = condition;

                        grp_data = jsonObj.datas[i].GroupData3.Split(',');
                        if (grp_data.Length > 2)
                        {
                            int.TryParse(grp_data[0], out low_ch);
                            int.TryParse(grp_data[1], out high_ch);
                            int.TryParse(grp_data[2], out condition);
                        }
                        fancontrol.BatteryGroupData3.SensorNumLow = low_ch;
                        fancontrol.BatteryGroupData3.SensorNumHigh = high_ch;
                        fancontrol.BatteryGroupData3.Condition = condition;

                        grp_data = jsonObj.datas[i].GroupData4.Split(',');
                        if (grp_data.Length > 2)
                        {
                            int.TryParse(grp_data[0], out low_ch);
                            int.TryParse(grp_data[1], out high_ch);
                            int.TryParse(grp_data[2], out condition);
                        }
                        fancontrol.AmbientGroupData1.SensorNumLow = low_ch;
                        fancontrol.AmbientGroupData1.SensorNumHigh = high_ch;
                        fancontrol.AmbientGroupData1.Condition = condition;

                        grp_data = jsonObj.datas[i].GroupData5.Split(',');
                        if (grp_data.Length > 2)
                        {
                            int.TryParse(grp_data[0], out low_ch);
                            int.TryParse(grp_data[1], out high_ch);
                            int.TryParse(grp_data[2], out condition);
                        }
                        fancontrol.AmbientGroupData2.SensorNumLow = low_ch;
                        fancontrol.AmbientGroupData2.SensorNumHigh = high_ch;
                        fancontrol.AmbientGroupData2.Condition = condition;

                        fancontrol.ControlListCnt = jsonObj.datas[i].ControlListCnt;
                        fancontrol.ControlList[0] = jsonObj.datas[i].ControlList1;
                        fancontrol.ControlList[1] = jsonObj.datas[i].ControlList2;
                        fancontrol.ControlList[2] = jsonObj.datas[i].ControlList3;
                        fancontrol.ControlList[3] = jsonObj.datas[i].ControlList4;
                        fancontrol.ControlList[4] = jsonObj.datas[i].ControlList5;
                        fancontrol.ControlList[5] = jsonObj.datas[i].ControlList6;
                        fancontrol.ControlList[6] = jsonObj.datas[i].ControlList7;
                        fancontrol.ControlList[7] = jsonObj.datas[i].ControlList8;

                        fancontrol.AControlListCnt = jsonObj.datas[i].AControlListCnt;
                        fancontrol.AControlList[0] = jsonObj.datas[i].AControlList1;
                        fancontrol.AControlList[1] = jsonObj.datas[i].AControlList2;
                        fancontrol.AControlList[2] = jsonObj.datas[i].AControlList3;
                        fancontrol.AControlList[3] = jsonObj.datas[i].AControlList4;
                        fancontrol.AControlList[4] = jsonObj.datas[i].AControlList5;
                        fancontrol.AControlList[5] = jsonObj.datas[i].AControlList6;
                        fancontrol.AControlList[6] = jsonObj.datas[i].AControlList7;
                        fancontrol.AControlList[7] = jsonObj.datas[i].AControlList8;

                        //fan_grp_data.SensorNumLow = grp_data[0];
                        //    fan_grp_data.SensorNumHigh
                        //    fan_grp_data.Condition
                        //fancontrol.BatteryGroupData1 = jsonObj.datas[i].BatteryGroupData1;
                        //fancontrol.AmbientAutoEnable = jsonObj.datas[i].BatteryGroupData1;
                        //fancontrol.AmbientAutoEnable = jsonObj.datas[i].BatteryGroupData1;
                        //fancontrol.AmbientAutoEnable = jsonObj.datas[i].AmbientGroupData1;
                        //fancontrol.AmbientAutoEnable = jsonObj.datas[i].AmbientGroupData2;
                        /*
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                if (prop.Name.CompareTo("count") == 0)
                                {
                                    int.TryParse(prop.Value.ToString(), out cnt);
                                    continue;
                                }

                                for (int j = 0; j < cnt; j++)
                                {
                                    if (prop.Name.CompareTo("value" + j.ToString()) == 0)
                                    {

                                    }
                                }
                            }
                        }
                        */
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;
                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Fan Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }
        public string Fan_IndexControl(int index, int step)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/indexcontrol";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "Index", index.ToString()); // 0:Off, 1:On, 2:Default
            contentMsg = keyadd(contentMsg, "Step", step.ToString());
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "FAN Index Control Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }
        public string Fan_IndexRead(ref string index)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/indexread";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            try
            {
                //Byte[] byteArray = Encoding.UTF8.GetBytes(contentMsg);
                //request.ContentLength = byteArray.Length;
                request.ContentLength = 0;
                Stream dataStream = request.GetRequestStream();
                //dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                //byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);

                if (jsonObj.Datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.Datas.Count; i++)
                    {
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                if (prop.Name.CompareTo("Index") == 0) index = prop.Value.ToString();
                            }
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Fan Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        // 24.09.13 Water Cooling Control 추가 - yth
        public string WaterCooling_Control(WATERCOOLING_CONTROL wccontrol)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/watercooling/control";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";


            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "AutoEnable", wccontrol.AutoEnable.ToString());

            contentMsg = keyadd(contentMsg, "ControlListCnt", wccontrol.ControlListCnt.ToString());
            for (int i = 0; i < GlobalClass.MAX_WATERCOOLING_CONTROL_LIST; i++)
            {
                contentMsg = keyadd(contentMsg, "ControlList" + (i + 1).ToString(), (wccontrol.ControlList[i] == null ? "0" : wccontrol.ControlList[i].ToString()));
            }
            contentMsg = keyadd(contentMsg, "Manualvalue", wccontrol.Manualvalue.ToString());

            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "WaterCooling Control Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string WaterCooling_Read(ref WATERCOOLING_CONTROL wccontrol)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/watercooling/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                // fancontrol
                WaterCoolingReadDataResult jsonObj = JsonConvert.DeserializeObject<WaterCoolingReadDataResult>(resultStr);
                if (jsonObj.datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.datas.Count; i++)
                    {
                        wccontrol.AutoEnable = jsonObj.datas[i].AutoEnable;

                        wccontrol.ControlListCnt = jsonObj.datas[i].ControlListCnt;
                        wccontrol.ControlList[0] = jsonObj.datas[i].ControlList1;
                        wccontrol.ControlList[1] = jsonObj.datas[i].ControlList2;
                        wccontrol.ControlList[2] = jsonObj.datas[i].ControlList3;
                        wccontrol.ControlList[3] = jsonObj.datas[i].ControlList4;
                        wccontrol.ControlList[4] = jsonObj.datas[i].ControlList5;
                        wccontrol.ControlList[5] = jsonObj.datas[i].ControlList6;
                        wccontrol.ControlList[6] = jsonObj.datas[i].ControlList7;
                        wccontrol.ControlList[7] = jsonObj.datas[i].ControlList8;
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "WaterCooling Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        //250707 제이스텍 tray id, cell id 추가
        public string JasTechTrayID_Set(string[] value)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/jastechtrayid/set";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string total_cellid = string.Empty;
            string contentMsg = "{";
            total_cellid = "\"" + "trayID" + "\":\"" + value[0] + ","; //트레이 id

            for (int i = 1; i < GlobalClass.MAX_CHANNEL + 1; i++)
            {
                total_cellid += value[i] + ","; //셀 id
            }
            contentMsg += total_cellid.Remove(total_cellid.Length - 1);
            contentMsg += "\"" + "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                if (!string.IsNullOrEmpty(resultStr))
                {
                    var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                    System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                    if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                    else
                    {
                        ret = jsonObj.Explanation;
                    }
                }
                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "JasTech Tray ID Set Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string JasTechTrayID_Read(ref string[] value)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/jastechtrayid/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();
                string resultStr = DecompressToString(response);

                // 프로토콜 문서로 마스터에게 “trayid,cellid1,cellid2,...,cellid96” 이렇게 요청했으나,
                // 실제 마스터에서는 "trayID:trayid","cellID0:cellid1",...,"cellID95:cellid96" 이렇게 와서 기존의 형식을 사용못함 250902
                // 빈칸을 보냈을 경우에 대한 처리도 확인 250902
                var root = JObject.Parse(resultStr);
                var data = root["datas"]?.FirstOrDefault() as JObject;
                if (data != null)
                {
                    value[0] = (string)data["trayID"] ?? string.Empty;

                    for (int i = 0; i < value.Length - 1; i++)
                    {
                        value[i + 1] = (string)data[$"cellID{i}"] ?? string.Empty;
                    }
                }

                string explanation = (string)root["explanation"] ?? string.Empty;
                int result = (int?)root["result"] ?? 0;
                Debug.WriteLine(explanation);
                ret = (result == 1) ? "SUCCESS" : explanation;
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "JasTechTrayID Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        // 24.01.15 fan 제어 추가
        public string Fan_Control(FAN_CONTROL fancontrol, bool manualvalueEnable)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/control";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";


            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "GroupEnable", fancontrol.GroupEnable.ToString());
            contentMsg = keyadd(contentMsg, "BatteryAutoEnable", fancontrol.BatteryAutoEnable.ToString());
            contentMsg = keyadd(contentMsg, "AmbientAutoEnable", fancontrol.AmbientAutoEnable.ToString());

            contentMsg = keyadd(contentMsg, "GroupData1", fancontrol.BatteryGroupData1.SensorNumLow.ToString()
                + "," + fancontrol.BatteryGroupData1.SensorNumHigh.ToString() + "," + fancontrol.BatteryGroupData1.Condition.ToString());
            contentMsg = keyadd(contentMsg, "GroupData2", fancontrol.BatteryGroupData2.SensorNumLow.ToString()
                + "," + fancontrol.BatteryGroupData2.SensorNumHigh.ToString() + "," + fancontrol.BatteryGroupData2.Condition.ToString());
            contentMsg = keyadd(contentMsg, "GroupData3", fancontrol.BatteryGroupData3.SensorNumLow.ToString()
                + "," + fancontrol.BatteryGroupData3.SensorNumHigh.ToString() + "," + fancontrol.BatteryGroupData3.Condition.ToString());
            //contentMsg = keyadd(contentMsg, "AmbientGroupData1", fancontrol.AmbientGroupData1.SensorNumLow.ToString()
            //    + "," + fancontrol.AmbientGroupData1.SensorNumHigh.ToString() + "," + fancontrol.AmbientGroupData1.Condition.ToString());
            //contentMsg = keyadd(contentMsg, "AmbientGroupData2", fancontrol.AmbientGroupData2.SensorNumLow.ToString()
            //    + "," + fancontrol.AmbientGroupData2.SensorNumHigh.ToString() + "," + fancontrol.AmbientGroupData2.Condition.ToString());
            // 24.02.13 fan control  ambient -> battery로 변경 - 이름만
            contentMsg = keyadd(contentMsg, "GroupData4", fancontrol.AmbientGroupData1.SensorNumLow.ToString()
                + "," + fancontrol.AmbientGroupData1.SensorNumHigh.ToString() + "," + fancontrol.AmbientGroupData1.Condition.ToString());
            contentMsg = keyadd(contentMsg, "GroupData5", fancontrol.AmbientGroupData2.SensorNumLow.ToString()
                + "," + fancontrol.AmbientGroupData2.SensorNumHigh.ToString() + "," + fancontrol.AmbientGroupData2.Condition.ToString());

            contentMsg = keyadd(contentMsg, "ControlListCnt", fancontrol.ControlListCnt.ToString());
            for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
            {
                contentMsg = keyadd(contentMsg, "ControlList" + (i + 1).ToString(), fancontrol.ControlList[i].ToString());
            }
            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                contentMsg = keyadd(contentMsg, "Manualvalue" + (i + 1).ToString(), fancontrol.Manualvalue[i].ToString());
            }
            contentMsg = keyadd(contentMsg, "ManualvalueEnable", (manualvalueEnable ? "1" : "0"));
            contentMsg = keyadd(contentMsg, "AControlListCnt", fancontrol.AControlListCnt.ToString());
            for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
            {
                contentMsg = keyadd(contentMsg, "AControlList" + (i + 1).ToString(), fancontrol.AControlList[i].ToString());
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "FAN Control Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string Fan_Set(string[] value)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/control";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "count", "24");
            contentMsg = keyadd(contentMsg, "remote", "1");

            // remote 추가 - battery remote , sys remote
            // 기존 0:auto, 1: manual -> 변경 0:manual, 1:auto
            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                contentMsg = keyadd(contentMsg, "value" + (i).ToString(), value[i]);
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "FAN Control Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string Fan_Stop()
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/fan/control";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "count", "30");
            contentMsg = keyadd(contentMsg, "remote", "0");

            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                contentMsg = keyadd(contentMsg, "value" + (i).ToString(), "0");
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "FAN Control Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string ServoValveWrite(string value)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/write";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "svr_value", value);
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                request.Timeout = 3000; // timeout 추가
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "ServoValve Write Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string MasterBdFWVersionCheck(ref string masterVersion, ref string kernelVersion, ref string tempVersion, ref string fanVersion)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/master/version";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                FWVersionInfoResult jsonObj = JsonConvert.DeserializeObject<FWVersionInfoResult>(resultStr);

                if (jsonObj.Datas.Count > 0)
                {
                    //masterVersion = int.Parse(jsonObj.Datas[0].Fw_version.Substring(0,3)).ToString() + "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(3, 3)).ToString()+ "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(6, 3)).ToString() + "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(9, 3)).ToString();
                    // 23.07.04 Master B'd 버전 변경 -> 0.1.0
                    masterVersion = int.Parse(jsonObj.Datas[0].Fw_version.Substring(0, 3)).ToString() + "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(3, 3)).ToString() + "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(6, 3)).ToString();// + "." + int.Parse(jsonObj.Datas[0].Fw_version.Substring(9, 3)).ToString();
                    kernelVersion = jsonObj.Datas[0].Kernel_version.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "-").Insert(4, "-");
                    tempVersion = jsonObj.Datas[0].Temp_version;
                    fanVersion = jsonObj.Datas[0].Fan_version;
                }
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "FW Version Check Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string SvrOffsetWrite(string[] svroffset)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/offset/write";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            for (int i = 0; i < svroffset.Length; i++)
            {
                contentMsg = keyadd(contentMsg, "value" + i.ToString(), svroffset[i]); // step1: 1~20, 2:21~40, 3:41~60, 4:61~80, 5:81~100
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "SVR Offset Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string SvrOffsetRead(ref string[] svroffset)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/offset/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);
                int cnt = 0;
                if (jsonObj.Datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.Datas.Count; i++)
                    {
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                for (int j = 0; j < svroffset.Length; j++)
                                {
                                    if (prop.Name.CompareTo("value" + j.ToString()) == 0)
                                    {
                                        svroffset[j] = prop.Value.ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Temperature Offset Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }


        public string TempOffsetWrite(string[] tempoffset)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/temperature/offset/write";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "count", GlobalClass.MAX_TEMP_CNT.ToString());
            for (int i = 0; i < tempoffset.Length; i++)
            {
                contentMsg = keyadd(contentMsg, "value" + (i).ToString(), tempoffset[i]);
            }
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Temperature Offset Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string TempOffsetRead(ref string[] tempoffset)
        {
            string ret = string.Empty;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/temperature/offset/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;

            var postData =
                new
                {
                    accessToken = accessToken,
                    masterKey = 1,
                    masterId = "1"
                };
            try
            {
                string contentMsg = JsonConvert.SerializeObject(postData);

                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;

                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);
                int cnt = 0;
                if (jsonObj.Datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.Datas.Count; i++)
                    {
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                if (prop.Name.CompareTo("count") == 0)
                                {
                                    int.TryParse(prop.Value.ToString(), out cnt);
                                    continue;
                                }

                                for (int j = 0; j < cnt; j++)
                                {
                                    if (prop.Name.CompareTo("value" + j.ToString()) == 0)
                                    {
                                        if (j < GlobalClass.MAX_TEMP_CNT) tempoffset[j] = prop.Value.ToString();
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Temperature Offset Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string ServoValveRead(ref string ReadVal)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            //contentMsg = keyadd(contentMsg, "svr_value", value);
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);

                if (jsonObj.Datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.Datas.Count; i++)
                    {
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                if (prop.Name.CompareTo("svr_value") == 0) ReadVal = prop.Value.ToString();
                            }
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;
                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "ServoValve Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string ServoValveSettingWrite(string stepvalue, string timevalue, string rangevalue, string timeoutvalue)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/setting/write";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "svr_step", stepvalue);
            contentMsg = keyadd(contentMsg, "svr_time", timevalue);
            contentMsg = keyadd(contentMsg, "svr_timeout", timeoutvalue);
            contentMsg = keyadd(contentMsg, "svr_range", rangevalue);
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "ServoValve Setting Write Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }

        public string ServoValveSettingRead(ref string ReadStep, ref string ReadTime, ref string ReadRange, ref string ReadTimeout)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/svr/setting/read";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            //contentMsg = keyadd(contentMsg, "svr_value", value);
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);

                if (jsonObj.Datas.Count > 0)
                {
                    for (int i = 0; i < jsonObj.Datas.Count; i++)
                    {
                        var jObj = (JObject)jsonObj.Datas[i];
                        foreach (JToken token in jObj.Children())
                        {
                            if (token is JProperty)
                            {
                                var prop = token as JProperty;
                                if (prop.Name.CompareTo("svr_step") == 0) ReadStep = prop.Value.ToString();
                                if (prop.Name.CompareTo("svr_time") == 0) ReadTime = prop.Value.ToString();
                                if (prop.Name.CompareTo("svr_timeout") == 0) ReadTimeout = prop.Value.ToString();
                                if (prop.Name.CompareTo("svr_range") == 0) ReadRange = prop.Value.ToString();
                            }
                        }
                    }
                }
                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);
                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }
                jsonObj = null;

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "ServoValve Setting Read Ack Timeout(PC)";
            }
            request = null;
            return ret;
        }


        public bool SafetyRun(string code, string boxid, string ch)
        {
            bool ret = false;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/safety/run";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "accessToken", accessToken);
            contentMsg = keyadd(contentMsg, "masterKey", "1");
            contentMsg = keyadd(contentMsg, "masterId", "1");
            contentMsg = keyadd(contentMsg, "selected_BoxId", boxid);
            contentMsg = keyadd(contentMsg, "selected_Condition_Ch", ch);
            contentMsg = keyadd(contentMsg, "selected_Safety_Test_Code", code);

            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Explanation.CompareTo("SUCCESS") == 0)
                {
                    ret = true;
                }

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }

            request = null;
            return ret;
        }

        public bool SafetyRecipeWrite(List<bool> safety_enable, List<string> safety_value)
        {
            bool ret = false;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/safety/write";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "count", safety_enable.Count.ToString());
            for (int i = 0; i < safety_enable.Count; i++)
            {
                contentMsg = keyadd(contentMsg, "enable" + i.ToString(), safety_enable[i].ToString());
            }
            for (int i = 0; i < safety_value.Count; i++)
            {
                contentMsg = keyadd(contentMsg, "value" + i.ToString(), safety_value[i].ToString());
            }

            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Explanation.CompareTo("SUCCESS") == 0)
                {
                    ret = true;
                }

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }

            request = null;
            return ret;
        }

        public bool ChannelBoardRestart()
        {
            bool ret = false;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/channel/board/restart";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.Timeout = SettingInfoClass.WebCommTimeout;
            //request.Date = DateTime.UtcNow;
            //request.Headers.Add("X-Amz-Date", String.Format("{0:ddd,' 'dd' 'MMM' 'yyyy' 'HH':'mm':'ss' 'K}", DateTime.Now));
            //offset = TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow);
            //request.Date = DateTime.Now;


            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "accessToken", accessToken);
            contentMsg = keyadd(contentMsg, "masterKey", "1");
            contentMsg = keyadd(contentMsg, "masterId", "1");

            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Explanation.CompareTo("SUCCESS") == 0)
                {
                    ret = true;
                }

                response.Close();
                response.Dispose();

            }
            catch (Exception e)
            {
                _errormsg = e.Message;
            }

            request = null;
            return ret;
        }

        SafetyRecipeData[] read_safetyrcp;
        public SafetyRecipeData[] SafetyRecipeRead(int read_index)
        {
            ///api/recipe/recipeinfo/read
            ///api/recipe/contactinfo/read
            ///api/recipe/protectioninfo/read

            read_safetyrcp = null;
            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/safetyrecipe/safetyrecipe";
            {
                string pathStrEnd = "info/read";
                string pathIndexStr = string.Empty;
                switch (read_index)
                {
                    case 1: pathIndexStr = "first"; break;
                    case 2: pathIndexStr = "second"; break;
                    case 3: pathIndexStr = "third"; break;
                    case 4: pathIndexStr = "fourth"; break;
                    case 5: pathIndexStr = "fifth"; break;
                    case 6: pathIndexStr = "sixth"; break;
                    case 7: pathIndexStr = "seventh"; break;
                    case 8: pathIndexStr = "eightth"; break;
                    case 9: pathIndexStr = "nineth"; break;
                    case 10: pathIndexStr = "tenth"; break;
                }
                _errormsg = string.Empty;


                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr + pathIndexStr + pathStrEnd);
                request.Method = "POST";
                request.KeepAlive = true;
                request.Accept = "application / json, text / javascript, */*; q = 0.01";
                request.UserAgent = GlobalClass.USER_AGENT;
                request.ContentType = "application/json;charset=utf-8";
                request.ContentLength = 0;
                request.Timeout = SettingInfoClass.WebCommTimeout;
                var postData =
                new
                {
                    accessToken = accessToken,
                    masterId = "1"
                };
                try
                {
                    //Linq to json
                    string contentMsg = JsonConvert.SerializeObject(postData);

                    byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                    request.ContentLength = byteArray.Length;
                    Stream dataStream = request.GetRequestStream();
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    dataStream.Close();
                    dataStream.Dispose();
                    byteArray = null;
                    WebResponse response = request.GetResponse();

                    string resultStr = DecompressToString(response);

                    DynamicResult jsonObj = JsonConvert.DeserializeObject<DynamicResult>(resultStr);

                    if (jsonObj.Datas.Count > 0)
                    {
                        read_safetyrcp = new SafetyRecipeData[jsonObj.Datas.Count];

                        for (int i = 0; i < read_safetyrcp.Length; i++)
                        {
                            read_safetyrcp[i].data = new string[13];

                            var jObj = (JObject)jsonObj.Datas[i];
                            foreach (JToken token in jObj.Children())
                            {
                                if (token is JProperty)
                                {
                                    var prop = token as JProperty;
                                    //if (prop.Name.CompareTo("safetyRecipeKey") == 0) read_rcp.recipe[i].data[0]=(i + 1).ToString();//read_rcp.recipe[i].data[0] = prop.Value.ToString();
                                    if (prop.Name.CompareTo("modeSafeCmd") == 0) read_safetyrcp[i].data[1] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("setSafeCurrent") == 0) read_safetyrcp[i].data[2] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("setSafeVoltage") == 0) read_safetyrcp[i].data[3] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("startSafeVoltage") == 0) read_safetyrcp[i].data[4] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("stopSafeCurrent") == 0) read_safetyrcp[i].data[5] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("stopSafeVoltage") == 0) read_safetyrcp[i].data[6] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("stopSafeTime") == 0) read_safetyrcp[i].data[7] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("stopSafeCapacity") == 0) read_safetyrcp[i].data[8] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("restSafeTime") == 0) read_safetyrcp[i].data[9] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("setSafeTime") == 0) read_safetyrcp[i].data[10] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("currentCriteria") == 0) read_safetyrcp[i].data[11] = prop.Value.ToString();
                                    else if (prop.Name.CompareTo("voltageCriteria") == 0) read_safetyrcp[i].data[12] = prop.Value.ToString();
                                }
                            }
                        }
                    }

                    response.Close();
                    response.Dispose();
                    jsonObj = null;

                }
                catch (Exception e)
                {
                    _errormsg = e.Message;
                }
                request = null;
            }

            return read_safetyrcp;
        }
        public string HVControl(bool onoff)
        {
            string ret = string.Empty;

            string pathStr = _scheme + "://" + _address + ":" + _port.ToString() + "/api/hv/set";
            _errormsg = string.Empty;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(pathStr);
            request.Method = "POST";
            request.KeepAlive = true;
            request.Accept = "application / json, text / javascript, */*; q = 0.01";
            request.UserAgent = GlobalClass.USER_AGENT;
            request.ContentType = "application/json;charset=utf-8";
            request.ContentLength = 0;
            request.Timeout = SettingInfoClass.WebCommTimeout;
            request.Date = DateTime.Now;

            string contentMsg = "{";
            contentMsg = keyadd(contentMsg, "Inverter_onoff", onoff ? "1" : "0"); // 0:미적용, 1:적용
            contentMsg += "}";
            contentMsg = contentMsg.Replace(",}", "}");

            try
            {
                byte[] byteArray = GlobalFunctionClass.Compress(Encoding.UTF8.GetBytes(contentMsg));

                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                dataStream.Dispose();
                byteArray = null;
                WebResponse response = request.GetResponse();

                string resultStr = DecompressToString(response);

                var jsonObj = JsonConvert.DeserializeObject<UserResult>(resultStr);

                System.Diagnostics.Debug.WriteLine(jsonObj.Explanation);

                if (jsonObj.Result == ResultSelect.SUCCESS) ret = "SUCCESS";
                else
                {
                    ret = jsonObj.Explanation;
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception e)
            {
                _errormsg = e.Message;
                if (ret == string.Empty) ret = "Channel Ack Timeout(PC)";
            }

            request = null;
            return ret;
        }
    }
}
