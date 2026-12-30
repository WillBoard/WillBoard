using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;

namespace WillBoard.Web.Rendering
{
    public sealed class ViewBuffer : TextWriter, IHtmlContent
    {
        private const int SegmentSize = 16 * 1024;

        private readonly List<char[]> _segmentCollection = new List<char[]>();
        private char[] _currentSegmentCharArray;
        private int _position;

        public ViewBuffer()
        {
            _currentSegmentCharArray = ArrayPool<char>.Shared.Rent(SegmentSize);
            _segmentCollection.Add(_currentSegmentCharArray);
        }

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value)
        {
            if (_position == _currentSegmentCharArray.Length)
            {
                NextSegment();
            }

            _currentSegmentCharArray[_position++] = value;
        }

        public override void Write(char[] buffer, int index, int count)
        {
            Write(new ReadOnlySpan<char>(buffer, index, count));
        }

        public override void Write(string value)
        {
            if (value is not null)
            {
                Write(value.AsSpan());
            }
        }

        public override void Write(ReadOnlySpan<char> value)
        {
            while (value.Length > 0)
            {
                if (_position == _currentSegmentCharArray.Length)
                {
                    NextSegment();
                }

                var length = Math.Min(value.Length, _currentSegmentCharArray.Length - _position);
                value.Slice(0, length).CopyTo(_currentSegmentCharArray.AsSpan(_position));
                _position += length;
                value = value.Slice(length);
            }
        }

        public void WriteTo(TextWriter writer, HtmlEncoder encoder)
        {
            var last = _segmentCollection.Count - 1;

            for (var si = 0; si < last; si++)
            {
                writer.Write(_segmentCollection[si]);
            }

            writer.Write(_segmentCollection[last], 0, _position);
        }

        public async Task CopyToAsync(PipeWriter writer)
        {
            var encoder = Encoding.UTF8.GetEncoder();
            var last = _segmentCollection.Count - 1;

            for (var si = 0; si <= last; si++)
            {
                var length = si == last ? _position : _segmentCollection[si].Length;

                encoder.Convert(_segmentCollection[si].AsSpan(0, length), writer, si == last, out _, out _);

                var result = await writer.FlushAsync();

                if (result.IsCanceled == true || result.IsCompleted == true)
                {
                    return;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            foreach (var segment in _segmentCollection)
            {
                ArrayPool<char>.Shared.Return(segment);
            }

            _segmentCollection.Clear();
            _currentSegmentCharArray = null;

            base.Dispose(disposing);
        }

        private void NextSegment()
        {
            _currentSegmentCharArray = ArrayPool<char>.Shared.Rent(SegmentSize);
            _segmentCollection.Add(_currentSegmentCharArray);
            _position = 0;
        }
    }
}
