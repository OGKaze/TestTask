using System;

namespace TestTask
{
    public interface IReadOnlyStream : IDisposable
    {
        char ReadNextChar();
        void ResetPositionToStart();
        bool IsEof { get; }
    }
}