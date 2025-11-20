using Dz_Tumakov.Interfaces;

namespace Dz_Tumakov.Classes
{
    public class ACipher : ICipher
    {
        private bool IsRussianLetter(char c)
        {
            return (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я');
        }
        private string Shift(string input, int shift)
        {
            char[] result = new char[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (char.IsLetter(c))
                {
                    char baseChar;
                    int alphabetSize = 26;

                    if (IsRussianLetter(c))
                    {
                        if (char.IsUpper(c))
                            baseChar = 'А';
                        else
                            baseChar = 'а';
                        alphabetSize = 32; // Русский алфавит
                    }
                    else
                    {
                        baseChar = char.IsUpper(c) ? 'A' : 'a';
                    }

                    int offset = c - baseChar;
                    offset = (offset + shift + alphabetSize) % alphabetSize;
                    result[i] = (char)(baseChar + offset);
                }
                else
                {
                    result[i] = c;
                }
            }
            return new string(result);
        }

        public string Encode(string input)
        {
            return Shift(input, 1);
        }

        public string Decode(string input)
        {
            return Shift(input, -1);
        }

        
    }

}
