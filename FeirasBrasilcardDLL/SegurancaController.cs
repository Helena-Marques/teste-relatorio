using System;
using System.Security.Cryptography;
using System.Text;

namespace FeirasBrasilcardDLL
{
    public class SegurancaApp
    {
        public string Chave = "129A8DC0BA705DE1BB316B6486C3DAB8";
        public string TextoEncrypt { get; set; }
        public string TextoDecrypt { get; set; }
        public string Usuariows { get; set; }
        public string Mensagem { get; set; }

        public SegurancaApp Encrypt(SegurancaApp security)
        {
            byte[] keyArray; 
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(security.TextoDecrypt);
            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            ICryptoTransform cTransform = tdes.CreateEncryptor();
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            try
            {
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(security.Chave));
                hashmd5.Clear();
                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;
                byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
                tdes.Clear();
                security.TextoEncrypt = Convert.ToBase64String(resultArray, 0, resultArray.Length);
            }
            catch (Exception e)
            {
                security.Mensagem = "22 - Não foi possivel verificar chave de autenticação.";
                return security;
            }

            return security;
        }

        public SegurancaApp Decrypt(SegurancaApp security)
        {
            try
            {
                TripleDESCryptoServiceProvider Des = new TripleDESCryptoServiceProvider();
                Des.Mode = CipherMode.ECB;
                
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                Des.Key = hashmd5.ComputeHash(Encoding.GetEncoding("ISO-8859-1").GetBytes(security.Chave));
                hashmd5.Clear();

                Des.Padding = PaddingMode.PKCS7;
                ICryptoTransform DESEncrypt = Des.CreateDecryptor();
                Byte[] buffer = Convert.FromBase64String(security.TextoEncrypt);
                security.TextoDecrypt = Encoding.GetEncoding("ISO-8859-1").GetString(DESEncrypt.TransformFinalBlock(buffer, 0, buffer.Length));
            }
            catch (Exception e)
            {
                security.Mensagem = "22 - Não foi possivel verificar chave de autenticação.";
                return security;
            }

            return security;
        }

        public static byte[] GetKey(string password)
        {
            string pwd = null;
            int i = Encoding.ASCII.GetByteCount(password);
            if ( i < 24)
            {
                pwd = password.PadRight(24, ' ');
            }
            else
            {
                pwd = password.Substring(0, 24);
            }

            return Encoding.ASCII.GetBytes(pwd);
        }

        public string CriptografiaMD5(string Valor)
        {
            string strResultado = "";
            byte[] bytMensagem = System.Text.Encoding.Default.GetBytes(Valor);
            // Cria o Hash MD5 hash
            System.Security.Cryptography.MD5CryptoServiceProvider oMD5Provider = new System.Security.Cryptography.MD5CryptoServiceProvider();
            // Gera o Hash Code
            byte[] bytHashCode = oMD5Provider.ComputeHash(bytMensagem);
            for (int iItem = 0; iItem < bytHashCode.Length; iItem++)
            {
                strResultado += (char)(bytHashCode[iItem]);
            }
            return strResultado;
        }

        public string GerarMD5(string valor)
        {
            // Cria uma nova intância do objeto que implementa o algoritmo para 
            // criptografia MD5
            MD5 md5Hasher = MD5.Create();

            // Criptografa o valor passado
            byte[] valorCriptografado = md5Hasher.ComputeHash(Encoding.Default.GetBytes(valor));

            // Cria um StringBuilder para passarmos os bytes gerados para ele
            StringBuilder strBuilder = new StringBuilder();

            // Converte cada byte em um valor hexadecimal e adiciona ao
            // string builder
            // and format each one as a hexadecimal string.
            for (int i = 0; i < valorCriptografado.Length; i++)
            {
                strBuilder.Append(valorCriptografado[i].ToString("x2"));
            }

            // retorna o valor criptografado como string
            return strBuilder.ToString();
        }

