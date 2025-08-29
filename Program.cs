using System.Runtime.InteropServices;

namespace DirectorySync
{
    
    internal class Program
    {
        static async Task Main(string[] args)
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
