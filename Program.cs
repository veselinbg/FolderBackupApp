using System;
using System.Linq;

namespace FolderBackupApp
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Count() < 2)
            {
                Console.WriteLine("Invalid arguments! The arguments must be source folder full path and destination full path!");
            }
            else
            {
                var folderCoper = new FolderFilesCopier(args[0], args[1]);
                folderCoper.Run();
            }
            Console.WriteLine("Press Enter for exit!");
            Console.ReadLine();
        }
    }
}
