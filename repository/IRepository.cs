using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiemensTakeHome.repository
{
    interface IRepository<K, V>
    {
        // Returns value found at key or throws RecordNotFoundException if no entry with the key was made
        public V get(K key);

        public bool update(K key, V newVal);

        // Throws InvalidIndexException if the index assigned to is already saved
        public K add(V newVal);

        public bool delete(K key);

        public IReadOnlyList<V> getValues();
    }
}
