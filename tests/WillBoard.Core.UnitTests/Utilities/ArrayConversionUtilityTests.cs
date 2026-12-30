using System;
using System.Collections.Generic;
using System.Text.Json;
using WillBoard.Core.Classes;
using WillBoard.Core.Utilities;
using Xunit;

namespace WillBoard.Core.UnitTests.Utilities
{
    public class ArrayConversionUtilityTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Deserialize_NullOrEmptyValue_ReturnsEmptyArray(string? value)
        {
            Assert.Empty(ArrayConversionUtility.DeserializeString(value));
            Assert.Empty(ArrayConversionUtility.DeserializeUInt32(value));
            Assert.Empty(ArrayConversionUtility.DeserializeUInt128(value));
            Assert.Empty(ArrayConversionUtility.DeserializeBlockList(value));
            Assert.Empty(ArrayConversionUtility.DeserializeCssTheme(value));
            Assert.Empty(ArrayConversionUtility.DeserializeMarkupCustom(value));
        }

        [Theory]
        [InlineData("[")]
        [InlineData("{}")]
        [InlineData("a,b")]
        public void Deserialize_InvalidJsonArray_Throws(string value)
        {
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeString(value));
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeUInt32(value));
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeUInt128(value));
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeBlockList(value));
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeCssTheme(value));
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeMarkupCustom(value));
        }

        [Theory]
        [InlineData(new string[] { }, "[]")]
        [InlineData(new string[] { "a", "", "B c" }, "[\"a\",\"\",\"B c\"]")]
        public void String_ConvertsInBothDirections(string[] valueArray, string json)
        {
            Assert.Equal(json, ArrayConversionUtility.SerializeString(valueArray));
            Assert.Equal(valueArray, ArrayConversionUtility.DeserializeString(json));
        }

        [Theory]
        [InlineData(new uint[] { }, "[]")]
        [InlineData(new uint[] { 0u, 16909060u, uint.MaxValue }, "[0,16909060,4294967295]")]
        public void UInt32_ConvertsInBothDirections(uint[] valueArray, string json)
        {
            Assert.Equal(json, ArrayConversionUtility.SerializeUInt32(valueArray));
            Assert.Equal(valueArray, ArrayConversionUtility.DeserializeUInt32(json));
        }

        [Theory]
        [InlineData("[-1]")]
        [InlineData("[4294967296]")]
        public void DeserializeUInt32_NumberOutOfRange_Throws(string value)
        {
            Assert.Throws<JsonException>(() => ArrayConversionUtility.DeserializeUInt32(value));
        }

        [Fact]
        public void UInt128_ConvertsInBothDirections()
        {
            var valueArray = new UInt128[] { UInt128.Zero, UInt128.One, UInt128.MaxValue };
            var json = "[0,1,340282366920938463463374607431768211455]";

            Assert.Equal(json, ArrayConversionUtility.SerializeUInt128(valueArray));
            Assert.Equal(valueArray, ArrayConversionUtility.DeserializeUInt128(json));
        }

        [Fact]
        public void BlockList_ConvertsInBothDirections()
        {
            var blockList = new BlockList()
            {
                Address = "https://example.com/{0}",
                HeaderDictionary = new Dictionary<string, string>() { { "X-Key", "value" } },
                ResponseCollection = new string[] { "yes", "listed" }
            };
            var json = "[{\"address\":\"https://example.com/{0}\",\"headerDictionary\":{\"X-Key\":\"value\"},\"responseCollection\":[\"yes\",\"listed\"]}]";

            Assert.Equal(json, ArrayConversionUtility.SerializeBlockList(new BlockList[] { blockList }));

            var result = Assert.Single(ArrayConversionUtility.DeserializeBlockList(json));
            Assert.Equal(blockList.Address, result.Address);
            Assert.Equal(blockList.HeaderDictionary, result.HeaderDictionary);
            Assert.Equal(blockList.ResponseCollection, result.ResponseCollection);
        }

        [Fact]
        public void CssTheme_ConvertsInBothDirections()
        {
            var cssTheme = new CssTheme() { ThemeId = "dark", Name = "Dark", Path = "/css/dark.css" };
            var json = "[{\"themeId\":\"dark\",\"name\":\"Dark\",\"path\":\"/css/dark.css\"}]";

            Assert.Equal(json, ArrayConversionUtility.SerializeCssTheme(new CssTheme[] { cssTheme }));

            var result = Assert.Single(ArrayConversionUtility.DeserializeCssTheme(json));
            Assert.Equal(cssTheme.ThemeId, result.ThemeId);
            Assert.Equal(cssTheme.Name, result.Name);
            Assert.Equal(cssTheme.Path, result.Path);
        }

        [Fact]
        public void MarkupCustom_ConvertsInBothDirections()
        {
            var markupCustom = new MarkupCustom() { Pattern = "a", Replacement = "b" };
            var json = "[{\"pattern\":\"a\",\"replacement\":\"b\"}]";

            Assert.Equal(json, ArrayConversionUtility.SerializeMarkupCustom(new MarkupCustom[] { markupCustom }));

            var result = Assert.Single(ArrayConversionUtility.DeserializeMarkupCustom(json));
            Assert.Equal(markupCustom.Pattern, result.Pattern);
            Assert.Equal(markupCustom.Replacement, result.Replacement);
        }

        [Fact]
        public void Serialize_NullProperties_AreWritten()
        {
            Assert.Equal("[{\"address\":null,\"headerDictionary\":null,\"responseCollection\":null}]", ArrayConversionUtility.SerializeBlockList(new BlockList[] { new BlockList() }));
            Assert.Equal("[{\"themeId\":null,\"name\":\"Dark\",\"path\":null}]", ArrayConversionUtility.SerializeCssTheme(new CssTheme[] { new CssTheme() { Name = "Dark" } }));
            Assert.Equal("[{\"pattern\":\"a\",\"replacement\":null}]", ArrayConversionUtility.SerializeMarkupCustom(new MarkupCustom[] { new MarkupCustom() { Pattern = "a" } }));
        }
    }
}
