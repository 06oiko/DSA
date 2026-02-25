using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Windows.Forms;
using static DSA_cipher.GlobalVariables;
using static System.Net.Mime.MediaTypeNames;
using System.Drawing;
using System.IO;
using Org.BouncyCastle.Crypto.Digests;
using System.Collections;
using System.Security.Policy;

namespace DSA_cipher
{
    internal class Functions
    {
        private static BigInteger GenerateRandom13DigitNumber()
        {
            Random random = new Random();

            BigInteger minValue = BigInteger.Pow(10, 12);
            BigInteger maxValue = BigInteger.Pow(10, 13) - 1;

            byte[] buffer = new byte[13];
            random.NextBytes(buffer); // generate random 13 bytes for number
            BigInteger result = new BigInteger(buffer);

            result = BigInteger.Abs(result % (maxValue - minValue + 1)) + minValue; // range of numbers: (maxValue - minValue + 1), (+min value) for back to range if % will 0

            return result;
        }

        internal static bool CheckPrimary(BigInteger test_number, int k)
        {
            if (test_number == 2 || test_number == 3) return true;
            if (test_number % 2 == 0) return false;

            BigInteger d = test_number - 1;

            int pow = 0;

            while (d % 2 == 0)
            {
                d /= 2;
                pow++;
            }

            for (int i = 0; i < k; i++)
            {
                Random random = new Random();
                byte[] buffer = new byte[test_number.ToByteArray().Length]; // generate bytes in max_range

                BigInteger random_number_for_test;

                do
                {
                    random.NextBytes(buffer);

                    random_number_for_test = new BigInteger(buffer);
                }
                while (random_number_for_test < 2 || random_number_for_test > test_number - 2);

                BigInteger x = BigInteger.ModPow(random_number_for_test, d, test_number);

                if (x == 1 || x == test_number - 1) continue;

                for (int r = 1; r < pow; pow--)
                {
                    x = BigInteger.ModPow(x, 2, test_number);

                    if (x == 1) return false;

                    if (x == test_number - 1) break;
                }

                if (x != test_number - 1) return false;
            }

            return true;
        }

        public static BigInteger GeneratePrimeRandomNumber()
        {
            BigInteger a = new BigInteger();

            do
            {
                a = GenerateRandom13DigitNumber();
            }
            while (CheckPrimary(a, 20) != true);

            return a;
        }

        public static void CalculateEilerFunc(BigInteger p, BigInteger q)
        {
            eiler_func = (p - 1) * (q - 1);
        }

        public static void OpenExponent()
        {
            public_key = 65537;
            if (BigInteger.GreatestCommonDivisor(public_key, eiler_func) != 1)
            {
                public_key = 257;
                if (BigInteger.GreatestCommonDivisor(public_key, eiler_func) != 1)
                {
                    public_key = 17;
                    if (BigInteger.GreatestCommonDivisor(public_key, eiler_func) != 1)
                    {
                        throw new Exception("enc_exp none");
                    }
                }
            }
        }

        public static void CalcPrivateKey(BigInteger baseValue, BigInteger modulus)
        {
            BigInteger originalModulus = modulus;
            BigInteger temp;
            BigInteger quotient;
            BigInteger previousCoefficient = 0;
            BigInteger currentCoefficient = 1;

            while (baseValue > 1)
            {
                quotient = baseValue / modulus;

                temp = modulus;
                modulus = baseValue % modulus;
                baseValue = temp;

                temp = previousCoefficient;
                previousCoefficient = currentCoefficient - quotient * previousCoefficient;
                currentCoefficient = temp;
            }

            if (currentCoefficient < 0) currentCoefficient += originalModulus;

            _private_key = currentCoefficient;
        }

        internal static void InitConstant(BigInteger a, BigInteger b)
        {
            module = a * b;
            CalculateEilerFunc(a, b);
            OpenExponent();
            CalcPrivateKey(public_key, eiler_func);
        }

        internal static BigInteger Encrypt(BigInteger m)
        {
            BigInteger pk = _private_key;
            BigInteger mod = module;
            return BigInteger.ModPow(m, _private_key, module);
        }

        internal static BigInteger Decrypt(BigInteger c)
        {
            BigInteger pk = _private_key;
            BigInteger mod = module;
            return BigInteger.ModPow(c, public_key, module);
        }

        internal static void ExportPublicKey(string tempPath)
        {
            string publicKeyBase64 = Convert.ToBase64String(public_key.ToByteArray());
            string moduleBase64 = Convert.ToBase64String(module.ToByteArray());

            string textForFile = "RSA VEŘEJNÝ_KLÍČ_V_BASE64\n" + 
                                 $"{publicKeyBase64}\n" + 
                                 $"{moduleBase64}";

            File.WriteAllText(tempPath, textForFile);
        }

