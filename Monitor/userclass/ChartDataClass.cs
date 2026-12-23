using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public delegate void checkChange(bool charge, bool discharge, bool ocv, bool rest);
    public class ChartDataClass
    {
        public WriteDataTotal winfo = new WriteDataTotal();
        public ContactResultDataTotal cinfo = new ContactResultDataTotal();
        public int datacount = 0;
        public int Cdatacount = 0;
        public string filename = string.Empty;
        public string Cfilename = string.Empty;

        public event checkChange change;

        public ChartDataClass()
        {
            winfo.writehead.channel_bit = new uint[GlobalClass.MAX_SMC_CNT];
            winfo.writedata = new List<WriteData>();

            cinfo.writeChead.channel_bit = new uint[GlobalClass.MAX_SMC_CNT];
            cinfo.writeCdata = new List<ContactResultData>();

            Clear();
        }

        public void Dispose()
        {
            if (winfo.writedata != null)
            {
                winfo.writedata.Clear();
                winfo.writedata = null;
            }
            if (winfo.writehead.channel_bit != null) winfo.writehead.channel_bit = null;

            if (cinfo.writeCdata != null)
            {
                cinfo.writeCdata.Clear();
                cinfo.writeCdata = null;
            }
            if (cinfo.writeChead.channel_bit != null) cinfo.writeChead.channel_bit = null;

            GC.Collect();
        }


        public bool List(TreeView tv)
        {
            bool ret = false;

            tv.Nodes.Clear();
            tv.Nodes.Add(filename);
            try
            {
                for (int i = 0; i < GlobalClass.MAX_CHANNEL_BIT; i++)
                {
                    uint value = winfo.writehead.channel_bit[i];
                    for (int bit = 0; bit < 32; bit++)
                    {
                        if ((value & (1u << bit)) != 0)
                        {
                            if (i == 0) tv.Nodes[0].Nodes.Add((bit + 1).ToString() + "ch");
                            else if (i == 1) tv.Nodes[0].Nodes.Add((bit + 1 + 32).ToString() + "ch");
                            else tv.Nodes[0].Nodes.Add((bit + 1 + 64).ToString() + "ch");
                        }
                    }
                }
                ret = true;
            }
            catch
            {
                ret = false;
            }

            return ret;
        }

        public bool List(DataGridView dg)
        {
            bool ret = false;

            // channel 
            //dg.Rows.Clear(); // 여러개 넣을 때 초기화 하면 안 됨
            try
            {
                for (int i = 0; i < GlobalClass.MAX_CHANNEL_BIT; i++)
                {
                    uint value = winfo.writehead.channel_bit[i];
                    for (int bit = 0; bit < 32; bit++)
                    {
                        if ((value & (1u << bit)) != 0)
                        {
                            if (i == 0) dg.Rows.Add(filename, (bit + 1).ToString() + "ch");
                            else if (i == 1) dg.Rows.Add(filename, (bit + 1 + 32).ToString() + "ch");
                            else dg.Rows.Add(filename, (bit + 1 + 64).ToString() + "ch");
                        }
                    }
                }
                ret = true;
            }
            catch
            {
                ret = false;
            }
            return ret;
        }

        public byte[] FileDecompress(string filePath)
        {
            List<byte> dataList = new List<byte>();

            // Open the binary file
            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                while (reader.BaseStream.Position != reader.BaseStream.Length)
                {
                    // Read the length (first 4 bytes)
                    int length = reader.ReadInt32();

                    // Read the next 'length' bytes as data
                    byte[] data = GlobalFunctionClass.Decompress(reader.ReadBytes(length));

                    // Add the data to the list (excluding the length)
                    dataList.AddRange(data);
                }
            }

            // Return the data as a byte array
            return dataList.ToArray();
        }

        public bool DecompressLoad(byte[] buff)
        {
            bool ret = false;
            Clear();
            try
            {
                //filename = Path.GetFileNameWithoutExtension(filePath);
#if true
                //Trace.WriteLine("1111:" + DateTime.Now.ToString("HH:mm:ss.fff"));
                // 24.10.22 Array Copy 사용, operation 이점
                bool rest = false, charge = false, discharge = false, ocv = false;

                int readIndex = 0;
                int length = (int)BitConverter.ToInt32(buff, readIndex);
                readIndex += 4;
                byte[] head = new byte[length];
                Array.Copy(buff, readIndex, head, 0, length);

                WriteHead writeHead = (WriteHead)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(head), typeof(WriteHead));
                winfo.writehead.version = writeHead.version;
                for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++)
                {
                    winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                }
                readIndex += length;
                head = null;

                while (readIndex < buff.Length)
                {
                    int lengthD = (int)BitConverter.ToInt32(buff, readIndex);
                    readIndex += 4;

                    byte[] data = new byte[lengthD];
                    Array.Copy(buff, readIndex, data, 0, lengthD);
                    //WriteData writeData = (WriteData)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(data), typeof(WriteData));
                    readIndex += lengthD;
                    winfo.writedata.Add((WriteData)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(data), typeof(WriteData)));
                    datacount++;
                    data = null;
                }
                //change(charge, discharge, ocv, rest);
                ret = true;
                buff = null;
                //Trace.WriteLine("2222:" + DateTime.Now.ToString("HH:mm:ss.fff"));
