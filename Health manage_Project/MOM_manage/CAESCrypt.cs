using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Configuration;
using System.Diagnostics;
using System.Collections;

public class AESCrypt
{

    #region Private/Protected Member Variables
        /// <summary>
        /// Decryptor
        /// 
        private ICryptoTransform _decryptor;

        /// <summary>
        /// Encryptor
        /// 
        private ICryptoTransform _encryptor;

        /// <summary>
        /// 16-byte Private Key
        /// 

        /// <summary>
        /// Public Key
        /// 

        /// <summary>
        /// Rijndael cipher algorithm
        /// 
        private AesManaged _cipher;

        #endregion

    #region Private/Protected Properties

        private ICryptoTransform Decryptor { get { return _decryptor; } }
        private ICryptoTransform Encryptor { get { return _encryptor; } }

        #endregion

    #region Private/Protected Methods
        #endregion

    #region Constructor

        /// <summary>
        /// Constructor
        /// 
        /// <param name="password">Public key
//        public void Password(string password)
        public AESCrypt(string password)
        {
            //Encode digest
            var md5 = new MD5CryptoServiceProvider();

            byte[] nMD5 = md5.ComputeHash(Encoding.ASCII.GetBytes(password));

            byte[] nKey = Encoding.UTF8.GetBytes("12345678901234567890123456789012");

            Buffer.BlockCopy(nMD5, 0, nKey, 0, 16);

            byte[] nIV = Encoding.UTF8.GetBytes("1234567890123456");

            //Initialize objects
            _cipher = new AesManaged();

            _cipher.Mode = CipherMode.CBC;
//            _cipher.Padding = PaddingMode.None;

//            _cipher.Padding = PaddingMode.PKCS7;
            _cipher.Padding = PaddingMode.Zeros;

            _cipher.KeySize = 256;

            _decryptor = _cipher.CreateDecryptor(nKey, nIV);
            _encryptor = _cipher.CreateEncryptor(nKey, nIV);

        }

        #endregion

    #region Public Properties
        #endregion

    #region Public Methods

        /// <summary>
        /// Decryptor
        /// 
        /// <param name="text">Base64 string to be decrypted
        /// <returns>
        public string DecryptAES(string text)
        {
            try
            {

                // 방화벽에서 문제가 생기는지 블랭크 문자열이 생깁니다.
                // 블랭크는 + 로 처리 하면 문제는 해결 되지만.
                // 응급처치 입니다.
                text = text.Replace(" ", "+");

                byte[] input = Convert.FromBase64String(text);

                var newClearData = Decryptor.TransformFinalBlock(input, 0, input.Length);
                return Encoding.UTF8.GetString(newClearData);
            }
            catch (ArgumentException ae)
            {
                Console.WriteLine("inputCount uses an invalid value or inputBuffer has an invalid offset length. " + ae);
                return null;
            }
            catch (ObjectDisposedException oe)
            {
                Console.WriteLine("The object has already been disposed." + oe);
                return null;
            }


        }

        /// <summary>
        /// Encryptor
        /// 
        /// <param name="text">String to be encrypted
        /// <returns>
        public string EncryptAES(string text)
        {

            try
            {
                var buffer = Encoding.UTF8.GetBytes(text);
                return Convert.ToBase64String(Encryptor.TransformFinalBlock(buffer, 0, buffer.Length));
            }
            catch (ArgumentException ae)
            {
                Console.WriteLine("inputCount uses an invalid value or inputBuffer has an invalid offset length. " + ae);
                return null;
            }
            catch (ObjectDisposedException oe)
            {
                Console.WriteLine("The object has already been disposed." + oe);
                return null;
            }

        }

        #endregion


}
