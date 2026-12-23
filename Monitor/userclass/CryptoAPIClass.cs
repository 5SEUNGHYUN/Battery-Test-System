using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Monitor.userclass;

namespace Monitor
{
    class CryptoAPIClass
    {
        public static string Encryptor(string p_data)
        {
            byte[] Skey = new byte[8];
            Skey = ASCIIEncoding.ASCII.GetBytes(GlobalClass.KEY);
            if (Skey.Length != 8)
            {
                throw (new Exception("Invalid key. Key length must be 8 byte."));
            }
            DESCryptoServiceProvider rc2 = new DESCryptoServiceProvider();
            rc2.Key = Skey;
            rc2.IV = Skey;
            MemoryStream ms = new MemoryStream();
            CryptoStream cryStream = new CryptoStream(ms, rc2.CreateEncryptor(), CryptoStreamMode.Write);
            byte[] data = Encoding.ASCII.GetBytes(p_data.ToCharArray());
            cryStream.Write(data, 0, data.Length);
            cryStream.FlushFinalBlock();
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decryptor(string p_data)
        {
            byte[] Skey = new byte[8];
            Skey = ASCIIEncoding.ASCII.GetBytes(GlobalClass.KEY);
            DESCryptoServiceProvider rc2 = new DESCryptoServiceProvider();
            rc2.Key = Skey;
            rc2.IV = Skey;
            MemoryStream ms = new MemoryStream();
            CryptoStream cryStream = new CryptoStream(ms, rc2.CreateDecryptor(), CryptoStreamMode.Write);
            byte[] data = Convert.FromBase64String(p_data);
            cryStream.Write(data, 0, data.Length);
            cryStream.FlushFinalBlock();
            string s = Encoding.ASCII.GetString(ms.GetBuffer());
            return s.Remove(s.IndexOf('\0'));
        }
    }
}
