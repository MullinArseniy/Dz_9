using Dz_Tumakov.Classes;
using Dz_Tumakov.Interfaces;

class Program
{
    static void Main()
    {
        //1
        {
            Console.WriteLine("\tЗАДАНИЕ 1:\n");
            ICipher cipherA = new ACipher();
            ICipher cipherB = new BCipher();

            string originalText = "АБВГД, ABCDE";
            Console.WriteLine("Оригинал: " + originalText);

            string encryptedA = cipherA.Encode(originalText);
            Console.WriteLine("ACipher шифрование: " + encryptedA);
            Console.WriteLine("ACipher дешифрование: " + cipherA.Decode(encryptedA));

            string encryptedB = cipherB.Encode(originalText);
            Console.WriteLine("BCipher шифрование: " + encryptedB);
            Console.WriteLine("BCipher дешифрование: " + cipherB.Decode(encryptedB));
        }

        
        //2
        {
            Console.WriteLine("\n\tЗАДАНИЕ 2:\n");
            Point p = new Point("Красный", true, 10, 20);
            Circle c = new Circle("Синий", true, 5, 5, 7.5);
            Rectangle r = new Rectangle("Зеленый", false, 0, 0, 10, 20);

            p.Display();
            Console.WriteLine();

            c.Display();
            c.MoveHorizontal(3);
            c.MoveVertical(4);
            c.ChangeColor("Желтый");
            Console.WriteLine("\nПосле перемещения и смены цвета:");
            c.Display();
            Console.WriteLine();

            r.Display();
            r.SetVisibility(true);
            r.MoveVertical(10);
            Console.WriteLine("\nПосле изменения видимости и перемещения:");
            r.Display();
        }
    }
}