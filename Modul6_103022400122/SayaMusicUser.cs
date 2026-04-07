using System;
using System.Collections.Generic;

namespace Modul6_103022400122
{
    internal class SayaMusicUser
    {
        private int id;
        public string username { get; private set; }
        private List<SayaMusicTrack> playlist;
        public SayaMusicUser(string name)
        {
            this.username = name;
            Random random = new Random();
            this.id = random.Next(10000, 100000);
            this.playlist = new List<SayaMusicTrack>();
        }
        public int GetTotalPlayCount()
        {
            return this.id;
        }
        public void AddTrackToPlaylist(SayaMusicTrack track)
        {
            this.playlist.Add(track);
        }
        public void PrintUserInfo()
        {
            Console.WriteLine("ID: " + this.id);
            Console.WriteLine("Name: " + this.username);
            Console.WriteLine("Playlist:");
            foreach (SayaMusicTrack track in playlist)
            {
                Console.WriteLine("- " + track.title);
            }
        }
    }
}
