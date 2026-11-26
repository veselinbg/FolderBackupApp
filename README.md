# FolderBackupApp

A console tool that backs up a folder to another location quickly, using parallel file scanning and copying.

## How it works

1. Validates that the destination is not inside the source folder.
2. Scans the source and the destination folders in parallel (`Parallel.ForEach`, concurrent collections).
3. Recreates the folder structure in the destination.
4. Copies the files that don't exist in the destination yet. Existing files are not overwritten.
5. Optionally deletes files from the destination that no longer exist in the source, so the backup mirrors the source.

Each step asks for confirmation (`y`) before it changes anything.

## Run

```
dotnet run -- "C:\Source\Folder" "D:\Backup\Folder"
```

## Tech stack

C# · .NET 5 · Task Parallel Library
