using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirectorySync
{
    struct ArgumentPack
    {
        public string SourceDirectoryPath { get; init; }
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
}
