using System;
using System.IO;

namespace DeStrazh
{
    class Program
    {
        static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("DeStrazh v0.3\r\n");
                Console.WriteLine("Не указано откуда брать исходный и куда помещать раскодированный файл!\r\n");
                Console.WriteLine(@"Пример использования программы:");
                Console.WriteLine(@"destrazh.exe C:\strazh\inputfile.mp4 D:\arhiv\outputfile.mp4");
                Console.WriteLine(@"Где C:\strazh\inputfile.mp4 - путь и имя закодированного файла с ПВР, а D:\arhiv\outputfile.mp4 - имя и путь сохраняемого раскодированного файла");
                return 1;
            }
            string pathSource = args[0], pathNew = args[1];
            Console.WriteLine($"\r\nДекодирую файл {pathSource} в файл {pathNew}");

            try
            {
                byte[] bytes = File.ReadAllBytes(pathSource);
                bool encoded = bytes.Length >= 4 &&
                    bytes[0] == 0x31 && bytes[1] == 0x32 && bytes[2] == 0x33 && bytes[3] == 0x28;
                if (!encoded)
                {
                    Console.WriteLine("Файл уже декодирован или это не файл с ПВР!");
                    return 1;
                }

                byte[] key = { 0x31, 0x32, 0x33, 0x34, 0x35, 0x36 };
                int header = Math.Min(0x400, bytes.Length);
                for (int i = 0; i < header; i++)
                    bytes[i] ^= key[i % 6];

                File.WriteAllBytes(pathNew, bytes);
                File.SetCreationTime(pathNew, File.GetCreationTime(pathSource));
                File.SetLastWriteTime(pathNew, File.GetLastWriteTime(pathSource));
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Исходный файл не найден. Проверь путь и попробуй заново!");
                return 1;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папка назначения не существует. Создайте её и попробуйте заново!");
                return 1;
            }
        }
    }
}
