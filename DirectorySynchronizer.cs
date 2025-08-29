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
        public DirectorySynchronizer(string sourceDirPath, string replicaDirPath)
        {
            if (sourceDirPath == replicaDirPath)
            {
                // TODO: report some suitable error here
                throw new NotImplementedException("error handling when source and replication has the same path is not implemented");
            }
            _sourceDirectoryPath = sourceDirPath;
            _replicaDirectoryPath = replicaDirPath;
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
            using var md5 = MD5.Create();
            // TODO: the file does not have to exist!
            using var file0 = File.OpenRead(path0);
            using var file1 = File.OpenRead(path1);
            var hash0 = md5.ComputeHashAsync(file0);
            var hash1 = md5.ComputeHashAsync(file1);
            await hash0;
            await hash1;
            if (hash0 != hash1)
            {
                return false;
            }
            // NOTE: does not necessary mean that the contents of the files are same, but the probability
            // is extremely very close to 1.
            return true;
        }
    }
}
