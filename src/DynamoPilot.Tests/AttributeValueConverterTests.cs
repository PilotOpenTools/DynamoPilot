using System;
using System.Globalization;
using DynamoPilot.Data.Attributes;
using Xunit;

namespace DynamoPilot.Tests
{
    public class AttributeValueConverterTests
    {
        [Fact]
        public void TryToLong_ConvertsIntegerLikeValues()
        {
            Assert.False(AttributeValueConverter.TryToLong(null, out _));

            Assert.True(AttributeValueConverter.TryToLong(42L, out var fromLong));
            Assert.Equal(42L, fromLong);

            Assert.True(AttributeValueConverter.TryToLong(7, out var fromInt));
            Assert.Equal(7L, fromInt);

            Assert.True(AttributeValueConverter.TryToLong((short)3, out var fromShort));
            Assert.Equal(3L, fromShort);

            Assert.True(AttributeValueConverter.TryToLong((byte)4, out var fromByte));
            Assert.Equal(4L, fromByte);

            Assert.True(AttributeValueConverter.TryToLong(true, out var fromTrue));
            Assert.Equal(1L, fromTrue);

            Assert.True(AttributeValueConverter.TryToLong(false, out var fromFalse));
            Assert.Equal(0L, fromFalse);

            Assert.True(AttributeValueConverter.TryToLong(4.6d, out var fromDouble));
            Assert.Equal(5L, fromDouble);

            Assert.True(AttributeValueConverter.TryToLong(2.2f, out var fromFloat));
            Assert.Equal(2L, fromFloat);

            Assert.True(AttributeValueConverter.TryToLong(3.7m, out var fromDecimal));
            Assert.Equal(4L, fromDecimal);

            Assert.True(AttributeValueConverter.TryToLong("42", out var fromString));
            Assert.Equal(42L, fromString);

            Assert.True(AttributeValueConverter.TryToLong("4.6", out var fromFractionString));
            Assert.Equal(5L, fromFractionString);
        }

        [Fact]
        public void TryToLong_RejectsNonNumericValues()
        {
            Assert.False(AttributeValueConverter.TryToLong("abc", out var result));
            Assert.Equal(0L, result);

            Assert.False(AttributeValueConverter.TryToLong(new object(), out _));
        }

        [Fact]
        public void TryToInt_ChecksRange()
        {
            Assert.False(AttributeValueConverter.TryToInt(null, out _));

            Assert.True(AttributeValueConverter.TryToInt(42L, out var value));
            Assert.Equal(42, value);

            Assert.True(AttributeValueConverter.TryToInt("12", out var fromString));
            Assert.Equal(12, fromString);

            Assert.False(AttributeValueConverter.TryToInt(long.MaxValue, out var overflow));
            Assert.Equal(0, overflow);
        }

        [Fact]
        public void TryToDouble_ConvertsValues()
        {
            Assert.False(AttributeValueConverter.TryToDouble(null, out _));

            Assert.True(AttributeValueConverter.TryToDouble(1.5d, out var fromDouble));
            Assert.Equal(1.5d, fromDouble);

            Assert.True(AttributeValueConverter.TryToDouble(2.25f, out var fromFloat));
            Assert.Equal(2.25d, fromFloat);

            Assert.True(AttributeValueConverter.TryToDouble(3L, out var fromLong));
            Assert.Equal(3d, fromLong);

            Assert.True(AttributeValueConverter.TryToDouble(4, out var fromInt));
            Assert.Equal(4d, fromInt);

            Assert.True(AttributeValueConverter.TryToDouble(1.25m, out var fromDecimal));
            Assert.Equal(1.25d, fromDecimal);

            Assert.True(AttributeValueConverter.TryToDouble(true, out var fromBool));
            Assert.Equal(1d, fromBool);

            Assert.True(AttributeValueConverter.TryToDouble("1.5", out var fromString));
            Assert.Equal(1.5d, fromString);

            Assert.False(AttributeValueConverter.TryToDouble("abc", out _));
            Assert.False(AttributeValueConverter.TryToDouble(new object(), out _));
        }

        [Fact]
        public void TryToDecimal_ConvertsValues()
        {
            Assert.False(AttributeValueConverter.TryToDecimal(null, out _));

            Assert.True(AttributeValueConverter.TryToDecimal(1.25m, out var fromDecimal));
            Assert.Equal(1.25m, fromDecimal);

            Assert.True(AttributeValueConverter.TryToDecimal(2.5d, out var fromDouble));
            Assert.Equal(2.5m, fromDouble);

            Assert.True(AttributeValueConverter.TryToDecimal(3.5f, out var fromFloat));
            Assert.Equal(3.5m, fromFloat);

            Assert.True(AttributeValueConverter.TryToDecimal(4L, out var fromLong));
            Assert.Equal(4m, fromLong);

            Assert.True(AttributeValueConverter.TryToDecimal(5, out var fromInt));
            Assert.Equal(5m, fromInt);

            Assert.True(AttributeValueConverter.TryToDecimal("1.25", out var fromString));
            Assert.Equal(1.25m, fromString);

            Assert.False(AttributeValueConverter.TryToDecimal("abc", out _));
            Assert.False(AttributeValueConverter.TryToDecimal(new object(), out _));
        }

        [Fact]
        public void TryToDateTime_ConvertsValues()
        {
            Assert.False(AttributeValueConverter.TryToDateTime(null, out _));

            var date = new DateTime(2024, 5, 6, 7, 8, 9, DateTimeKind.Utc);
            Assert.True(AttributeValueConverter.TryToDateTime(date, out var fromDate));
            Assert.Equal(date, fromDate);

            Assert.True(AttributeValueConverter.TryToDateTime("2020-01-02", out var fromString));
            Assert.Equal(new DateTime(2020, 1, 2), fromString);

            Assert.False(AttributeValueConverter.TryToDateTime("not a date", out _));
            Assert.False(AttributeValueConverter.TryToDateTime(new object(), out _));
        }