#endif

#if false
                // 24.10.29 압축해제 병렬처리 테스트, 시간 자체는 ReadPackets에서 1.7초, List 넣는부분 9초 걸림 - 기존:10.9초
                Trace.WriteLine("1111:" + DateTime.Now.ToString("HH:mm:ss.fff"));
                List<byte[]> packets = ReadPackets(filePath);
                Trace.WriteLine("2222:" + DateTime.Now.ToString("HH:mm:ss.fff"));
                List<byte[]> decompressedPackets = new List<byte[]>();
                Parallel.ForEach(packets, packet =>
                {
                    byte[] decompressedData = GlobalFunctionClass.Decompress(packet);
                    lock (decompressedPackets)
                    {
                        decompressedPackets.Add(decompressedData);
                    }
                });
                Trace.WriteLine("3333:" + DateTime.Now.ToString("HH:mm:ss.fff"));
                //using (var fileStream = new FileStream(filePath, FileMode.Open))
                //using (var binaryReader = new BinaryReader(fileStream))
                using (MemoryStream memoryStream = new MemoryStream(decompressedPackets[0]))
                using (BinaryReader binaryReader = new BinaryReader(memoryStream))
                {
                    WriteHead writeHead = ReadStructFromBinary<WriteHead>(binaryReader);
                    // Process WriteHead struct
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    
                    //int length = binaryReader.ReadInt32();
                    //byte[] temp1 = Decompress(binaryReader.ReadBytes(length));
                    //// Read the next 'length' bytes as data and decompress and byteToStructure
                    //WriteHead writeHead = (WriteHead)GlobalFunctionClass.ByteToStructure(temp1, typeof(WriteHead));
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++)
                    {
                        winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    }

#if false // head data output - Test Log
                    Console.WriteLine("Version: " + writeHead.version);
                    Console.WriteLine("Channel Bit:");
                    foreach (var channelBit in writeHead.channel_bit) Console.WriteLine(channelBit);
#endif
                    bool charge = false, discharge = false, ocv = false, rest = false;
                    datacount = 0;


                    // Process WriteData structs (variable number of items)
                    while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                    {
                        //int lengthD = binaryReader.ReadInt32();
                        //WriteData writeData = (WriteData)GlobalFunctionClass.ByteToStructure(Decompress(binaryReader.ReadBytes(lengthD)), typeof(WriteData));
                        WriteData writeData = ReadStructFromBinary<WriteData>(binaryReader);
                        winfo.writedata.Add(writeData);
                        datacount++;

                        // 23.07.10 OpMode Check
                        foreach (var channelData in writeData.data)
                        {
                            if (channelData.operation_mode > 0)
                            {
                                switch (channelData.operation_mode)
                                {
                                    case 1:
                                        if (!rest) rest = true;
                                        break;
                                    case 2:
                                    case 3:
                                        if (!charge) charge = true;
                                        break;
                                    case 4:
                                    case 5:
                                        if (!discharge) discharge = true;
                                        break;
                                    case 6:
                                        if (!ocv) ocv = true;
                                        break;
                                }
                            }
                        }
#if false // data output - Test Log
                            // Process WriteData struct
                            Console.WriteLine("SMC Vacuum:");
                            foreach (var vacuum in writeData.smc_Vacuum)
                            {
                                Console.WriteLine(vacuum);
                            }

                            Console.WriteLine("Data:");
                            foreach (var channelData in writeData.data)
                            {
                                // Process WriteChannelData struct
                                Console.WriteLine("Step Num: " + channelData.step_num);
                                Console.WriteLine("Operation Mode: " + channelData.operation_mode);
                                // ... process other fields of WriteChannelData
                            }
#endif

                    }

                    change(charge, discharge, ocv, rest);
                    ret = true;
                }
                Trace.WriteLine("4444:" + DateTime.Now.ToString("HH:mm:ss.fff"));
