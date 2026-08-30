using System;
using System.Collections.Generic;

namespace RomDatabase5.Services
{
    /// <summary>
    /// Service for handling file hashing operations.
    /// Wraps Hasher class for easier testability and separation of concerns.
    /// </summary>
    public class HashingService
    {
        private readonly Hasher _hasher;

        public HashingService()
        {
            _hasher = new Hasher();
        }

        public HashingService(Hasher hasher)
        {
            _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
        }

        /// <summary>
        /// Hashes a file at the specified path and returns the results.
        /// </summary>
        public HashResults HashFile(string filePath)
        {
            return _hasher.HashFileAtPath(filePath);
        }

        /// <summary>
        /// Compares two hash results to check if they match completely.
        /// </summary>
        public bool HashesMatch(HashResults hash1, HashResults hash2)
        {
            return hash1.crc == hash2.crc && 
                   hash1.md5 == hash2.md5 && 
                   hash1.sha1 == hash2.sha1;
        }

        /// <summary>
        /// Gets the CRC32 string representation of a byte array.
        /// </summary>
        public string GetCRC32String(ref byte[] data)
        {
            return _hasher.GetCRC32String(ref data);
        }

        /// <summary>
        /// Gets the SHA1 string representation of a byte array.
        /// </summary>
        public string GetSHA1String(ref byte[] data)
        {
            return _hasher.GetSHA1String(ref data);
        }

        /// <summary>
        /// Gets the MD5 string representation of a byte array.
        /// </summary>
        public string GetMD5String(ref byte[] data)
        {
            return _hasher.GetMD5String(ref data);
        }

        /// <summary>
        /// Builds a dictionary of hashes indexed by a specific hash type.
        /// </summary>
        public Dictionary<string, string> BuildHashDictionary(List<string> filePaths, Func<HashResults, string> hashSelector)
        {
            var dictionary = new Dictionary<string, string>();
            foreach (var filePath in filePaths)
            {
                try
                {
                    var hashes = HashFile(filePath);
                    var hashKey = hashSelector(hashes);
                    dictionary.TryAdd(hashKey, filePath);
                }
                catch { }
            }
            return dictionary;
        }
    }
}
