using System;
using WillBoard.Core.Classes;
using WillBoard.Core.Entities;
using WillBoard.Core.Services;
using Xunit;

namespace WillBoard.Core.UnitTests.Services
{
    public class MarkupServiceTests
    {
        private readonly MarkupService _markupService = new MarkupService();

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void MarkupStaticEncode_NoText_ReturnsInput(string? input)
        {
            Assert.Equal(input, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("<script>alert(1)</script>", "&lt;script&gt;alert(1)&lt;/script&gt;")]
        [InlineData("<img src=\"a\" onerror='b'>", "&lt;img src=&quot;a&quot; onerror=&#39;b&#39;&gt;")]
        [InlineData("a & b", "a &amp; b")]
        [InlineData("**<b>**", "<strong>&lt;b&gt;</strong>")]
        [InlineData("``<b>``", "<code>&lt;b&gt;</code>")]
        public void MarkupStaticEncode_Html_IsEncoded(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("``a``", "<code>a</code>")]
        [InlineData("**a**", "<strong>a</strong>")]
        [InlineData("//a//", "<em>a</em>")]
        [InlineData("--a--", "<s>a</s>")]
        [InlineData("__a__", "<u>a</u>")]
        [InlineData("##a##", "<mark>a</mark>")]
        [InlineData("**a** b **c**", "<strong>a</strong> b <strong>c</strong>")]
        [InlineData("**//a//**", "<strong><em>a</em></strong>")]
        [InlineData("**a\nb**", "<strong>a<br>b</strong>")]
        [InlineData("*a*", "*a*")]
        [InlineData("**a", "**a")]
        public void MarkupStaticEncode_Tag_IsReplaced(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("``**a**``", "<code>**a**</code>")]
        [InlineData("``//a// --b-- __c__ ##d##``", "<code>//a// --b-- __c__ ##d##</code>")]
        [InlineData("``>>1``", "<code>&gt;&gt;1</code>")]
        [InlineData("``https://example.com``", "<code>https://example.com</code>")]
        [InlineData("**a ``b** c``", "**a <code>b** c</code>")]
        public void MarkupStaticEncode_TagInsideCode_IsNotReplaced(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData(@"\``a``", "``a``")]
        [InlineData(@"\**a**", "**a**")]
        [InlineData(@"\//a//", "//a//")]
        [InlineData(@"\--a--", "--a--")]
        [InlineData(@"\__a__", "__a__")]
        [InlineData(@"\##a##", "##a##")]
        [InlineData(@"\>a", "&gt;a")]
        public void MarkupStaticEncode_EscapedTag_IsNotReplaced(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("https://example.com", "https://example.com")]
        [InlineData("HTTPS://Example.com", "HTTPS://Example.com")]
        [InlineData("http://example.com/a__b__c--d--e?f=1#g", "http://example.com/a__b__c--d--e?f=1#g")]
        [InlineData("https://example.com/a**b**##c##", "https://example.com/a**b**##c##")]
        [InlineData("https://example.com/?a=1&b=2", "https://example.com/?a=1&amp;b=2")]
        [InlineData("https://example.com/'onclick='a", "https://example.com/&#39;onclick=&#39;a")]
        public void MarkupStaticEncode_Link_IsReplaced(string input, string expectedAddress)
        {
            var expected = $"<a href='{expectedAddress}' rel='noopener noreferrer' target='_blank'>{expectedAddress}</a>";

            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("javascript://a.bc%0aalert(1)")]
        [InlineData("JavaScript://a.bc%0aalert(1)")]
        [InlineData("javascript:alert(1)")]
        [InlineData("ftp://a.bc/d")]
        public void MarkupStaticEncode_LinkWithAnotherScheme_IsNotReplaced(string input)
        {
            Assert.Equal(input, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData(">>123", ">>123")]
        [InlineData("a >>1 b", "a >>1 b")]
        [InlineData(">>12\n34", ">>12<br>34")]
        [InlineData(">>12\r\n34", ">>12<br>34")]
        [InlineData(">>1\n>a", ">>1<br><blockquote>&gt;a</blockquote>")]
        [InlineData(">>1\r\n>a", ">>1<br><blockquote>&gt;a</blockquote>")]
        [InlineData(">a", "<blockquote>&gt;a</blockquote>")]
        [InlineData(">a\nb", "<blockquote>&gt;a</blockquote><br>b")]
        [InlineData(">>0", "<blockquote>&gt;&gt;0</blockquote>")]
        [InlineData("a >b", "a &gt;b")]
        public void MarkupStaticEncode_MentionAndQuote_AreDistinguished(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData("a\nb", "a<br>b")]
        [InlineData("a\r\nb", "a<br>b")]
        [InlineData("a\n\nb", "a<br><br>b")]
        public void MarkupStaticEncode_NewLine_IsReplaced(string input, string expected)
        {
            Assert.Equal(expected, _markupService.MarkupStaticEncode(input));
        }

        [Theory]
        [InlineData(5, "/a/thread/5#7")]
        [InlineData(null, "/a/thread/7#7")]
        public void MarkupDynamicEncode_ActiveMention_LinksToPost(int? incomingThreadId, string expectedAddress)
        {
            var postMention = CreatePostMention("a", 7, incomingThreadId, true);

            var output = _markupService.MarkupDynamicEncode("a", 9, 5, "b >>7", new PostMention[] { postMention });

            Assert.Equal($"b <a class=\"outcoming-post-mention\" data-boardid=\"a\" data-postid=\"7\" href=\"{expectedAddress}\">>>7</a>", output);
        }

        [Theory]
        [InlineData("a", 7, false)]
        [InlineData("a", 8, true)]
        [InlineData("b", 7, true)]
        public void MarkupDynamicEncode_NoActiveMention_HasNoAddress(string incomingBoardId, int incomingPostId, bool active)
        {
            var postMention = CreatePostMention(incomingBoardId, incomingPostId, null, active);

            var output = _markupService.MarkupDynamicEncode("a", 9, 5, ">>7", new PostMention[] { postMention });

            Assert.Equal("<a class=\"outcoming-post-mention\" data-boardid=\"a\" data-postid=\"7\">>>7</a>", output);
        }

        [Fact]
        public void MarkupDynamicEncode_NumberAboveInt32_HasNoAddress()
        {
            var output = _markupService.MarkupDynamicEncode("a", 9, 5, ">>99999999999", Array.Empty<PostMention>());

            Assert.Equal("<a class=\"outcoming-post-mention\" data-boardid=\"a\" data-postid=\"99999999999\">>>99999999999</a>", output);
        }

        [Fact]
        public void MarkupCustomEncode_AppliesMarkupInOrder()
        {
            var markupCustomArray = new MarkupCustom[]
            {
                new MarkupCustom() { Pattern = "a", Replacement = "b" },
                new MarkupCustom() { Pattern = "(b+)", Replacement = "<i>$1</i>" }
            };

            Assert.Equal("<i>bb</i>", _markupService.MarkupStaticCustomEncode("ab", markupCustomArray));
            Assert.Equal("<i>bb</i>", _markupService.MarkupDynamicCustomEncode("ab", markupCustomArray));
        }

        [Fact]
        public void MarkupCustomEncode_InvalidPattern_KeepsEarlierResult()
        {
            var markupCustomArray = new MarkupCustom[]
            {
                new MarkupCustom() { Pattern = "a", Replacement = "b" },
                new MarkupCustom() { Pattern = "(", Replacement = "c" }
            };

            Assert.Equal("b", _markupService.MarkupStaticCustomEncode("a", markupCustomArray));
            Assert.Equal("b", _markupService.MarkupDynamicCustomEncode("a", markupCustomArray));
        }

        private static PostMention CreatePostMention(string incomingBoardId, int incomingPostId, int? incomingThreadId, bool active)
        {
            return new PostMention()
            {
                IncomingBoardId = incomingBoardId,
                IncomingPostId = incomingPostId,
                IncomingThreadId = incomingThreadId,
                Active = active
            };
        }
    }
}
