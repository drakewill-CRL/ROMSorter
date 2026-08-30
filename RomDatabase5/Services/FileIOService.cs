using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RomDatabase5.Services
{
    /// <summary>
    /// Service for handling file and directory I/O operations.
    /// Provides centralized access to file system operations with consistent error handling.
    /// </summary>
    public class FileIOService
    {
        /// <summary>
        /// Safely deletes a file, catching and suppressing exceptions.
        /// </summary>
        public void SafeDeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch { }
        }

        /// <summary>
        /// Safely moves a file from source to destination.
        /// </summary>
        public void SafeMoveFile(string sourcePath, string destinationPath, bool overwrite = false)
        {
            try
            {
                File.Move(sourcePath, destinationPath, overwrite);
            }
            catch { }
        }

        /// <summary>
        /// Safely deletes a directory, catching and suppressing exceptions.
        /// </summary>
        public void SafeDeleteDirectory(string directoryPath, bool recursive = true)
        {
            try
            {
                if (Directory.Exists(directoryPath))
                    Directory.Delete(directoryPath, recursive);
            }
            catch { }
        }

        /// <summary>
        /// Ensures a directory exists, creating it if necessary.
        /// </summary>
        public void EnsureDirectoryExists(string directoryPath)
        {
            Directory.CreateDirectory(directoryPath);
        }

        /// <summary>
        /// Gets all files in a directory matching optional criteria.
        /// </summary>
        public List<string> GetFilesInDirectory(string directoryPath, string searchPattern = "*")
        {
            return Directory.EnumerateFiles(directoryPath, searchPattern).ToList();
        }

        /// <summary>
        /// Gets all subdirectories in a directory.
        /// </summary>
        public List<string> GetSubdirectories(string directoryPath)
        {
            return Directory.EnumerateDirectories(directoryPath).ToList();
        }

        /// <summary>
        /// Reads all lines from a file.
        /// </summary>
        public string[] ReadAllLines(string filePath)
        {
            return File.ReadAllLines(filePath);
        }

        /// <summary>
        /// Writes text to a file.
        /// </summary>
        public void WriteAllText(string filePath, string content)
        {
            File.WriteAllText(filePath, content);
        }

        /// <summary>
        /// Appends text to a file.
        /// </summary>
        public void AppendAllText(string filePath, string content)
        {
            File.AppendAllText(filePath, content);
        }

        /// <summary>
        /// Reads all bytes from a file.
        /// </summary>
        public byte[] ReadAllBytes(string filePath)
        {
            return File.ReadAllBytes(filePath);
        }

        /// <summary>
        /// Writes bytes to a file.
        /// </summary>
        public void WriteAllBytes(string filePath, byte[] content)
        {
            File.WriteAllBytes(filePath, content);
        }

        /// <summary>
        /// Copies a file from source to destination.
        /// </summary>
        public void CopyFile(string sourcePath, string destinationPath, bool overwrite = false)
        {
            File.Copy(sourcePath, destinationPath, overwrite);
        }

        /// <summary>
        /// Checks if a file exists.
        /// </summary>
        public bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        /// <summary>
        /// Checks if a directory exists.
        /// </summary>
        public bool DirectoryExists(string directoryPath)
        {
            return Directory.Exists(directoryPath);
        }
    }
}
