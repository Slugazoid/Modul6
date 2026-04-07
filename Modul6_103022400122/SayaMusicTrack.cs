using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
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
            Debug.Assert(title != null, "Title track tidak boleh kosong");
            Debug.Assert(title.Length <= 200, "Title track memiliki panjang maksimal 200 karakter");
            this.title = title;
            Random random = new Random();
            this.id = random.Next(10000, 100000);
            this.playCount = 0;
        }
        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 25000000, "Penambahan playCount maksimal 25.000.000");
            try
            {
                int tempPlayCount = checked(this.playCount + count);
                checked
                {
                    tempPlayCount = this.playCount + count;
                }
            }catch (OverflowException)
            {
                Console.WriteLine("Error: Penambahan playCount melebihi batas maksimal");
                return;
            }catch (Exception ex)
            {
                Console.WriteLine("Error: kesalaha tidak terduga" + ex.Message);
                return;
            }
            //int currentPlayCount = this.playCount;
            //this.playCount += count;
        }
        public void PrintTrackInfo()
        {
            Console.WriteLine("ID: " + this.id);
            Console.WriteLine("Title: " + this.title);
            Console.WriteLine("Play Count: " + this.playCount + " kali");
        }
    }
}
