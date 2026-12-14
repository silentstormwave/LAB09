using System;
using System.Collections.Generic;
using System.Linq;

namespace LAB09
{
    public class Folder : IEncrypted
    {
        public string Password { get; set; }
        public List<File> files;

        public Folder(string password)
        {
            Password = password;
            files = new List<File>();
        }

        public void AddToFolder(File f)
        {
            if (files.Any(x => x == f || (x.Name == f.Name && x.Extension == f.Extension)))
            {
                Console.WriteLine($"Ошибка: файл {f.Name}{f.Extension} уже есть в папке.");
                return;
            }
            files.Add(f);
            Console.WriteLine($"Файл {f.Name}{f.Extension} добавлен в папку.");
        }

        public void DeleteFromFolder(File f)
        {
            if (files.Remove(f))
            {
                Console.WriteLine($"Файл {f.Name}{f.Extension} удален из папки.");
            }
            else
            {
                Console.WriteLine($"Файл {f.Name}{f.Extension} не найден в папке.");
            }
        }

        public double CalculateTotalCapacity()
        {
            double total = 0;
            foreach (File f in files)
            {
                total += f.SizeMB;
            }
            return total;
        }

        public List<File> getAllVideos()
        {
            List<File> videos = new List<File>();
            foreach (File f in files)
            {
                if (f is Video)
                {
                    videos.Add(f);
                }
            }
            return videos;
        }

        public void OpenFolder()
        {
            Console.Write("Введите пароль для открытия папки: ");
            string? input = Console.ReadLine();
            if (input != Password)
            {
                Console.WriteLine("Неверный пароль! Невозможно открыть папку.");
                return;
            }

            Console.WriteLine("Содержимое папки (отсортировано по дате создания):");
            List<File> sorted = files.OrderBy(f => f.CreatedDate).ToList();
            foreach (File f in sorted)
            {
                Console.WriteLine("  " + f.ToString());
            }
        }

        public static bool operator ==(Folder? f1, Folder? f2)
        {
            if (ReferenceEquals(f1, f2)) return true;
            if (f1 is null || f2 is null) return false;
            return Math.Abs(f1.CalculateTotalCapacity() - f2.CalculateTotalCapacity()) < 0.0001;
        }

        public static bool operator !=(Folder? f1, Folder? f2)
        {
            return !(f1 == f2);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Folder other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return CalculateTotalCapacity().GetHashCode();
        }
    }
}
