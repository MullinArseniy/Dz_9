using Dz_Tumakov.Interfaces;

namespace Dz_Tumakov.Classes
{
    public class BCipher : ICipher
    {
        private const string RussianLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string RussianUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        private const string LatinLower = "abcdefghijklmnopqrstuvwxyz";
        private const string LatinUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private string ReverseLetters(string input)
        {
            char[] result = new char[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (RussianUpper.Contains(c))
                {
                    int index = RussianUpper.IndexOf(c);
                    result[i] = RussianUpper[RussianUpper.Length - 1 - index];
                }
                else if (RussianLower.Contains(c))
                {
                    int index = RussianLower.IndexOf(c);
                    result[i] = RussianLower[RussianLower.Length - 1 - index];
                }
                else if (LatinUpper.Contains(c))
                {
                    int index = LatinUpper.IndexOf(c);
                    result[i] = LatinUpper[LatinUpper.Length - 1 - index];
                }
                else if (LatinLower.Contains(c))
                {
                    int index = LatinLower.IndexOf(c);
                    result[i] = LatinLower[LatinLower.Length - 1 - index];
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
            return ReverseLetters(input);
        }

        public string Decode(string input)
        {
            return ReverseLetters(input);
        }
    }
}