        [Fact]
        public void TryToGuid_ConvertsValues()
        {
            Assert.False(AttributeValueConverter.TryToGuid(null, out _));

            var guid = Guid.NewGuid();
            Assert.True(AttributeValueConverter.TryToGuid(guid, out var fromGuid));
            Assert.Equal(guid, fromGuid);

            Assert.True(AttributeValueConverter.TryToGuid(guid.ToString(), out var fromString));
            Assert.Equal(guid, fromString);

            Assert.False(AttributeValueConverter.TryToGuid("not a guid", out _));
            Assert.False(AttributeValueConverter.TryToGuid(42, out _));
        }

        [Fact]
        public void TryToBool_ConvertsValues()
        {
            Assert.False(AttributeValueConverter.TryToBool(null, out _));

            Assert.True(AttributeValueConverter.TryToBool(true, out var fromTrue));
            Assert.True(fromTrue);

            Assert.True(AttributeValueConverter.TryToBool(false, out var fromFalse));
            Assert.False(fromFalse);

            Assert.True(AttributeValueConverter.TryToBool(1L, out var fromLong));
            Assert.True(fromLong);

            Assert.True(AttributeValueConverter.TryToBool(0L, out var fromZeroLong));
            Assert.False(fromZeroLong);

            Assert.True(AttributeValueConverter.TryToBool(5, out var fromInt));
            Assert.True(fromInt);

            Assert.True(AttributeValueConverter.TryToBool(0.5d, out var fromDouble));
            Assert.True(fromDouble);

            Assert.True(AttributeValueConverter.TryToBool(0d, out var fromZeroDouble));
            Assert.False(fromZeroDouble);

            Assert.True(AttributeValueConverter.TryToBool("true", out var fromStringTrue));
            Assert.True(fromStringTrue);

            Assert.True(AttributeValueConverter.TryToBool("False", out var fromStringFalse));
            Assert.False(fromStringFalse);

            Assert.True(AttributeValueConverter.TryToBool("1", out var fromStringOne));
            Assert.True(fromStringOne);

            Assert.True(AttributeValueConverter.TryToBool("0", out var fromStringZero));
            Assert.False(fromStringZero);

            Assert.False(AttributeValueConverter.TryToBool("yes", out _));
            Assert.False(AttributeValueConverter.TryToBool(new object(), out _));
        }

        [Fact]
        public void IsArrayLike_DetectsCollectionsButNotStrings()
        {
            Assert.True(AttributeValueConverter.IsArrayLike(new object[] { 1 }));
            Assert.True(AttributeValueConverter.IsArrayLike(new[] { "a" }));
            Assert.False(AttributeValueConverter.IsArrayLike("abc"));
            Assert.False(AttributeValueConverter.IsArrayLike(42));
            Assert.False(AttributeValueConverter.IsArrayLike(null));
        }

        [Fact]
        public void ToIntArray_ConvertsAndSkipsNonNumericItems()
        {
            var direct = new[] { 1, 2 };
            Assert.Same(direct, AttributeValueConverter.ToIntArray(direct));

            Assert.Equal(new[] { 1, 2, 4 }, AttributeValueConverter.ToIntArray(new object[] { 1L, "2", 3.9d }));
            Assert.Equal(new[] { 1 }, AttributeValueConverter.ToIntArray(new object[] { "x", 1L }));
            Assert.Empty(AttributeValueConverter.ToIntArray("abc"));
            Assert.Empty(AttributeValueConverter.ToIntArray(null));
        }

        [Fact]
        public void ToStringArray_ConvertsValues()
        {
            var direct = new[] { "a", "b" };
            Assert.Same(direct, AttributeValueConverter.ToStringArray(direct));

            var converted = AttributeValueConverter.ToStringArray(new object[] { 1L, 2.5d, true, null });
            Assert.Equal(new[] { "1", "2.5", "true", null }, converted);
            Assert.Empty(AttributeValueConverter.ToStringArray(null));
        }

        [Fact]
        public void AllItemsIntLike_RequiresAtLeastOneNumericItem()
        {
            Assert.True(AttributeValueConverter.AllItemsIntLike(new object[] { 1L, "2" }));
            Assert.False(AttributeValueConverter.AllItemsIntLike(new object[] { 1L, "x" }));
            Assert.False(AttributeValueConverter.AllItemsIntLike(new object[0]));
            Assert.False(AttributeValueConverter.AllItemsIntLike("123"));
            Assert.False(AttributeValueConverter.AllItemsIntLike(null));
        }

        [Fact]
        public void ToStr_FormatsUsingInvariantCulture()
        {
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

                Assert.Null(AttributeValueConverter.ToStr(null));
                Assert.Equal("s", AttributeValueConverter.ToStr("s"));
                Assert.Equal("1.5", AttributeValueConverter.ToStr(1.5d));
                Assert.Equal("2.5", AttributeValueConverter.ToStr(2.5f));
                Assert.Equal("3.25", AttributeValueConverter.ToStr(3.25m));
                Assert.Equal("true", AttributeValueConverter.ToStr(true));
                Assert.Equal("false", AttributeValueConverter.ToStr(false));
                Assert.Equal("7", AttributeValueConverter.ToStr(7L));

                var date = new DateTime(2024, 5, 6, 7, 8, 9, DateTimeKind.Utc);
                Assert.Equal(date.ToString("o", CultureInfo.InvariantCulture), AttributeValueConverter.ToStr(date));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }
}
