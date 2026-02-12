using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TestTask
{
    public static class StreamFactory
    {
        public static IReadOnlyStream CreateFileStream(string filePath)
        {
            return new ReadOnlyStream(filePath);
        }
    }
}
