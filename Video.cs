using System;

namespace LAB09
{
    public class Video : File, IEncrypted
    {
        public int DurationSec { get; set; }
        public string Resolution { get; set; }
        public string Password { get; set; }

        public Video(string name, string extension, double sizeMB, DateTime createdDate, string content, int durationSec, string resolution, string password)
            : base(name, extension, sizeMB, createdDate, content)
        {
            DurationSec = durationSec;
            Resolution = resolution;
            Password = password;
        }

        public override void Open()
        {
            Console.Write($"Введите пароль для открытия видео {Name}{Extension}: ");
            string? input = Console.ReadLine();
            if (input == Password)
            {
                Console.WriteLine($"[Видео] {Name}{Extension} ({Resolution}, {DurationSec} сек):");
                Console.WriteLine(Content);
            }
            else
            {
                Console.WriteLine("Неверный пароль! Доступ к видео запрещен.");
            }
        }

        public override string ToString()
        {
            return $"[Video] {base.ToString()} | {Resolution}, {DurationSec} сек (Защищено паролем)";
        }
    }
}
