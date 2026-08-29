using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO.Compression;

using System.Diagnostics;

namespace MOM_manage
{

    class NetworkManager
    {

        const string CRYPT_PASSWORD = "FlyUpTest";

        // const string SERVER_URL = "http://localhost:8272/";  // 로컬.
        //const string SERVER_URL = "http://47.74.236.221:8272/";      // Alibaba Server.
        //const string SERVER_URL = "http://192.168.229.129:8272/";  // 로컬.

        const string SERVER_URL = "http://flyup.morningcopi.com:8272/";  // 로컬.

        public void RequestServer(Dictionary<string, object> value, Action<Dictionary<string, object>> OnExecute) {

            string sData = MiniJSON.Json.Serialize(value);

            // Trace.WriteLine("원시 데이터 : " + sData);

            // 문자열 압축. 
            string sCompress = Compress(sData);
            // Trace.WriteLine("압축 : " + sCompress);

            // 문자열 암호화.
            AESCrypt crypt = new AESCrypt(CRYPT_PASSWORD);
            sData = crypt.EncryptAES(sCompress);
            // Trace.WriteLine("암호화 : " + sData);

            // Server Request.
            String callUrl = SERVER_URL + "?query=" + sData;
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(callUrl);
            httpWebRequest.ContentType = "application/x-www-form-urlencoded; charset=UTF-8";

            using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
            {

                // Server Response.
                using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.GetEncoding("UTF-8")))
                {
                    string sResponse = streamReader.ReadToEnd();
                    Trace.WriteLine("Response : " + sResponse);

                    streamReader.Close();
                    httpWebResponse.Close();

                    // 함호 해독.
                    string sDecrypt = crypt.DecryptAES(sResponse);
                    Trace.WriteLine("Decrypt : " + sDecrypt);
                    Trace.WriteLine("");

                    // 압축 풀기.
                    string sDecompress = Decompress(sDecrypt);
                    Trace.WriteLine("Decompress : " + sDecompress);

                    OnExecute((Dictionary<string, object>)MiniJSON.Json.Deserialize(sDecompress));

                }

            }

        }

        private string Decompress(string sValue)
        {

            // 문자열 압축 해제

            sValue = sValue.Replace("\0", "");

            string output = null;

            byte[] cmpData = Convert.FromBase64String(sValue);

            using (var decomStream = new MemoryStream(cmpData))
            using (var hgs = new GZipStream(decomStream, CompressionMode.Decompress))
            using (var reader = new StreamReader(hgs))
                output = reader.ReadToEnd();

            return output;

        }

        private string Compress(string sValue)
        {

            // 문자열 압축

            byte[] compressed = null;

            var rowData = Encoding.UTF8.GetBytes(sValue);

            using (var outStream = new MemoryStream())
            {
                using (var hgs = new GZipStream(outStream, CompressionMode.Compress))
                    hgs.Write(rowData, 0, rowData.Length);
                compressed = outStream.ToArray();
            }

            return Convert.ToBase64String(compressed);

        }

    }

}