        public string EmbaralharStrings(string text)
        {

            text = text.Replace('a', 'j');
            text = text.Replace('b', 'x');
            text = text.Replace('c', 'i');
            text = text.Replace('d', 'v');
            text = text.Replace('e', 'a');
            text = text.Replace('f', 't');
            text = text.Replace('g', 'h');
            text = text.Replace('h', 'w');
            text = text.Replace('i', 'r');
            text = text.Replace('j', 'f');
            text = text.Replace('k', 'z');
            text = text.Replace('l', 'p');
            text = text.Replace('m', 'b');
            text = text.Replace('n', 'm');
            text = text.Replace('o', 'c');
            text = text.Replace('p', 'k');
            text = text.Replace('q', 'o');
            text = text.Replace('r', 'y');
            text = text.Replace('s', 's');
            text = text.Replace('t', 'd');
            text = text.Replace('u', 'l');
            text = text.Replace('v', 'n');
            text = text.Replace('x', 'e');
            text = text.Replace('y', 'u');
            text = text.Replace('z', 'q');
            text = text.Replace('w', 'g');

            text = text.Replace('A', 'J');
            text = text.Replace('B', 'X');
            text = text.Replace('C', 'I');
            text = text.Replace('D', 'V');
            text = text.Replace('E', 'A');
            text = text.Replace('F', 'T');
            text = text.Replace('G', 'H');
            text = text.Replace('H', 'W');
            text = text.Replace('I', 'R');
            text = text.Replace('J', 'F');
            text = text.Replace('K', 'Z');
            text = text.Replace('L', 'P');
            text = text.Replace('M', 'B');
            text = text.Replace('N', 'M');
            text = text.Replace('O', 'C');
            text = text.Replace('P', 'K');
            text = text.Replace('Q', 'O');
            text = text.Replace('R', 'Y');
            text = text.Replace('S', 'S');
            text = text.Replace('T', 'D');
            text = text.Replace('U', 'L');
            text = text.Replace('V', 'N');
            text = text.Replace('X', 'E');
            text = text.Replace('Y', 'U');
            text = text.Replace('Z', 'Q');
            text = text.Replace('W', 'G');

            text = text.Replace('0', '7');
            text = text.Replace('1', '2');
            text = text.Replace('2', '6');
            text = text.Replace('3', '8');
            text = text.Replace('4', '0');
            text = text.Replace('5', '9');
            text = text.Replace('6', '3');
            text = text.Replace('7', '1');
            text = text.Replace('8', '4');
            text = text.Replace('9', '5');


            return text;

        }

        public string DesembaralharStrings(string text)
        {

            text = text.Replace('j', 'a');
            text = text.Replace('x', 'b');
            text = text.Replace('i', 'c');
            text = text.Replace('v', 'd');
            text = text.Replace('a', 'e');
            text = text.Replace('t', 'f');
            text = text.Replace('h', 'g');
            text = text.Replace('w', 'h');
            text = text.Replace('r', 'i');
            text = text.Replace('f', 'j');
            text = text.Replace('z', 'k');
            text = text.Replace('p', 'l');
            text = text.Replace('b', 'm');
            text = text.Replace('m', 'n');
            text = text.Replace('c', 'o');
            text = text.Replace('k', 'p');
            text = text.Replace('o', 'q');
            text = text.Replace('y', 'r');
            text = text.Replace('s', 's');
            text = text.Replace('d', 't');
            text = text.Replace('l', 'u');
            text = text.Replace('n', 'v');
            text = text.Replace('e', 'x');
            text = text.Replace('u', 'y');
            text = text.Replace('q', 'z');
            text = text.Replace('g', 'w');

            text = text.Replace('J', 'A');
            text = text.Replace('X', 'B');
            text = text.Replace('I', 'C');
            text = text.Replace('V', 'D');
            text = text.Replace('A', 'E');
            text = text.Replace('T', 'F');
            text = text.Replace('H', 'G');
            text = text.Replace('W', 'H');
            text = text.Replace('R', 'I');
            text = text.Replace('F', 'J');
            text = text.Replace('Z', 'K');
            text = text.Replace('P', 'L');
            text = text.Replace('B', 'M');
            text = text.Replace('M', 'N');
            text = text.Replace('C', 'O');
            text = text.Replace('K', 'P');
            text = text.Replace('O', 'Q');
            text = text.Replace('Y', 'R');
            text = text.Replace('S', 'S');
            text = text.Replace('D', 'T');
            text = text.Replace('L', 'U');
            text = text.Replace('N', 'V');
            text = text.Replace('E', 'X');
            text = text.Replace('U', 'Y');
            text = text.Replace('Q', 'Z');
            text = text.Replace('G', 'W');

            text = text.Replace('7', '0');
            text = text.Replace('2', '1');
            text = text.Replace('6', '2');
            text = text.Replace('8', '3');
            text = text.Replace('0', '4');
            text = text.Replace('9', '5');
            text = text.Replace('3', '6');
            text = text.Replace('1', '7');
            text = text.Replace('4', '8');
            text = text.Replace('5', '9');

            return text;
        }
    }
}
