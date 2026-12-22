using System;
using System.Buffers;
using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace WillBoard.Web.Rendering
{
    public abstract class RazorView
    {
        private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);

        private TextWriter _output;
        private IHtmlContent _body;

        internal bool BodyRendered { get; private set; }

        private string _attributeName;
        private string _attributePrefix;
        private string _attributeSuffix;
        private int _attributeValuesCount;
        private bool _attributeSuppressed;

        public HttpContext HttpContext { get; private set; }

        public string Layout { get; set; }

        public abstract Task ExecuteAsync();

        internal Task RenderAsync(HttpContext httpContext, TextWriter output, IHtmlContent body)
        {
            HttpContext = httpContext;
            _output = output;
            _body = body;

            return ExecuteAsync();
        }

        protected internal virtual void SetModel(object model)
        {
        }

        public T GetRequiredService<T>() where T : notnull
        {
            return HttpContext.RequestServices.GetRequiredService<T>();
        }

        public IHtmlContent RenderBody()
        {
            if (_body is null)
            {
                throw new InvalidOperationException($"RenderBody was called by a view that is not a layout ({GetType().Name}).");
            }

            if (BodyRendered == true)
            {
                throw new InvalidOperationException($"RenderBody was called more than once ({GetType().Name}).");
            }

            BodyRendered = true;

            return _body;
        }

        public async Task<IHtmlContent> PartialAsync(string path, object model = null)
        {
            var view = RazorViewFactory.Create(path);
            view.SetModel(model);

            await view.RenderAsync(HttpContext, _output, null);

            if (view.Layout is not null)
            {
                throw new InvalidOperationException($"Partial view '{path}' must not set Layout.");
            }

            return HtmlString.Empty;
        }

        public IHtmlContent Raw(string value)
        {
            return new HtmlString(value);
        }

        public void WriteLiteral(string value)
        {
            if (string.IsNullOrEmpty(value) == false)
            {
                _output.Write(value);
            }
        }

        public void Write(string value)
        {
            if (string.IsNullOrEmpty(value) == false)
            {
                Encoder.Encode(_output, value);
            }
        }

        public void Write(object value)
        {
            switch (value)
            {
                case null:
                    return;
                case string text:
                    Write(text);
                    return;
                case IHtmlContent htmlContent:
                    htmlContent.WriteTo(_output, Encoder);
                    return;
                case ISpanFormattable formattable:
                    WriteFormattable(formattable);
                    return;
                default:
                    Write(value.ToString());
                    return;
            }
        }

        private void WriteFormattable(ISpanFormattable formattable)
        {
            Span<char> formattedCharSpan = stackalloc char[64];

            if (formattable.TryFormat(formattedCharSpan, out var formattedLength, default, CultureInfo.InvariantCulture) == false)
            {
                Write(formattable.ToString(null, CultureInfo.InvariantCulture));
                return;
            }

            ReadOnlySpan<char> sourceCharSpan = formattedCharSpan.Slice(0, formattedLength);
            Span<char> encodedCharSpan = stackalloc char[256];

            while (true)
            {
                var status = Encoder.Encode(sourceCharSpan, encodedCharSpan, out var charsConsumed, out var charsWritten, isFinalBlock: true);
                _output.Write(encodedCharSpan.Slice(0, charsWritten));

                if (status == OperationStatus.Done)
                {
                    return;
                }

                sourceCharSpan = sourceCharSpan.Slice(charsConsumed);
            }
        }

        public void BeginWriteAttribute(string name, string prefix, int prefixOffset, string suffix, int suffixOffset, int attributeValuesCount)
        {
            _attributeName = name;
            _attributePrefix = prefix;
            _attributeSuffix = suffix;
            _attributeValuesCount = attributeValuesCount;
            _attributeSuppressed = false;

            if (attributeValuesCount != 1)
            {
                WriteLiteral(prefix);
            }
        }

        public void WriteAttributeValue(string prefix, int prefixOffset, object value, int valueOffset, int valueLength, bool isLiteral)
        {
            if (_attributeValuesCount == 1)
            {
                bool valueStandsAlone = string.IsNullOrEmpty(prefix);

                if (valueStandsAlone == true)
                {
                    var booleanValue = value as bool?;

                    if (value is null || booleanValue == false)
                    {
                        _attributeSuppressed = true;
                        return;
                    }

                    if (booleanValue == true)
                    {
                        value = _attributeName;
                    }
                }

                WriteLiteral(_attributePrefix);
            }

            if (value is null)
            {
                return;
            }

            WriteLiteral(prefix);

            var literal = value as string;
            if (isLiteral == true && literal is not null)
            {
                WriteLiteral(literal);
            }
            else
            {
                Write(value);
            }
        }

        public void EndWriteAttribute()
        {
            if (_attributeSuppressed == false)
            {
                WriteLiteral(_attributeSuffix);
            }
        }
    }

    public abstract class RazorView<TModel> : RazorView
    {
        public TModel Model { get; private set; }

        protected internal override void SetModel(object model)
        {
            Model = (TModel)model;
        }
    }
}
