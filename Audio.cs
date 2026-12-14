using System;

namespace LAB09
{
    public class Audio : File
    {
        public int DurationSec { get; set; }
        public int Bitrate { get; set; }

        public Audio(string name, string extension, double sizeMB, DateTime createdDate, string content, int durationSec, int bitrate)
            : base(name, extension, sizeMB, createdDate, content)
        {
            DurationSec = durationSec;
            Bitrate = bitrate;
        }

        public override void Open()
        {
            Console.WriteLine($"[Аудио] {Name}{Extension} ({DurationSec} сек, {Bitrate} кбит/с):");
            Console.WriteLine(Content);
        }

        public override string ToString()
        {
            return $"[Audio] {base.ToString()} | {DurationSec} сек, {Bitrate} кбит/с";
        }
    }
}
