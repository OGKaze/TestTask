using System;
using System.IO;

namespace TestTask
{
    public class ReadOnlyStream : IReadOnlyStream
    {
        private StreamReader _reader;
        private bool _disposed = false;

        public ReadOnlyStream(string fileFullPath)
        {
            if (!File.Exists(fileFullPath))
                throw new FileNotFoundException($"Файл не найден: {fileFullPath}");

            _reader = new StreamReader(fileFullPath);
            IsEof = _reader.EndOfStream;
        }

        public bool IsEof { get; private set; }

        public char ReadNextChar()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ReadOnlyStream));

            int nextChar = _reader.Read();

            if (nextChar == -1)
            {
                IsEof = true;
                throw new EndOfStreamException("Достигнут конец файла");
            }

            return (char)nextChar;
        }

        public void ResetPositionToStart()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ReadOnlyStream));

            _reader.BaseStream.Position = 0;
            _reader.DiscardBufferedData();
            IsEof = _reader.EndOfStream;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _reader?.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}