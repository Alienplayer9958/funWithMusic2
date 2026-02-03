using System;

namespace funWithMusic
{
    class Program
    {
        enum Genre
        {
            Rock,
            RnB,
            Pop,
            Punk,
            Other
        }

        struct Music
        {
            private string _Title;
            private string _Artist;
            private string _Album;
            private double _Length;
            private Genre? _Genre;

            public Music(string title, string artist, string album, double length, Genre genre)
            {
                _Title = title;
                _Artist = artist;
                _Album = album;
                _Length = length;
                _Genre = genre;
            }

            public void setTitle(string title)
            {
                _Title = title;
            }

            public void setLength(double length)
            {
                _Length = length;
            }

            public string Display()
            {
                return $"Title: {_Title}\nArtist: {_Artist}\nAlbum: {_Album}\nLength: {_Length}\nGenre: {_Genre}";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter a song title:");
            string tempTitle = Console.ReadLine();

            Console.WriteLine("Enter the artist:");
            string tempArtist = Console.ReadLine();

            Console.WriteLine("Enter the album:");
            string tempAlbum = Console.ReadLine();

            Console.WriteLine("Enter the song length in minutes:");
            double tempLength = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter genre: (0 = Rock, 1 = RnB, 2 = Pop, 3 = Punk, 4 = Other)");
            Genre tempGenre = Genre.Rock;
            int g = int.Parse(Console.ReadLine());
            tempGenre = (Genre)g;

            Music song = new Music(tempTitle, tempArtist, tempAlbum, tempLength, tempGenre);

            Music moreMusic = song;

            moreMusic.setTitle("New Song Title");
            moreMusic.setLength(5.0);

            Console.WriteLine("\nHere's song #2:");
            Console.WriteLine($"{moreMusic.Display()}");

            Console.WriteLine("\nHere's song #1:");
            Console.WriteLine($"{song.Display()}");
        }
    }
}