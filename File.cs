using System;

namespace LAB09
{
    public class File
    {
        public string Name { get; set; }
        public string Extension { get; set; }
        public double SizeMB { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Content { get; set; }

        public File(string name, string extension, double sizeMB, DateTime createdDate, string content)
        {
            Name = name;
            Extension = extension;
            SizeMB = sizeMB;
            CreatedDate = createdDate;
            Content = content;
        }

        public virtual void Open()
        {
            Console.WriteLine($"Открытие файла {Name}{Extension}:");
            Console.WriteLine(Content);
        }

        public override string ToString()
        {
            return $"{Name}{Extension} | {SizeMB} МБ | Создан: {CreatedDate:dd.MM.yyyy}";
        }
    }
}
