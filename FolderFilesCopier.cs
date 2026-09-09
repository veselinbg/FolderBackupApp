using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FolderBackupApp
{
    class FolderFilesCopier
    {
        private string _sourceFolderPath;
        private string _destinationFolderPath;
        private long _removedOldFilesCount = 0;
        public FolderFilesCopier(string sourceFolderPath, string destinationFolderPath)
        {
            _sourceFolderPath = sourceFolderPath.TrimEnd(@"\".ToCharArray()) + @"\";
            _destinationFolderPath = destinationFolderPath.TrimEnd(@"\".ToCharArray()) + @"\";

            CreateDirectory(destinationFolderPath);
        }

        void ValidateForSubDestinationPath()
        {
            if (_destinationFolderPath.Contains(_sourceFolderPath))
            {
                throw new ArgumentException("The Destination folder can not be a subfolder of source folder!");
            }
        }
        void CreateDirectory(string directory)
        {
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        ConcurrentBag<string> SourceFiles = new ConcurrentBag<string>();
        ConcurrentBag<string> SubDirectories = new ConcurrentBag<string>();

        ConcurrentDictionary<string, string> DestinationExistedFiles = new ConcurrentDictionary<string, string>();
        void LoadSourceFiles(string folderPath)
        {
            Parallel.ForEach(Directory.EnumerateDirectories(folderPath).AsParallel(), directoryPath =>
            {
                SubDirectories.Add(GetSourceSubPathOnly(directoryPath, _sourceFolderPath));

                LoadSourceFiles(directoryPath);
            }
            );

            Parallel.ForEach(Directory.EnumerateFiles(folderPath).AsParallel(), fileFullPath => { SourceFiles.Add(GetSourceSubPathOnly(fileFullPath, _sourceFolderPath)); });
        }
        void LoadDestinationExistedFiles(string folderPath)
        {
            Parallel.ForEach(Directory.EnumerateDirectories(folderPath).AsParallel(), directoryPath =>
            {
                LoadDestinationExistedFiles(directoryPath);
            }
            );

            Parallel.ForEach(Directory.EnumerateFiles(folderPath).AsParallel(), fileFullPath =>
            {
                DestinationExistedFiles.TryAdd(GetSourceSubPathOnly(fileFullPath, _destinationFolderPath), "");
            });
        }

        string GetSourceSubPathOnly(string fileFullPath, string rootPath)
        {
            return fileFullPath.Substring(rootPath.Length);
        }
        void BuildSubDirectories()
        {
            Parallel.ForEach(SubDirectories, subDirectory =>
            {
                CreateDirectory($"{_destinationFolderPath}{subDirectory}");
            });
        }
        void CopyFilesToDestinationFolder()
        {
            Parallel.ForEach(SourceFiles, fileSubPath =>
            {
                if (DestinationExistedFiles.IsEmpty || !DestinationExistedFiles.ContainsKey(fileSubPath))
                {
                    var sourceFileFullPath = $"{_sourceFolderPath}{fileSubPath}";
                    var destinationFileFullPath = $"{_destinationFolderPath}{fileSubPath}";

                    File.Copy(sourceFileFullPath, destinationFileFullPath);
                }
            });
        }
        void DeleteOldFilesFromDestinationFolder()
        {
            var sourceFilesDic = SourceFiles.ToDictionary(x => x);

            Parallel.ForEach(DestinationExistedFiles.Keys, destinationFileSubPath =>
            {
                if (!sourceFilesDic.ContainsKey(destinationFileSubPath))
                {
                    File.Delete($"{_destinationFolderPath}{destinationFileSubPath}");
                    _removedOldFilesCount++;
                }
            });
        }
        public void Run()
        {
            Console.WriteLine($"Source folder is : {_sourceFolderPath}");
            Console.WriteLine($"Destination folder is : {_destinationFolderPath}");

            ValidateForSubDestinationPath();
            Console.WriteLine("The Validation is done.");

            Console.WriteLine("Do you want to continue? Write y for Yes!");
            if ("y" == Console.ReadLine())
            {
                Console.WriteLine("Loading source files...");
                LoadSourceFiles(_sourceFolderPath);
                Console.WriteLine($"Loading source files are done. Files count is  {SourceFiles.Count}.");
                LoadDestinationExistedFiles(_destinationFolderPath);
                Console.WriteLine($"Loading destination existed files are done. Files count is  {DestinationExistedFiles.Count}.");

                BuildSubDirectories();
                Console.WriteLine($"Build sub directories are done. Directory count is {SubDirectories.Count}");
                CopyFilesToDestinationFolder();
                Console.WriteLine("Coping the files are done.");
                Console.WriteLine("Do you want to remove all old files in destination folder? Write y for Yes!");

                if ("y" == Console.ReadLine())
                {
                    DeleteOldFilesFromDestinationFolder();
                    Console.WriteLine($"All old files has been removed! Removed files count is {_removedOldFilesCount}");
                }
            }
        }
    }
}
