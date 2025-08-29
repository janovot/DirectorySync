using System.Runtime.InteropServices;

namespace DirectorySync
{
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
