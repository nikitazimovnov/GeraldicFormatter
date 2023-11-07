using System;
using System.IO;
using System.Text;
using Processing;

namespace GeraldicFormatter
{
    class Program
    {
        const string path = "/Users/macbook/Projects/GeraldicFormatter/GeraldicFormatter/geraldic-signs.csv";

        static void Main(string[] args)
        {
            Console.InputEncoding = Console.OutputEncoding = Encoding.UTF8;

        }

        static void ShowMenu()
        {
            string choose = "default";

            while (!"123456".Contains(choose))
            {
                Console.WriteLine("Выберите пункт.");
                Console.WriteLine("Произвести выборку по предложенным значениям: ");
                Console.WriteLine("1. Type.");
                Console.WriteLine("2. Registration date.");
                Console.WriteLine("3. CertificateHolderName и RegistrationDate.");
                Console.WriteLine("Отсортировать по предложенным критериям.");
                Console.WriteLine("4. RegistrstionNumber в порядке возрастания номера.");
                Console.WriteLine("5. RegistrstionNumber в порядке убывания номера.");
                Console.WriteLine("6. Выход из программы.");
                Console.WriteLine();
                Console.Write("Введите цифру вашего выбора: ");
                choose = Console.ReadLine();
                Console.WriteLine();
                switch (choose)
                {
                    case "1":
                        break;
                    case "2":
                        break;
                    case "3":
                        break;
                    case "4":
                        break;
                    case "5":
                        break;
                    case "6":
                        break;
                    default:
                        Console.WriteLine("Такого варианта нет, попробуйте еще раз.");
                        break;
                }
            }
        }
    }
}
