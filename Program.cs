using System.Runtime.InteropServices;

namespace DirectorySync
{
    struct ArgumentPack
    {
        public string SourceDirectoryPath { get;  init; }
        public string ReplicaDirectoryPath { get; init; }
        public int TimeInterval { get; init; }
        public string LogFilePath { get; init; }
    }
    internal class BasicArgumentParser
    {
        public ArgumentPack Parse(string[] args)
        {
            throw new NotImplementedException();
        }
        static void ParseSourceDirectoryPath(string arg)
        {
            throw new NotImplementedException();
        }
        static string ParseReplicaDirectoryPath(string arg)
        {
            throw new NotImplementedException();
        }
        static uint ParseTimeInterval(string arg)
        {
            throw new NotImplementedException();
        }
        static string ParseFilePath(string arg)
        {
            throw new NotImplementedException();
        }
    }
    class DirectorySynchronizer
    {
        string _sourceDirectoryPath;
        string _replicaDirectoryPath;
        public void Synchronize()
        {
            throw new NotImplementedException();
        }
    }
    internal class Program
    {
        static async void Main(string[] args)
        {
            var parser = new BasicArgumentParser();
            ArgumentPack parsedArgs = parser.Parse(args);
            var synchronizer = new DirectorySynchronizer();
            for(; ; )
            {
                synchronizer.Synchronize();
                await Task.Delay(parsedArgs.TimeInterval);
            }
        }
    }
}
