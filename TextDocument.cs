using System;

namespace LAB09
{
    public class TextDocument : File
    {
        public string Author { get; set; }
        public int Pages { get; set; }

        public TextDocument(string name, string extension, double sizeMB, DateTime createdDate, string content, string author, int pages)
            : base(name, extension, sizeMB, createdDate, content)
        {
            Author = author;
            Pages = pages;
        }

        public override void Open()
        {
            Console.WriteLine($"[Текстовый документ] {Name}{Extension} (Автор: {Author}, стр.: {Pages}):");
            Console.WriteLine(Content);
        }

        public override string ToString()
        {
            return $"[Text] {base.ToString()} | Автор: {Author}, Страниц: {Pages}";
        }
    }
}
