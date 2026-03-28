using System.IO.Compression;

namespace SetupInstaller.Application.Steps.Backup
{
    public class BackupFilesStep
    {
        private readonly string[] _sourceDirectories;
        private readonly string _backupDestination;
        private readonly string _archiveFileName;

        public BackupFilesStep(string[] sourceDirectories, string backupDestination, string archiveFileName)
        {
            _sourceDirectories = sourceDirectories;
            _backupDestination = backupDestination;
            _archiveFileName = archiveFileName;
        }

        public void ExecuteBackup()
        {
            using (var archive = ZipFile.Open(Path.Combine(_backupDestination, _archiveFileName), ZipArchiveMode.Create))
            {
                foreach (var directory in _sourceDirectories)
                {
                    DirectoryInfo di = new DirectoryInfo(directory);
                    foreach (var file in di.GetFiles("*.*", SearchOption.AllDirectories))
                    {
                        string entryName = Path.Combine(di.Name, file.FullName.Substring(di.FullName.Length + 1));
                        archive.CreateEntryFromFile(file.FullName, entryName);
                    }
                }
            }
        }
    }
}