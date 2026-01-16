using System;
using System.Text;

namespace Caesar_Cipher
{
    internal class Program
    {
        class CaesarCipher
        {

            private static string ApplyShift(string text, int shift)
            {
                StringBuilder result = new StringBuilder();

                foreach (char ch in text)
                {
                    if (ch >= 'A' && ch <= 'Z') 
                    {
                        char letter = (char)(ch + shift);

                        if (letter > 'Z')
                            letter = (char)(letter - 26);
                        else if (letter < 'A')
                            letter = (char)(letter + 26);

                        result.Append(letter);
                    }
                    else if (ch >= 'a' && ch <= 'z') 
                    {
                        char letter = (char)(ch + shift);

                        if (letter > 'z')
                            letter = (char)(letter - 26);
                        else if (letter < 'a')
                            letter = (char)(letter + 26);

                        result.Append(letter);
                    }
                    else
                    {
                        result.Append(ch);
                    }
                }

                return result.ToString();
            }


            public static string Encrypt(string text)
            {
                return ApplyShift(text, 3);
            }


            public static string Decrypt(string text)
            {
                return ApplyShift(text, -3);
            }


            public static void Cryptanalysis(string cipherText)
            {
                for (int key = 1; key <= 25; key++)
                {
                    string attempt = ApplyShift(cipherText, -key);
                    Console.WriteLine($"Key {key}: {attempt}");
                }
            }
        }

        static void Main()
        {
            Console.Write("Text: ");
            string inputText = Console.ReadLine();


            string encryptedText = CaesarCipher.Encrypt(inputText);
            Console.WriteLine("\nEncrypted (+3): " + encryptedText);


            string decryptedText = CaesarCipher.Decrypt(encryptedText);
            Console.WriteLine("\nDecrypted (-3): " + decryptedText);


            Console.WriteLine("\nCryptanalysis:");
            CaesarCipher.Cryptanalysis(encryptedText);
        }
    }
}
