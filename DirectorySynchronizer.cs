using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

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

        private void SynchronizeDirectory(string relativePath)
        {
            throw new NotImplementedException();
        }

        private async Task SynchronizeFiles(string relativeSourceDirPath)
        {
            throw new NotImplementedException();
        }

        private async Task<bool> AreFileContentsEqualAsync(string path0, string path1)
        {
            throw new NotImplementedException();   
        }
    }
}
