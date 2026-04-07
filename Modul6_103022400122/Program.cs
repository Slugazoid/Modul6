using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul6_103022400122
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SayaMusicTrack track1 = new SayaMusicTrack("Kasih aba-aba");
            SayaMusicTrack track2 = new SayaMusicTrack("Golden Hour");
            SayaMusicTrack track3 = new SayaMusicTrack("Sound Horeg");
            SayaMusicTrack track4 = new SayaMusicTrack("The Last of Us");
            SayaMusicTrack track5 = new SayaMusicTrack("Tabola Bale");
            SayaMusicTrack track6 = new SayaMusicTrack("Risk it All");
            SayaMusicTrack track7 = new SayaMusicTrack("Million Dreams");
            SayaMusicTrack track8 = new SayaMusicTrack("This is Me");
            SayaMusicTrack track9 = new SayaMusicTrack("Bubblegum");
            SayaMusicTrack track10 = new SayaMusicTrack("Supernatural");
            SayaMusicUser user1 = new SayaMusicUser("Albob");

            Console.WriteLine("Informasi awal: ");
            track1.PrintTrackInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Memutar lagu 45 kali");
            track1.IncreasePlayCount(45);
            Console.WriteLine(" ");

            Console.WriteLine("Informasi setelah ditambah play count: ");
            track1.PrintTrackInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track1);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track2);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track3);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track4);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track5);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track6);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track7);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track8);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track9);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Menambahkan track ke playlist user");
            user1.AddTrackToPlaylist(track10);
            Console.WriteLine("Informasi setelah menambahkan track ke playlist user: ");
            user1.PrintUserInfo();

            Console.WriteLine(" ");
            Console.WriteLine("Informasi awal: ");
            track1.PrintTrackInfo();
            Console.WriteLine("Menambahkan 25.000.000 views secara berulang kali hingga melebihi batas");
            for(int i = 0; i < 200; i++)
            {
                track1.IncreasePlayCount(25000000);
            }
            Console.WriteLine(" ");
            Console.WriteLine("Informasi setelah ditambah play count: ");
            track1.PrintTrackInfo();
        }
    }
}
