using System;
using System.Collections.Generic;
using System.Text;

namespace LAB09
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Folder folder1 = new Folder("1234");
            Folder folder2 = new Folder("admin");

            TextDocument doc1 = new TextDocument("Отчет", ".docx", 1.5, new DateTime(2025, 3, 10), "Текст годового отчета по практике.", "Чаровская А.", 12);
            Photo photo1 = new Photo("Море", ".jpg", 4.2, new DateTime(2024, 7, 21), "Фотография заката на море.", 1920, 1080, "pic1");
            Video video1 = new Video("Лекция", ".mp4", 120.5, new DateTime(2025, 1, 15), "Видеозапись лекции по C#.", 3600, "1920x1080", "vid1");
            Audio audio1 = new Audio("Подкаст", ".mp3", 15.0, new DateTime(2024, 11, 5), "Аудиозапись выпуска про ООП.", 900, 320);
            Video video2 = new Video("Трейлер", ".avi", 45.8, new DateTime(2025, 2, 1), "Короткий видеоролик проекта.", 120, "1280x720", "vid2");

            Console.WriteLine("=== Добавление файлов в папку 1 ===");
            folder1.AddToFolder(doc1);
            folder1.AddToFolder(photo1);
            folder1.AddToFolder(video1);
            folder1.AddToFolder(audio1);
            folder1.AddToFolder(video2);

            Console.WriteLine("\n=== Попытка добавить дубликат ===");
            folder1.AddToFolder(doc1);

            TextDocument doc2 = new TextDocument("Заметки", ".txt", 0.3, new DateTime(2025, 4, 2), "Список задач на неделю.", "Чаровская А.", 2);
            Photo photo2 = new Photo("Горы", ".png", 6.1, new DateTime(2024, 8, 12), "Горный пейзаж.", 2560, 1440, "pic2");
            Video video3 = new Video("Защита", ".mp4", 85.0, new DateTime(2025, 5, 20), "Видео демонстрации работы.", 600, "1920x1080", "vid3");
            Audio audio2 = new Audio("Мелодия", ".wav", 28.4, new DateTime(2024, 9, 30), "Инструментальная музыка.", 210, 1411);
            TextDocument doc3 = new TextDocument("Реферат", ".pdf", 3.2, new DateTime(2025, 2, 18), "Теория по интерфейсам в C#.", "Чаровская А.", 18);

            Console.WriteLine("\n=== Добавление файлов в папку 2 ===");
            folder2.AddToFolder(doc2);
            folder2.AddToFolder(photo2);
            folder2.AddToFolder(video3);
            folder2.AddToFolder(audio2);
            folder2.AddToFolder(doc3);

            Console.WriteLine("\n=== Открытие файлов (без пароля и с паролем) ===");
            doc1.Open();
            audio1.Open();
            photo1.Open();
            video1.Open();

            Console.WriteLine("\n=== Открытие папки 1 ===");
            folder1.OpenFolder();

            Console.WriteLine("\n=== Открытие папки 2 ===");
            folder2.OpenFolder();

            Console.WriteLine("\n=== Удаление файла из папки 1 ===");
            folder1.DeleteFromFolder(audio1);
            Console.WriteLine($"Общий вес папки 1: {folder1.CalculateTotalCapacity():F2} МБ");
            Console.WriteLine($"Общий вес папки 2: {folder2.CalculateTotalCapacity():F2} МБ");

            Console.WriteLine("\n=== Список всех видео в папке 1 ===");
            List<File> videos = folder1.getAllVideos();
            foreach (File v in videos)
            {
                Console.WriteLine("  " + v.ToString());
            }

            Console.WriteLine("\n=== Сравнение папок по весу (== и !=) ===");
            Console.WriteLine($"folder1 == folder2: {folder1 == folder2}");
            Console.WriteLine($"folder1 != folder2: {folder1 != folder2}");
        }
    }
}
