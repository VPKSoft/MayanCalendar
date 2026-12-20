#region License
/*
MIT License

Copyright(c) 2026 Petteri Kautonen

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/
#endregion

namespace VPKSoft.MayanCalendar;

/// <summary>
/// The exception thrown for an invalid Maya or western date (<c>MayanDateError</c> in the npm package).
/// </summary>
public class MayanDateException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MayanDateException"/> class.
    /// </summary>
    public MayanDateException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MayanDateException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public MayanDateException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MayanDateException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public MayanDateException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
