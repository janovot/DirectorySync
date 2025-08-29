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
        public struct SyncFilePair(string sourceFileFullPath, string replicaFileFullPath)
        {
            public string SourceFileFullPath { get; } = sourceFileFullPath;
            public string ReplicaFileFullPath { get; } = replicaFileFullPath;
        }
        string _sourceRootDir;
        string _replicaRootDir;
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
            _sourceRootDir = sourceDirPath;
            _replicaRootDir = replicaDirPath;
        }

        private void SynchronizeDirectory(string relativePath)
        {
            throw new NotImplementedException();
        }
        private IEnumerable<string> GetRelativePaths(string relativeTo, IEnumerable<string> paths)
        {
            return from path in paths select Path.GetRelativePath(relativeTo, path);
        }
        private IEnumerable<string> GetFilesRelativePaths(string relativeTo, string dirPath)
        {
            return GetRelativePaths(relativeTo, Directory.GetFiles(dirPath));
        }
        private void UpdateFileReplica(SyncFilePair p)
        {
            File.Copy(p.SourceFileFullPath, p.ReplicaFileFullPath, true);
        }
        private void CreateFileReplica(SyncFilePair p)
        {
            File.Copy(p.SourceFileFullPath, p.ReplicaFileFullPath, false);
        }
        private void DeleteRedundantFileReplicas(IEnumerable<string> replicasRelativePaths)
        {
            foreach (string path in replicasRelativePaths)
            {
                try
                {
                    File.Delete(Path.Join(_replicaRootDir, path));
                }
                catch (Exception ex)
                {
                    throw new NotImplementedException("Handling of exception thrown during file deletion is not implemented");
                }
            }
        }
        private async Task SynchronizeFilesAsync(string relativeSourceDirPath)
        {
            HashSet<string> replicaFilesRelativePaths = new(
                GetFilesRelativePaths(_replicaRootDir, Path.Join(_replicaRootDir, relativeSourceDirPath))
            );
            var sourceFilesRelativePaths = GetFilesRelativePaths(_sourceRootDir, Path.Join(_sourceRootDir, relativeSourceDirPath));
            foreach (string sourceFileRelativePath in sourceFilesRelativePaths)
            {
                SyncFilePair sp = new(
                    Path.Join(_sourceRootDir, sourceFileRelativePath),
                    Path.Join(_replicaRootDir, sourceFileRelativePath)
                );
                bool existsCorrespondingFileReplica = replicaFilesRelativePaths.Remove(sourceFileRelativePath);
                if (existsCorrespondingFileReplica)
                {
                    bool contentsEqual = await AreFileContentsEqualAsync(sp.SourceFileFullPath, sp.ReplicaFileFullPath);
                    if (!contentsEqual)
                    {
                        UpdateFileReplica(sp);
                    }
                }
                else
                {
                    CreateFileReplica(sp);
                }
            }
            DeleteRedundantFileReplicas(replicaFilesRelativePaths);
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
