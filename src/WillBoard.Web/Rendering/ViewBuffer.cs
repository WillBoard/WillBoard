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

        private readonly List<char[]> _segments = new List<char[]>();
        private char[] _current;
        private int _position;

        public ViewBuffer()
        {
            _current = ArrayPool<char>.Shared.Rent(SegmentSize);
            _segments.Add(_current);
        }

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value)
        {
            if (_position == _current.Length)
            {
                NextSegment();
            }

            _current[_position++] = value;
        }

        public override void Write(char[] buffer, int index, int count)
        {
            Write(new ReadOnlySpan<char>(buffer, index, count));
        }

        public override void Write(string value)
        {
            if (value != null)
            {
                Write(value.AsSpan());
            }
        }

        public override void Write(ReadOnlySpan<char> value)
        {
            while (value.Length > 0)
            {
                if (_position == _current.Length)
                {
                    NextSegment();
                }

                var length = Math.Min(value.Length, _current.Length - _position);
                value.Slice(0, length).CopyTo(_current.AsSpan(_position));
                _position += length;
                value = value.Slice(length);
            }
        }

        public void WriteTo(TextWriter writer, HtmlEncoder encoder)
        {
            var last = _segments.Count - 1;

            for (var i = 0; i < last; i++)
            {
                writer.Write(_segments[i]);
            }

            writer.Write(_segments[last], 0, _position);
        }

        public async Task CopyToAsync(PipeWriter writer)
        {
            var encoder = Encoding.UTF8.GetEncoder();
            var last = _segments.Count - 1;

            for (var i = 0; i <= last; i++)
            {
                var length = i == last ? _position : _segments[i].Length;

                encoder.Convert(_segments[i].AsSpan(0, length), writer, i == last, out _, out _);

                var result = await writer.FlushAsync();

                if (result.IsCanceled || result.IsCompleted)
                {
                    return;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            foreach (var segment in _segments)
            {
                ArrayPool<char>.Shared.Return(segment);
            }

            _segments.Clear();
            _current = null;

            base.Dispose(disposing);
        }

        private void NextSegment()
        {
            _current = ArrayPool<char>.Shared.Rent(SegmentSize);
            _segments.Add(_current);
            _position = 0;
        }
    }
}
