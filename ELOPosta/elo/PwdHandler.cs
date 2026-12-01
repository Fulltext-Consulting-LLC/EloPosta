using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace ELOPosta.elo
{
    /// <summary>
    /// A Configban tárolt jelszó titkosításához és visszafejtéséhez
    /// </summary>
    static class PwdHandler
    {
        /// <summary>
        /// seed
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        private static byte[] getBytes(int n) {
            PasswordDeriveBytes pdb = new PasswordDeriveBytes("Unicode.GetBytes", new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            return pdb.GetBytes(n);
        }
        
        /// <summary>
        /// Titkosított jelszó
        /// </summary>
        /// <param name="clearText"></param>
        /// <returns></returns>
        public static String encrypt(String clearText)
        {
            String ret = "";
            byte[] clearBytes = System.Text.Encoding.Unicode.GetBytes(clearText);
            MemoryStream ms = new MemoryStream();
            SymmetricAlgorithm sma = new RijndaelManaged();

            sma.Key = getBytes(32);
            sma.IV = getBytes(16);

            ICryptoTransform encryptor = sma.CreateEncryptor();
            CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            cs.Write(clearBytes, 0, clearBytes.Length);
            cs.Close();
            ret = Convert.ToBase64String(ms.ToArray());
            return ret;
        }

        /// <summary>
        /// Visszafejtett jelszó
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public static String decrypt(String cipherText)
        {
            String ret = "";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            MemoryStream ms = new MemoryStream();
            SymmetricAlgorithm sma = new RijndaelManaged();

            sma.Key = getBytes(32);
            sma.IV = getBytes(16);

            ICryptoTransform decryptor = sma.CreateDecryptor();
            CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write);
            cs.Write(cipherBytes, 0, cipherBytes.Length);
            cs.Close();
            ret = System.Text.Encoding.Unicode.GetString(ms.ToArray());
            return ret;
        }
    }
}
