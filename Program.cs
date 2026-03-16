using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace MusicQueueManager;

class Program
{
    static void Main()
    {
        MusicQueue queue = new MusicQueue();
        Player player = new Player(queue);
        List<Song> allSongs = CreateSongLibrary();  
        int value = 0;
        AllSongsOutput();
        bool running = true;
        while (running)
        {
            Console.WriteLine("Manipulate the queue:\r\n1. Add in queue\r\n2. Play\r\n3. Shuffle\r\n4. Forward\r\n5. Back\r\n6. Insert after certain song");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out value)) {
                Console.WriteLine("wrong input, try a number");
            }
            else
            {
                switch (value)
                {
                    case 1:
                        Console.WriteLine("enter the name of the song");
                           string? inp = Console.ReadLine();
                        foreach (Song s in allSongs)
                          
                        {
                            if (s.SongTitle.ToLower() == inp?.ToLower())
                            {
                                queue.AddSong(s);
                            }
                        }
                        PrintQueue(queue);
                        break;
                    case 2:
                        Song? playingSong = player.Play();
                        Console.WriteLine($"{playingSong?.SongTitle} is playing");
                        PrintQueue(queue);
                        break;
                    case 3:
                        Song? current = player.Play();
                        queue.Shuffle(current);
                        PrintQueue(queue);
                        break;
                    case 4:
                         playingSong = player.MoveForward();
                        Console.WriteLine($"{playingSong?.SongTitle} is chosen but is not playing");
                        PrintQueue(queue);
                        break;
                    case 5:
                         playingSong = player.MoveBack();

                        Console.WriteLine($"{playingSong?.SongTitle} is chosen but is not playing");
                        PrintQueue(queue);
                        break;
                    case 6:
                        Console.WriteLine("enter the name of the song you want to add");
                        string? inputnew = Console.ReadLine();
                        foreach (Song s in allSongs)

                        {
                            if (s.SongTitle.ToLower() == inputnew?.ToLower())
                            {
                                queue.InsertNext(s, player.CurrentNode);
                            }
                        }
                        PrintQueue(queue);
                        break;

                }
            }
        }
    }
    static void PrintQueue(MusicQueue queue)
    {
        List<Song> songs = queue.PrintAllTitles();
        foreach (Song s in songs)
        {
            Console.WriteLine(s.SongTitle + " - " + s.Artist);
        }
    }

    static List<Song> CreateSongLibrary()
    {

       return new List<Song>
    {
        new Song( "DarkSide", "Bring Me The Horizon", new TimeSpan(0,2,45), "Metalcore"),
        new Song( "Stan", "Eminem", new TimeSpan(0,6,44), "Hip Hop"),
        new Song( "Bohemian Rhapsody", "Queen", new TimeSpan(0,5,55), "Rock"),
        new Song( "Lose Yourself", "Eminem", new TimeSpan(0,5,26), "Hip Hop"),
        new Song( "Smells Like Teen Spirit", "Nirvana", new TimeSpan(0,5,1), "Grunge"),
    };

       }
    
    private static void AllSongsOutput()
    {
        List<Song> AllSongs = CreateSongLibrary();
        foreach (Song s in AllSongs)
        {
            Console.WriteLine(s.SongTitle + " - " + s.Artist);
        }
    }
}

    class Song
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string SongTitle { get; }
        public string Artist { get;}
        public TimeSpan Duration { get; }
        public string Genre { get; }

        public Song( string songTitle, string artist, TimeSpan duration, string genre)
        {
            SongTitle = songTitle;
            Artist = artist;
            Duration = duration;
            Genre = genre;
        }

    }

class Player
{

    private MusicQueue _queue;
    private LinkedListNode<Song>? _currentNode;
    public LinkedListNode<Song>? CurrentNode
    {
        get
        {
            if (_currentNode == null)
                _currentNode = _queue.First;
            return _currentNode;
        }
    }
    public Player(MusicQueue queue)
        {
        _queue = queue;
       
        
        }
    public Song? Play()
    {
        EnsureInitialised();
        if (_currentNode == null)
        {
            _currentNode = _queue.First;
        }
        if (_currentNode != null)
        {
            return _currentNode?.Value;
        }
        return null;
    }
    private void EnsureInitialised()
    {
        if (_currentNode == null)
            _currentNode = _queue.First;
    }
    public Song? MoveForward()

    {
        EnsureInitialised();
        if (_currentNode == null)
        {
            _currentNode = _queue.First;
        }
        if (_queue.Count > 0)
        {
            if (_currentNode == null || (_currentNode == _queue.Last))
            {
                _currentNode = _queue.First;
                return _currentNode?.Value;
            }
            else
            {
                _currentNode = _currentNode?.Next;
                return _currentNode?.Value;
            }
        }
        else
        {
            return null;
        }
    }
    public Song? MoveBack()
    {
        EnsureInitialised();
        if (_currentNode == null)
        {
            _currentNode = _queue.First;
        }
        if (_queue.Count > 0)
        {
            if (_currentNode == null || (_currentNode == _queue.First))
            {
                _currentNode = _queue.Last;
                return _currentNode?.Value;
            }
            else
            {
                _currentNode = _currentNode?.Previous;
                return _currentNode?.Value;
            }
        }
        else
        {
            return null;
        }
    }

}

class MusicQueue
{
    private LinkedList<Song> playlist = new LinkedList<Song>();
    private LinkedListNode<Song>? currentNode = null; 



    public void AddSong(Song song)
    {
        var node = playlist.AddLast(song);
        if (currentNode == null)
        {
            currentNode = node; 
        }
    }
    public void InsertNext(Song song, LinkedListNode<Song>? afterNode)
    {
        if (afterNode != null)
            playlist.AddAfter(afterNode, song);
    }
    public List<Song> PrintAllTitles()
    {
        LinkedListNode<Song>? current = playlist.First;
        List<Song> QueueToOutput = new List<Song>();
        while (current != null)
        {
           Song songAndArtist = current.Value;
            QueueToOutput.Add(songAndArtist);
            current = current.Next;
            
        }
        return QueueToOutput;
    }
    public void Shuffle(Song? currentSong)
    {
        if (playlist.Count <= 1)
        {
            return;
        }   
        LinkedListNode<Song>? playingNode = null;
        var node = playlist.First;
        while (node != null)
        {
            if (node.Value.Id == currentSong?.Id)
            {
                playingNode = node;
                break;
            }
            node = node.Next;
        }

        List<LinkedListNode<Song>> nodesToShuffle = new();
        LinkedListNode<Song>? Node = playlist.First;
        while (Node != null)
        {
            if (Node != playingNode) 
            {
                nodesToShuffle.Add(Node);
            }
            Node = Node.Next;
        }

        foreach (var n in nodesToShuffle)
        {
            playlist.Remove(n);
        }

        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(nodesToShuffle));
        foreach (var n in nodesToShuffle)
        {
            playlist.AddLast(n); 
        }
    }
    public LinkedListNode<Song>? First => playlist.First;
    public LinkedListNode<Song>? Last => playlist.Last;
    public int Count => playlist.Count;
}