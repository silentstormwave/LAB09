using System;

namespace LAB09
{
    public class Photo : File, IEncrypted
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Password { get; set; }

        public Photo(string name, string extension, double sizeMB, DateTime createdDate, string content, int width, int height, string password)
            : base(name, extension, sizeMB, createdDate, content)
        {
            Width = width;
            Height = height;
            Password = password;
        }

        public override void Open()
        {
            Console.Write($"Введите пароль для открытия фото {Name}{Extension}: ");
            string? input = Console.ReadLine();
            if (input == Password)
            {
                Console.WriteLine($"[Фото] {Name}{Extension} ({Width}x{Height} px):");
                Console.WriteLine(Content);
            }
            else
            {
                Console.WriteLine("Неверный пароль! Доступ к фото запрещен.");
            }
        }

        public override string ToString()
        {
            return $"[Photo] {base.ToString()} | {Width}x{Height} px (Защищено паролем)";
        }
    }
}
