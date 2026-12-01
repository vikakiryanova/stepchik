using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Windows.Threading;

namespace lr12
{
    public class FileDirectoryCollection : ICollection, INotifyCollectionChanged
    {
        private string _path;
        private DirectoryInfo _info;
        private Dispatcher _dispatcher;
        private FileSystemWatcher fsw;

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public FileDirectoryCollection(string path, Dispatcher dispatcher)
        {
            _path = path;
            _info = new DirectoryInfo(path);
            _dispatcher = dispatcher;

            fsw = new FileSystemWatcher(path);
            fsw.Created += Fsw_Created;
            fsw.Deleted += Fsw_Deleted;
            fsw.Renamed += Fsw_Renamed;
            fsw.Changed += Fsw_Changed;
            fsw.EnableRaisingEvents = true;
        }

        public int Count => _info.GetFiles().Length;
        public object SyncRoot => this;
        public bool IsSynchronized => false;

        public void CopyTo(Array array, int index)
        {
        }

        public IEnumerator GetEnumerator()
        {
            return _info.GetFiles().GetEnumerator();
        }

        private void Fsw_Created(object sender, FileSystemEventArgs e)
        {
            ResetCollection();
        }

        private void Fsw_Deleted(object sender, FileSystemEventArgs e)
        {
            ResetCollection();
        }

        private void Fsw_Renamed(object sender, RenamedEventArgs e)
        {
            ResetCollection();
        }
        private void Fsw_Changed(object sender, FileSystemEventArgs e)
        {
            ResetCollection();
        }

        private void ResetCollection()
        {
            _dispatcher.Invoke(() =>
            {
                if (CollectionChanged != null)
                {
                    CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
                }
            });
        }
    }
}