#endif
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Chart Data Load Fail! (exception : " + ex.Message + ")");
                return ret;
            }

            return ret;
        }

        public bool DecompressLoad(string filePath)
        {
            bool ret = false;
            Clear();
            try
            {
                filename = Path.GetFileNameWithoutExtension(filePath);
                // 24.10.22 Array Copy 사용, operation 이점
                bool rest = false, charge = false, discharge = false, ocv = false;
                bool isMagicNum = false;
                // 24.11.04 Tail Info 추가 - Start Time, End Time 정보 
                // 24.11.20 Tail Info 추가 Step Info - Opmode 추가
                byte[] buff = default;
                WriteTail tailInfo = new WriteTail();

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    fs.Seek((GlobalClass.MAX_TAIL_LENGTH * -1), SeekOrigin.End);

                    byte[] tailBuffer = new byte[GlobalClass.MAX_TAIL_LENGTH];
                    int bytesRead = fs.Read(tailBuffer, 0, tailBuffer.Length);
                    tailInfo = (WriteTail)GlobalFunctionClass.ByteToStructure(tailBuffer, typeof(WriteTail));

                    string magic_num = new string(tailInfo.magic_number);
                    if (magic_num.CompareTo("TAIL") == 0)
                    {
                        for (int i = 0; i < tailInfo.total_step; i++)
                        {
                            Trace.WriteLine((i + 1) + "Step : " + GlobalClass.OpModeList[tailInfo.step[i].opmode]);
                        }

                        Trace.WriteLine("starttime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                        Trace.WriteLine("endtime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));
                        fs.Seek(0, SeekOrigin.Begin);

                        buff = new byte[fs.Length - GlobalClass.MAX_TAIL_LENGTH];
                        bytesRead = fs.Read(buff, 0, buff.Length);
                        isMagicNum = true;
                    }
                    else
                    {
                        // 25.03.18 중간데이터 Load 시 MagicNumber 매칭 삭제
                        LogClass.LogAdd("ChartData DecompressLoad Magic Number Matching Fail(Magic Number : " + magic_num + ")", EnumClass.HISTORY_LEVEL.HIGH);
                        fs.Seek(0, SeekOrigin.Begin);
                        buff = new byte[fs.Length];
                        bytesRead = fs.Read(buff, 0, buff.Length);
                        isMagicNum = true;
                    }
                }

                if (isMagicNum)
                {
                    int readIndex = 0;
                    int length = (int)BitConverter.ToInt32(buff, readIndex);
                    readIndex += 4;
                    byte[] head = new byte[length];
                    Array.Copy(buff, readIndex, head, 0, length);

                    var a = GlobalFunctionClass.Decompress(head);
                    WriteHead writeHead = (WriteHead)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(head), typeof(WriteHead));
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++)
                    {
                        winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    }
                    readIndex += length;
                    head = null;
                    
                    if (writeHead.version == 0x01)
                    {
                        // 초기화만
                        winfo.trayiddata.trayId = string.Empty;
                        winfo.trayiddata.cellId = new string[GlobalClass.MAX_CHANNEL];
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            winfo.trayiddata.cellId[i] = string.Empty;
                    }
                    else if (writeHead.version == 0x02) // 25.07.25 트레이아이디 있는 펌웨어 파일 기준
                    {
                        int lengthT = (int)BitConverter.ToInt32(buff, readIndex);
                        readIndex += 4;
                        byte[] tray_cell_IdBytes = new byte[lengthT];
                        Array.Copy(buff, readIndex, tray_cell_IdBytes, 0, lengthT);
                        readIndex += lengthT;

                        byte[] decompressed = GlobalFunctionClass.Decompress(tray_cell_IdBytes);

                        if (decompressed.Length != 7760)
                        {
                            return false;
                        }

                        int readIndexT = 0;

                        byte[] decompressed_trayIdBytes = new byte[80];
                        Array.Copy(decompressed, readIndexT, decompressed_trayIdBytes, 0, 80);
                        winfo.trayiddata.trayId = Encoding.ASCII.GetString(decompressed_trayIdBytes).Replace("\0", "");
                        readIndexT += 80;

                        winfo.trayiddata.cellId = new string[96];
                        for (int i = 0; i < 96; i++)
                        {
                            byte[] decompressed_cellIdBytes = new byte[80];
                            Array.Copy(decompressed, readIndexT, decompressed_cellIdBytes, 0, 80);
                            winfo.trayiddata.cellId[i] = Encoding.ASCII.GetString(decompressed_cellIdBytes).Replace("\0", "");
                            readIndexT += 80;
                        }
                    }

                    while (readIndex < buff.Length)
                    {
                        int lengthD = (int)BitConverter.ToInt32(buff, readIndex);
                        readIndex += 4;

                        byte[] data = new byte[lengthD];
                        Array.Copy(buff, readIndex, data, 0, lengthD);
                        WriteData writeData = (WriteData)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(data), typeof(WriteData));
                        readIndex += lengthD;
                        winfo.writedata.Add(writeData);
                        datacount++;
                        data = null;
                        // 23.07.10 OpMode Check
                        foreach (var channelData in writeData.data)
                        {
                            if (channelData.operation_mode > 0)
                            {
                                switch (channelData.operation_mode)
                                {
                                    case 1:
                                        if (!rest) rest = true;
                                        break;
                                    case 2:
                                    case 3:
                                        if (!charge) charge = true;
                                        break;
                                    case 4:
                                    case 5:
                                        if (!discharge) discharge = true;
                                        break;
                                    case 6:
                                        if (!ocv) ocv = true;
                                        break;
                                }
                                
                            }
                        }
                    }
                    change(charge, discharge, ocv, rest);
                    ret = true;
                    buff = null;
                } 