        internal static void ExportPrivateKey(string tempPath)
        {
            string publicKeyBase64 = Convert.ToBase64String(_private_key.ToByteArray());
            string moduleBase64 = Convert.ToBase64String(module.ToByteArray());

            string textForFile = "RSA SOUKROMÝ_KLÍČ_V_BASE64\n" +
                                 $"{publicKeyBase64}\n" +
                                 $"{moduleBase64}";

            File.WriteAllText(tempPath, textForFile);
        }

        internal static void ImportPublicKey(string pathPublicKey) 
        {
            string[] textPublicKey = File.ReadAllText(pathPublicKey).Split('\n');

            public_key = new BigInteger(Convert.FromBase64String(textPublicKey[1]));
            module = new BigInteger(Convert.FromBase64String(textPublicKey[2]));
        }

        internal static void ImportPrivateKey(string pathPrivateKey)
        {
            string[] textPrivateKey = File.ReadAllText(pathPrivateKey).Split('\n');

            _private_key = new BigInteger(Convert.FromBase64String(textPrivateKey[1]));
            module = new BigInteger(Convert.FromBase64String(textPrivateKey[2]));
        }

        internal static string Sign(string pathToFile) 
        {
            string tmpSign = Path.Combine(Path.GetTempPath(), "podpis.sign");
            File.Delete(tmpSign);

            string encryptHash = EncryptByBlocks(CalcSha3Hash(pathToFile));

            string textForFileSign = "RSA_SHA3-512\n" +
                                     $"{encryptHash}";

            File.WriteAllText(tmpSign, textForFileSign);

            return tmpSign;
        }

        private static byte[] CalcSha3Hash(string filePath)
        {
            Sha3Digest sha3 = new Sha3Digest(512);

            byte[] fileBytes = File.ReadAllBytes(filePath);
            sha3.BlockUpdate(fileBytes, 0, fileBytes.Length);

            byte[] hashBytes = new byte[sha3.GetDigestSize()];
            sha3.DoFinal(hashBytes, 0);

            return hashBytes;
        }

        internal static void CheckSign(string pathToSignFile, string pathOriginalFile) 
        {
            string hash = Convert.ToBase64String(CalcSha3Hash(pathOriginalFile));

            string[] textPublicKey = File.ReadAllText(pathToSignFile).Split('\n');

            string hashSign = DecryptByBlocks(textPublicKey[1]);

            if (hash == hashSign) MessageBox.Show("Sign is valid.");
            else MessageBox.Show("Sign is not valid");
        }

        internal static string EncryptByBlocks(byte[] hash) 
        {
            byte[] arrayToEncrypt = new byte[5];
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < 12; i++)
            {
                Array.Copy(hash, 5*i, arrayToEncrypt, 0, 5);

                byte[] unsignedToEncrypt = new byte[6];

                Array.Copy(arrayToEncrypt, 0, unsignedToEncrypt, 1, 5);
                Array.Reverse(unsignedToEncrypt);

                BigInteger m = new BigInteger(unsignedToEncrypt);

                m = Encrypt(m);

                byte[] bytes = m.ToByteArray();

                result.Append(Convert.ToBase64String(m.ToByteArray()) + " ");
            }

            byte[] lastArrayToEncrypt = new byte[4];

            Array.Copy(hash, 60, lastArrayToEncrypt, 0, 4);

            byte[] lastUnsignedToEncrypt = new byte[5];

            Array.Copy(lastArrayToEncrypt, 0, lastUnsignedToEncrypt, 1, 4);
            Array.Reverse(lastUnsignedToEncrypt);

            BigInteger lm = new BigInteger(lastUnsignedToEncrypt);

            lm = Encrypt(lm);

            result.Append(Convert.ToBase64String(lm.ToByteArray()));

            return result.ToString();
        }

        internal static string DecryptByBlocks(string encryptBase64) 
        {
            string[] blocks = encryptBase64.Split(' ');
            List <byte> result = new List<byte>();

            foreach (string block in blocks) 
            {
                string blockWithoutSpace = block.Trim();
                byte[] bytesForDecrypt = Convert.FromBase64String(block);

                BigInteger d = new BigInteger(bytesForDecrypt);

                d = Decrypt(d);

                byte[] decryptBytes = d.ToByteArray();

                Array.Reverse(decryptBytes);

                result.AddRange(decryptBytes);
            }

            result.RemoveAll(x => x == 0);

            return Convert.ToBase64String(result.ToArray());
        }
    }
}
