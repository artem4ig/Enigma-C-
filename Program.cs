using System;

namespace enigma
{
    

    class Enigma
    {
        static void Main()
        {
            System.Console.WriteLine("----------------------------------------------------------\nЕнигма активирована\n----------------------------------------------------------");
            System.Console.WriteLine("Розробник: artem4ig \n GitHub: https://github.com/artem4ig \n ");
            System.Console.WriteLine("Трохи про себе: Для вивчення C# я створив цей проєкт.");
            System.Console.WriteLine("Iнструкція по використанню:\n1. Виберіть, чи хочете ви зашифрувати або розшифрувати повідомлення.\n2. Введіть мову (ru/en) для вибору алфавіту.\n3. Введіть числовий ключ шифрування (наприклад, 143).\n4. Введіть повідомлення для обробки.\n----------------------------------------------------------");
            
            Enigma enigma = new Enigma();
            enigma.enigmaMethod();
        }
        
        
        public void enigmaMethod()
        {
            
            System.Console.WriteLine("1 - Зашифровать\n2 - Расшифровать\n ----------------------------------------------------------\n");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        System.Console.WriteLine("Шифрование выбрано");
                        Encrypt();
                        break;
                    case 2:
                        System.Console.WriteLine("Расшифровка выбрана");
                        Decrypt();
                        break;
                    default:
                        System.Console.WriteLine("Неверный выбор");
                        break;
                }
        }

        public void Encrypt()
        {
                System.Console.WriteLine("ru/en?");
                string input = Console.ReadLine();

                System.Console.WriteLine("Введите ключ шифрования например 143:");
                int key = Convert.ToInt32(Console.ReadLine());
                System.Console.WriteLine("Введите сообщение для шифрования:");
                string message = Console.ReadLine();

                const string en_alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                const string ru_alphabet = "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

                
                string alphabet = input == "en" ? en_alphabet : ru_alphabet;
                int alphabetLength = alphabet.Length;

                int shift = GetKeyShift(key, alphabetLength);

                System.Console.WriteLine("Зашифрованное сообщение:");

                foreach (char c in message.ToUpper())
                {
                    int index = alphabet.IndexOf(c);
                    if (index != -1)
                    {
                        int newIndex = (index + shift) % alphabetLength;
                        System.Console.Write(alphabet[newIndex]);
                    }
                    else
                    {
                        System.Console.Write(c);
                    }
                }

                System.Console.WriteLine();
        }

        public int GetKeyShift(int key, int alphabetLength)
        {
            int sum = 0;
            int temp = key;

            while (temp > 0)
            {
                sum += temp % 10;
                temp /= 10;
            }   

            return sum % alphabetLength;
        }

        
        public void Decrypt()
        {
            System.Console.WriteLine("en/ru?");
            string input = Console.ReadLine();

            System.Console.WriteLine("Введите ключ шифрования например 143:");
            int key = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Введите сообщение для расшифровки:");
            string message = Console.ReadLine();

            const string en_alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string ru_alphabet = "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

            string alphabet = input == "en" ? en_alphabet : ru_alphabet;
            int alphabetLength = alphabet.Length;
            int shift = GetKeyShift(key, alphabetLength);
            System.Console.WriteLine("Расшифрованное сообщение:");
            foreach (char c in message.ToUpper())
            {
                int index = alphabet.IndexOf(c);
                if (index != -1)
                {
                    int newIndex = (index - shift + alphabetLength) % alphabetLength;
                    System.Console.Write(alphabet[newIndex]);
                }
                else
                {
                    System.Console.Write(c);
                }
            }
            System.Console.WriteLine();
        }

        
    }
}