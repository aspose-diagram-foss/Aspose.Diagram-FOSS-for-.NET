using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aspose.Diagram
{
    /// <summary>
    ///  Provides the abstract base class for a strongly typed collection.
    /// </summary>
    // [Serializable, ComVisible(true)]
    public abstract class Collection<T> : IList<T>, ICollection<T>, IEnumerable<T>, ICollection//,IList, ICollection, IEnumerable
    {
        // Fields
        internal List<T> List;

        /// <summary>
        /// 
        /// </summary>
        protected Collection()
        {
            this.List = new List<T>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="capacity"></param>
        protected Collection(int capacity)
        {
            this.List = new List<T>(capacity);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void ICollection<T>.Add(T item)
        {
            this.List.Add(item);

        }
        internal int Add(T item)
        {
            this.List.Add(item);
            return this.List.Count - 1;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="collection"></param>
        internal void AddRange(IEnumerable<T> collection)
        {
            this.List.AddRange(collection);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int BinarySearch(T item)
        {
            return this.List.BinarySearch(item);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int BinarySearch(T item, IComparer<T> comparer)
        {
            return this.List.BinarySearch(item, comparer);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="count"></param>
        /// <param name="item"></param>
        /// <param name="comparer"></param>
        /// <returns></returns>
        public int BinarySearch(int index, int count, T item, IComparer<T> comparer)
        {
            return this.List.BinarySearch(index, count, item, comparer);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Contains(T item)
        {
            return this.List.Contains(item);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TOutput"></typeparam>
        /// <param name="converter"></param>
        /// <returns></returns>
        internal List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
        {
            return this.List.ConvertAll<TOutput>(converter);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        public void CopyTo(T[] array)
        {
            this.List.CopyTo(array);
        }

        /// <summary>
        /// Is default state of object.
        /// </summary>
        internal virtual bool IsDefault
        {
            get
            {
                return List.Count == 0;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <param name="arrayIndex"></param>
        public void CopyTo(T[] array, int arrayIndex)
        {
            this.List.CopyTo(array, arrayIndex);
        }
       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="array"></param>
        /// <param name="arrayIndex"></param>
        /// <param name="count"></param>
        public void CopyTo(int index, T[] array, int arrayIndex, int count)
        {
            this.List.CopyTo(index, array, arrayIndex, count);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public bool Exists(Predicate<T> match)
        {
            return this.List.Exists(match);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        internal bool IsExist(int index)
        {
            return (index >= 0 && (index < List.Count));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public T Find(Predicate<T> match)
        {
            return this.List.Find(match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public List<T> FindAll(Predicate<T> match)
        {
            return this.List.FindAll(match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindIndex(Predicate<T> match)
        {
            return this.List.FindIndex(match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindIndex(int startIndex, Predicate<T> match)
        {
            return this.List.FindIndex(startIndex, match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="count"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindIndex(int startIndex, int count, Predicate<T> match)
        {
            return this.List.FindIndex(startIndex, count, match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public T FindLast(Predicate<T> match)
        {
            return this.List.FindLast(match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindLastIndex(Predicate<T> match)
        {
            return this.List.FindLastIndex(match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindLastIndex(int startIndex, Predicate<T> match)
        {
            return this.List.FindLastIndex(startIndex, match);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="count"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public int FindLastIndex(int startIndex, int count, Predicate<T> match)
        {
            return this.List.FindLastIndex(startIndex, count, match);
        }
        internal void ForEach(Action<T> action)
        {
            this.List.ForEach(action);
        }

        internal List<T> GetRange(int index, int count)
        {
            return this.List.GetRange(index, count);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int IndexOf(T item)
        {
            return this.List.IndexOf(item);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public int IndexOf(T item, int index)
        {
            return this.List.IndexOf(item, index);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int IndexOf(T item, int index, int count)
        {
            return this.List.IndexOf(item, index, count);
        }
        void IList<T>.Insert(int index, T item)
        {
            this.List.Insert(index, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int LastIndexOf(T item)
        {
            return this.List.LastIndexOf(item);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public int LastIndexOf(T item, int index)
        {
            return this.List.LastIndexOf(item, index);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int LastIndexOf(T item, int index, int count)
        {
            return this.List.LastIndexOf(item, index, count);
        }
        bool ICollection<T>.Remove(T item)
        {
            return this.List.Remove(item);
        }
        internal int RemoveAll(Predicate<T> match)
        {
            return this.List.RemoveAll(match);
        }

        internal void RemoveRange(int index, int count)
        {
            this.List.RemoveRange(index, count);
        }
        internal void Reverse()
        {
            this.List.Reverse();
        }
        internal void Reverse(int index, int count)
        {
            this.List.Reverse(index, count);
        }
        internal void Sort()
        {
            this.List.Sort();
        }
        internal void Sort(IComparer<T> comparer)
        {
            this.List.Sort(comparer);
        }
        internal void Sort(Comparison<T> comparison)
        {
            this.List.Sort(comparison);
        }
        internal void Sort(int index, int count, IComparer<T> comparer)
        {
            this.List.Sort(index, count, comparer);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<T> GetEnumerator()
        {
            return this.List.GetEnumerator();
        }

        /// <summary>
        /// Remove all elements.
        /// </summary>
        public void Clear()
        {
            this.OnClear();
            this.List.Clear();
            this.OnClearComplete();
        }
        /// <summary>
        /// Returns an enumerator for all elements.
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.List.GetEnumerator();
        }
        /// <summary>
        ///  Removes the element at the specified index.
        /// </summary>
        /// <param name="index"></param>
        public void RemoveAt(int index)
        {
            this.List.RemoveAt(index);
        }

        /// <summary>
        ///   Copies the entire list to a compatible one-dimensional System.Array, starting at the specified index of the target array.
        /// </summary>
        /// <param name="array">The one-dimensional System.Array</param>
        /// <param name="index">The zero-based index in array at which copying begins.</param>
        void ICollection.CopyTo(Array array, int index)
        {

            foreach (T t in array)
            {
                array.SetValue(t, index++);
            }
        }
        
        /// <summary>
        /// Insert an element to the list at the specific position.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="value">The element.</param>
        internal void Insert(int index, object value)
        {
            this.List.Insert(index, (T)value);
        }
        

        /// <summary>
        ///  Gets or sets the number of elements that the list can contain.
        /// </summary>
        public int Capacity
        {
            get
            {
                return this.List.Capacity;
            }
            set
            {
                this.List.Capacity = value;
            }
        }
        /// <summary>
        /// Gets the number of elements.
        /// </summary>
        public int Count
        {
            get
            {
                return this.List.Count;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        protected List<T> InnerList
        {
            get
            {
                return this.List;
            }
        }


        //protected IList List { get; }
        /// <summary>
        /// Gets a value indicating whether access to the list is synchronized (thread safe).
        /// </summary>
        bool ICollection.IsSynchronized
        {
            get
            {
                return false;
            }
        }
        /// <summary>
        /// Gets an object that can be used to synchronize access to the list.
        /// </summary>
        object ICollection.SyncRoot
        {
            get
            {
                return null;
            }
        }
        
        /// <summary>
        ///  Gets or sets the element at the specified index.        
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public T this[int index]
        {
            get
            {
                return this.List[index];
            }
            set
            {
                this.List[index] = value;
            }
        }
        bool ICollection<T>.IsReadOnly
        {
            get
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected virtual void OnClearComplete()
        {
           
        }
        /// <summary>
        /// 
        /// </summary>
        protected virtual void OnClear()
        {

        }
    }
}
