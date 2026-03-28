using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace SetupInstaller.Application.Steps.Backup
{
    public class BackupFilesStep
    {
        private readonly IBackupArchiver _backupArchiver;
        private readonly IFileSystem _fileSystem;
        private readonly List<BackupItem> _backupItems;
        private readonly string _backupDestination;

        public BackupFilesStep(IBackupArchiver backupArchiver, IFileSystem fileSystem, List<BackupItem> backupItems, string backupDestination)
        {
            _backupArchiver = backupArchiver;
            _fileSystem = fileSystem;
            _backupItems = backupItems;
            _backupDestination = backupDestination;
        }

        public void Execute()
        {
            foreach (var item in _backupItems)
            {
                var zipFilePath = Path.Combine(_backupDestination, item.ZipFileName);
                _backupArchiver.ZipFolder(item.SourceFolderPath, zipFilePath);
            }
        }
    }

    public class BackupItem
    {
        public string SourceFolderPath { get; set; }
        public string ZipFileName { get; set; }
    }
}
