using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul6_103022400122
{
    internal class SayaMusicTrack
    {
        private int id;
        public string title;
        private int playCount;
        public SayaMusicTrack(string title)
        {
            this.title = title;
            Random random = new Random();
            this.id = random.Next(10000, 100000);
            this.playCount = 0;
        }
        public void IncreasePlayCount(int count)
        {
            int currentPlayCount = this.playCount;
            this.playCount += count;
        }
        public void PrintTrackInfo()
        {
            Console.WriteLine("ID: " + this.id);
            Console.WriteLine("Title: " + this.title);
            Console.WriteLine("Play Count: " + this.playCount + " kali");
        }
    }
}