#if false
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                using (var binaryReader = new BinaryReader(fileStream))
                {
                    //WriteHead writeHead = ReadStructFromBinary<WriteHead>(binaryReader);
                    // Process WriteHead struct
                    //winfo.writehead.version = writeHead.version;
                    //for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    
                    int length = binaryReader.ReadInt32();
                    byte[] temp1 = Decompress(binaryReader.ReadBytes(length));
                    // Read the next 'length' bytes as data and decompress and byteToStructure
                    WriteHead writeHead = (WriteHead)GlobalFunctionClass.ByteToStructure(temp1, typeof(WriteHead));
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++)
                    {
                        winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    }

#if false // head data output - Test Log
                    Console.WriteLine("Version: " + writeHead.version);
                    Console.WriteLine("Channel Bit:");
                    foreach (var channelBit in writeHead.channel_bit) Console.WriteLine(channelBit);
#endif
                    bool charge = false, discharge = false, ocv = false, rest = false, ambientTemp = false;
                    datacount = 0;


                    // Process WriteData structs (variable number of items)
                    while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                    {
                        int lengthD = binaryReader.ReadInt32();
                        WriteData writeData = (WriteData)GlobalFunctionClass.ByteToStructure(Decompress(binaryReader.ReadBytes(lengthD)), typeof(WriteData));
                        //WriteData writeData = ReadStructFromBinary<WriteData>(binaryReader);
                        winfo.writedata.Add(writeData);
                        datacount++;

                        // 23.07.10 OpMode Check
                        foreach (var channelData in writeData.data)
                        {
                            if (channelData.operation_mode > 0)
                            {
                                switch (channelData.operation_mode)
                                {
                                    case 1:
                                        if (!rest) rest = true;
                                        break;
                                    case 2:
                                    case 3:
                                        if (!charge) charge = true;
                                        break;
                                    case 4:
                                    case 5:
                                        if (!discharge) discharge = true;
                                        break;
                                    case 6:
                                        if (!ocv) ocv = true;
                                        break;
                                }
                            }
                        }
#if false // data output - Test Log
                            // Process WriteData struct
                            Console.WriteLine("SMC Vacuum:");
                            foreach (var vacuum in writeData.smc_Vacuum)
                            {
                                Console.WriteLine(vacuum);
                            }

                            Console.WriteLine("Data:");
                            foreach (var channelData in writeData.data)
                            {
                                // Process WriteChannelData struct
                                Console.WriteLine("Step Num: " + channelData.step_num);
                                Console.WriteLine("Operation Mode: " + channelData.operation_mode);
                                // ... process other fields of WriteChannelData
                            }
#endif

                    }

                    change(charge, discharge, ocv, rest, ambientTemp);
                    ret = true;
                }
