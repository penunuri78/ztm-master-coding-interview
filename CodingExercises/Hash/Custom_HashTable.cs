using System;
using System.Security.Cryptography;
using System.Security.Principal;

namespace CodingExercises.Hash;

public partial class Hash
{
    /*
    The worst case scenario for a Hash is collision.
    Every collision creates overflow entries (k).
    When we have collisions, instead of Big O(1), we will have:
        O (n / k) => where k is the size of the Hash table. Removing constants, we have O(n).

    There are several ways to resolve a collision. See Collision resolution at:
    https://en.wikipedia.org/wiki/Hash_table#Collision_resolution
    */

    public class Custom_HashTable
    {
        private int _size;

        // In the Javascript's example, each hash-table slot is a bucket that can hold one or more key/value pairs 
        // when keys collide. Since the keys are strings and the example’s values are integers, a suitable type is:
        private readonly List<(string Key, int Value)>?[] _data = [];

        public Custom_HashTable(int size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

            _size = size;
            _data = new List<(string Key, int Value)>[_size];
        }

        public List<(string Key, int Value)>?[] Set(string key, int value)
        {
            var address = Hash(key);
            var bucket = _data[address];
            if (bucket is null)
            {
                bucket = [];
                _data[address] = bucket;
            }

            bucket.Add((key, value));
            return _data;
        }

        public string Get(string key)
        {
            var address = Hash(key);
            // The information is on a bucket
            var currentBucket = _data[address];
            if (currentBucket is not null)
            {
                Console.Write("[");
                for (int i = 0; i < currentBucket.Count; i++)
                {
                    Console.Write($"[ {currentBucket[i].Key} , {currentBucket[i].Value}]");

                    if (currentBucket[i].Key == key)
                    {
                        Console.WriteLine("]");
                        return currentBucket[i].Key;
                    }
                }

                Console.WriteLine("]");
            }

            return "Not found";
        }

        public List<string> Keys()
        {
            if (_data is null)
            {
                return [];
            }

            List<string> keysList = new List<string>();
            for (int i = 0; i < _data.Length; i++)
            {
                var bucket = _data[i];
                // if it's not an empty memory cell
                if (bucket is not null)
                {
                    // Also loop through all the potential collisions
                    if (bucket.Count > 1)
                    {
                        for (int j = 0; j < bucket.Count; j++)
                        {
                            keysList.Add(bucket[j].Key);
                        }
                    }
                    else
                    {
                        var bucketData = bucket[0];
                        keysList.Add(bucketData.Key);
                    }
                }
            }

            return keysList;
        }

        // Custom Hash
        private int Hash(string key)
        {
            int hash = 0;
            for (int i = 0; i < key.Length; i++)
            {
                hash = (hash + (int)key[i] * i) % _data.Length;
            }

            return hash;
        }
    }
}
