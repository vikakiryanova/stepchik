using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace lr12
{
    internal class FileDirectoryCollection : ICollection<T>
    {
        private string Path;
        DirectoryInfo info;

        public FileDirectoryCollection(string path)
        {
            _path = path;
            _info = new DirectoryInfo(path);
        }
    }
}