#endif
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", EnumClass.HISTORY_LEVEL.HIGH);
                return ret;
            }

            return ret;
        }

        public bool JasTechDecompressLoad(string filePath)
        {
            bool ret = false;
            Clear();
            try
            {
                filename = Path.GetFileNameWithoutExtension(filePath);
                // 24.10.22 Array Copy 사용, operation 이점
                bool rest = false, charge = false, discharge = false, ocv = false;
                bool isMagicNum = false;
                // 24.11.04 Tail Info 추가 - Start Time, End Time 정보 
                // 24.11.20 Tail Info 추가 Step Info - Opmode 추가
                byte[] buff = default;
                WriteTail tailInfo = new WriteTail();

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    fs.Seek((GlobalClass.MAX_TAIL_LENGTH * -1), SeekOrigin.End);

                    byte[] tailBuffer = new byte[GlobalClass.MAX_TAIL_LENGTH];
                    int bytesRead = fs.Read(tailBuffer, 0, tailBuffer.Length);
                    tailInfo = (WriteTail)GlobalFunctionClass.ByteToStructure(tailBuffer, typeof(WriteTail));

                    string magic_num = new string(tailInfo.magic_number);
                    if (magic_num.CompareTo("TAIL") == 0)
                    {
                        for (int i = 0; i < tailInfo.total_step; i++)
                        {
                            Trace.WriteLine((i + 1) + "Step : " + GlobalClass.OpModeList[tailInfo.step[i].opmode]);
                        }

                        Trace.WriteLine("starttime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                        Trace.WriteLine("endtime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));
                        fs.Seek(0, SeekOrigin.Begin);

                        buff = new byte[fs.Length - GlobalClass.MAX_TAIL_LENGTH];
                        bytesRead = fs.Read(buff, 0, buff.Length);
                        isMagicNum = true;
                    }
                    else
                    {
                        // 25.03.18 중간데이터 Load 시 MagicNumber 매칭 삭제
                        LogClass.LogAdd("ChartData DecompressLoad Magic Number Matching Fail(Magic Number : " + magic_num + ")", EnumClass.HISTORY_LEVEL.HIGH);
                        fs.Seek(0, SeekOrigin.Begin);
                        buff = new byte[fs.Length];
                        bytesRead = fs.Read(buff, 0, buff.Length);
                        isMagicNum = true;

                    }
                }

                if (isMagicNum)
                {
                    int readIndex = 0;
                    int length = (int)BitConverter.ToInt32(buff, readIndex);
                    readIndex += 4;
                    byte[] head = new byte[length];
                    Array.Copy(buff, readIndex, head, 0, length);

                    WriteHead writeHead = (WriteHead)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(head), typeof(WriteHead));
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++)
                    {
                        winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    }
                    readIndex += length;
                    head = null;

                    while (readIndex < buff.Length)
                    {
                        int lengthD = (int)BitConverter.ToInt32(buff, readIndex);
                        readIndex += 4;

                        byte[] data = new byte[lengthD];
                        Array.Copy(buff, readIndex, data, 0, lengthD);
                        WriteData writeData = (WriteData)GlobalFunctionClass.ByteToStructure(GlobalFunctionClass.Decompress(data), typeof(WriteData));
                        readIndex += lengthD;
                        winfo.writedata.Add(writeData);
                        datacount++;
                        data = null;
                    }
                    ret = true;
                    buff = null;
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", EnumClass.HISTORY_LEVEL.HIGH);
                return ret;
            }

            return ret;
        }

        public bool Load(string filePath)
        {
            bool ret = false;
            Clear();

            try
            {
                filename = Path.GetFileNameWithoutExtension(filePath);

                using (var fileStream = new FileStream(filePath, FileMode.Open))
                using (var binaryReader = new BinaryReader(fileStream))
                {
                    WriteHead writeHead = ReadStructFromBinary<WriteHead>(binaryReader);

                    // Process WriteHead struct
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
#if false // head data output - Test Log
                    Console.WriteLine("Version: " + writeHead.version);
                    Console.WriteLine("Channel Bit:");
                    foreach (var channelBit in writeHead.channel_bit) Console.WriteLine(channelBit);
#endif
                    bool charge = false, discharge = false, ocv = false, rest = false, ambientTemp = false;
                    datacount = 0;
                    // 24.01.03 분위기 온도센서 추가, version 0->1 로 판단
                    bool old_version = false;
                    if (writeHead.version < 1)
                    {
                        old_version = true;
                        ambientTemp = false;
                    }
                    else ambientTemp = true;


                    // Process WriteData structs (variable number of items)
                    while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                    {
                        if (old_version)
                        {
                            WriteData_Old writeData_old = ReadStructFromBinary<WriteData_Old>(binaryReader);

                            WriteData writeData = new WriteData();
                            writeData.smc_Vacuum = new float[GlobalClass.MAX_CHANNEL_BIT];
                            writeData.system_temp = new float[GlobalClass.MAX_SYSTEM_TEMP_CNT];
                            writeData.data = new WriteChannelData[GlobalClass.MAX_CHANNEL];
                            Array.Copy(writeData_old.smc_Vacuum, writeData.smc_Vacuum, writeData_old.smc_Vacuum.Length);
                            Array.Clear(writeData.system_temp, 0, writeData.system_temp.Length);
                            writeData.insertedtime = writeData_old.insertedtime;
                            Array.Copy(writeData_old.data, writeData.data, writeData_old.data.Length);
                            winfo.writedata.Add(writeData);
                            datacount++;

                            // 23.07.10 OpMode Check
                            foreach (var channelData in writeData.data)
                            {
                                if (channelData.operation_mode > 0)
                                {
                                    switch (channelData.operation_mode)
                                    {
                                        case 1:
                                            if (!rest) rest = true;
                                            break;
                                        case 2:
                                        case 3:
                                            if (!charge) charge = true;
                                            break;
                                        case 4:
                                        case 5:
                                            if (!discharge) discharge = true;
                                            break;
                                        case 6:
                                            if (!ocv) ocv = true;
                                            break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            WriteData writeData = ReadStructFromBinary<WriteData>(binaryReader);
                            winfo.writedata.Add(writeData);
                            datacount++;

                            // 23.07.10 OpMode Check
                            foreach (var channelData in writeData.data)
                            {
                                if (channelData.operation_mode > 0)
                                {
                                    switch (channelData.operation_mode)
                                    {
                                        case 1:
                                            if (!rest) rest = true;
                                            break;
                                        case 2:
                                        case 3:
                                            if (!charge) charge = true;
                                            break;
                                        case 4:
                                        case 5:
                                            if (!discharge) discharge = true;
                                            break;
                                        case 6:
                                            if (!ocv) ocv = true;
                                            break;
                                    }
                                }
                            }
                        }
#if false // data output - Test Log
                        // Process WriteData struct
                        Console.WriteLine("SMC Vacuum:");
                        foreach (var vacuum in writeData.smc_Vacuum)
                        {
                            Console.WriteLine(vacuum);
                        }

                        Console.WriteLine("Data:");
                        foreach (var channelData in writeData.data)
                        {
                            // Process WriteChannelData struct
                            Console.WriteLine("Step Num: " + channelData.step_num);
                            Console.WriteLine("Operation Mode: " + channelData.operation_mode);
                            // ... process other fields of WriteChannelData
                        }
#endif
                    }
                    change(charge, discharge, ocv, rest);
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", EnumClass.HISTORY_LEVEL.HIGH);
                return ret;
            }

            return ret;
        }

        public int Contact_Load(string filePath)
        {
            //bool ret = false;
            int ret = -1;
            Clear_Contact();

            try
            {
                Cfilename = Path.GetFileNameWithoutExtension(filePath);

                using (var fileStream = new FileStream(filePath, FileMode.Open))
                using (var binaryReader = new BinaryReader(fileStream))
                {
                    ContactResultHead writeHead = ReadStructFromBinary<ContactResultHead>(binaryReader);

                    // Process WriteHead struct
                    cinfo.writeChead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) cinfo.writeChead.channel_bit[i] = writeHead.channel_bit[i];

                    Cdatacount = 0;

                    // Process WriteData structs (variable number of items)
                    while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                    {
                        ContactResultData writeData = ReadStructFromBinary<ContactResultData>(binaryReader);
                        cinfo.writeCdata.Add(writeData);
                        Cdatacount++;
                    }
                    ret = Cdatacount - 1;
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", HISTORY_LEVEL.HIGH);
                return ret;
            }

            return ret;
        }

        public int Contact_Load_From_FTP(string ftpUrl, string ftpUserName, string ftpPassword)
        {
            //bool ret = false;
            int ret = -1;
            Clear_Contact();

            try
            {
                filename = Path.GetFileNameWithoutExtension(ftpUrl);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(ftpUserName, ftpPassword);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    responseStream.CopyTo(memoryStream); // responseStream의 데이터를 MemoryStream으로 복사
                    memoryStream.Position = 0;

                    using (BinaryReader binaryReader = new BinaryReader(memoryStream))
                    {
                        ContactResultHead writeHead = ReadStructFromBinary<ContactResultHead>(binaryReader);

                        // Process WriteHead struct
                        cinfo.writeChead.version = writeHead.version;
                        for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) cinfo.writeChead.channel_bit[i] = writeHead.channel_bit[i];

                        Cdatacount = 0;

                        // Process WriteData structs (variable number of items)
                        while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                        {
                            ContactResultData writeData = ReadStructFromBinary<ContactResultData>(binaryReader);
                            cinfo.writeCdata.Add(writeData);
                            Cdatacount++;
                        }
                        ret = Cdatacount - 1;
                    }
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", HISTORY_LEVEL.HIGH);
                return ret;
            }

            return ret;
        }

        private static T ReadStructFromBinary<T>(BinaryReader binaryReader)
        {
            byte[] buffer = new byte[Marshal.SizeOf<T>()];
            binaryReader.Read(buffer, 0, buffer.Length);

            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            T result = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
            handle.Free();
            buffer = null;

            return result;
        }

        public void Clear()
        {
            try
            {
                winfo.writehead.version = 0;
                for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = 0;
                winfo.writedata.Clear();
                datacount = 0;
                filename = string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ChartDataClass Clear() Exception ex : " + ex.Message);
            }
        }

        public void Clear_Contact()
        {
            try
            {
                cinfo.writeChead.version = 0;
                for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) cinfo.writeChead.channel_bit[i] = 0;
                cinfo.writeCdata.Clear();
                Cdatacount = 0;
                Cfilename = string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ChartDataClass Clear() Exception ex : " + ex.Message);
            }
        }

        public bool Result_Load(string filePath)
        {
            bool ret = false;
            Clear();

            try
            {
                filename = Path.GetFileNameWithoutExtension(filePath);

                using (var fileStream = new FileStream(filePath, FileMode.Open))
                using (var binaryReader = new BinaryReader(fileStream))
                {
                    WriteHead writeHead = ReadStructFromBinary<WriteHead>(binaryReader);

                    // Process WriteHead struct
                    winfo.writehead.version = writeHead.version;
                    for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];
                    bool charge = false, discharge = false, ocv = false, rest = false, ambientTemp = false;
                    datacount = 0;


                    // Process WriteData structs (variable number of items)
                    while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
                    {
                        WriteData writeData = ReadStructFromBinary<WriteData>(binaryReader);
                        winfo.writedata.Add(writeData);
                        datacount++;

                        // 23.07.10 OpMode Check
                        foreach (var channelData in writeData.data)
                        {
                            if (channelData.operation_mode > 0)
                            {
                                switch (channelData.operation_mode)
                                {
                                    case 1:
                                        if (!rest) rest = true;
                                        break;
                                    case 2:
                                    case 3:
                                        if (!charge) charge = true;
                                        break;
                                    case 4:
                                    case 5:
                                        if (!discharge) discharge = true;
                                        break;
                                    case 6:
                                        if (!ocv) ocv = true;
                                        break;
                                }
                            }
                        }
                    }
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", HISTORY_LEVEL.LOW);
                return ret;
            }

            return ret;
        }

        public bool Result_Load_From_FTP(string ftpUrl, string ftpUserName, string ftpPassword)
        {
            bool ret = false;
            Clear();

            try
            {
                filename = Path.GetFileNameWithoutExtension(ftpUrl);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(ftpUserName, ftpPassword);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    responseStream.CopyTo(memoryStream); // responseStream의 데이터를 MemoryStream으로 복사
                    memoryStream.Position = 0;

                    using (BinaryReader binaryReader = new BinaryReader(memoryStream))
                    {
                        WriteHead writeHead = ReadStructFromBinary<WriteHead>(binaryReader); // Process WriteHead struct
                        winfo.writehead.version = writeHead.version;
                        for (int i = 0; i < GlobalClass.MAX_SMC_CNT; i++) winfo.writehead.channel_bit[i] = writeHead.channel_bit[i];

                        if(writeHead.version == 0x01) // TrayId 추가 전 펌웨어 버전
                        {
                            // 실수로 접근해서 에러 발생하는 것 방지용 초기화만!
                            winfo.trayiddata.trayId = string.Empty;
                            winfo.trayiddata.cellId = new string[GlobalClass.MAX_CHANNEL];
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                winfo.trayiddata.cellId[i] = string.Empty;
                            }
                        }   
                        else if(writeHead.version == 0x02) // 25.07.23 TrayId 추가 후 펌웨어 버전
                        {
                            // Tray ID (80바이트)
                            byte[] trayIdBytes = binaryReader.ReadBytes(80);
                            winfo.trayiddata.trayId = Encoding.ASCII.GetString(trayIdBytes).TrimEnd('\0');

                            // Cell ID 96개 (80바이트씩)
                            winfo.trayiddata.cellId = new string[GlobalClass.MAX_CHANNEL];
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                byte[] cellIdBytes = binaryReader.ReadBytes(80);
                                winfo.trayiddata.cellId[i] = Encoding.ASCII.GetString(cellIdBytes).TrimEnd('\0');
                            }
                        }

                        bool charge = false, discharge = false, ocv = false, rest = false, ambientTemp = false; datacount = 0; // Process WriteData structs (variable number of items)

                        while ((binaryReader.BaseStream.Position < binaryReader.BaseStream.Length))
                        {
                            WriteData writeData = ReadStructFromBinary<WriteData>(binaryReader);
                            winfo.writedata.Add(writeData);
                            datacount++; // 23.07.10 OpMode Check
                            foreach (var channelData in writeData.data)
                            {
                                if (channelData.operation_mode > 0)
                                {
                                    switch (channelData.operation_mode)
                                    {
                                        case 1:
                                            if (!rest) rest = true;
                                            break;
                                        case 2:
                                        case 3:
                                            if (!charge) charge = true;
                                            break;
                                        case 4:
                                        case 5:
                                            if (!discharge) discharge = true;
                                            break;
                                        case 6:
                                            if (!ocv) ocv = true;
                                            break;
                                    }
                                }
                            }
                        }
                        ret = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("Chart Data Load Fail! (exception : " + ex.Message + ")", HISTORY_LEVEL.LOW);
                return ret;
            }

            return ret;
        }
    }
}
