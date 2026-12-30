#nullable enable
using System;
using FluentAssertions;
using NUnit.Framework;
using Game.Kernel;

namespace Game.Kernel.EditTests
{
    [TestFixture]
    public class OptionTests
    {
        // ═══════════════════════════════════════════════════════════════
        // Some / None 生成
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Some_ValidValue_IsSomeIsTrue()
        {
            var opt = Option<int>.Some(42);
            opt.IsSome.Should().BeTrue();
            opt.IsNone.Should().BeFalse();
        }

        [Test]
        public void Some_NullValue_ThrowsArgumentNullException()
        {
            Action act = () => Option<string>.Some(null!);
            act.Should().Throw<ArgumentNullException>().WithParameterName("value");
        }

        [Test]
        public void None_IsNoneIsTrue()
        {
            var opt = Option<int>.None;
            opt.IsNone.Should().BeTrue();
            opt.IsSome.Should().BeFalse();
        }

        [Test]
        public void Default_IsEquivalentToNone()
        {
            // default(Option<T>) は None と同義であることを確認
            var defaultOpt = default(Option<string>);
            defaultOpt.Should().Be(Option<string>.None);
            defaultOpt.IsNone.Should().BeTrue();
        }

        // ═══════════════════════════════════════════════════════════════
        // Value
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Value_WhenSome_ReturnsValue()
        {
            var opt = Option<string>.Some("hello");
            opt.Value.Should().Be("hello");
        }

        [Test]
        public void Value_WhenNone_ThrowsInvalidOperationException()
        {
            var opt = Option<string>.None;
            opt.Invoking(o => _ = o.Value)
               .Should().Throw<InvalidOperationException>()
               .WithMessage("*None*");
        }

        // ═══════════════════════════════════════════════════════════════
        // TryGetValue
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void TryGetValue_WhenSome_ReturnsTrueAndValue()
        {
            var opt = Option<int>.Some(99);

            var result = opt.TryGetValue(out var value);

            result.Should().BeTrue();
            value.Should().Be(99);
        }

        [Test]
        public void TryGetValue_WhenNone_ReturnsFalseAndDefault()
        {
            var opt = Option<int>.None;

            var result = opt.TryGetValue(out var value);

            result.Should().BeFalse();
            value.Should().Be(default(int));
        }

        [Test]
        public void TryGetValue_WhenNoneOfRefType_ReturnsFalseAndDefaultNull()
        {
            var opt = Option<string>.None;

            var result = opt.TryGetValue(out var value);

            result.Should().BeFalse();
            value.Should().BeNull();
        }

        // ═══════════════════════════════════════════════════════════════
        // Match
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Match_WhenSome_InvokesSomeBranch()
        {
            var opt = Option<int>.Some(10);

            var result = opt.Match(
                some: v => v * 2,
                none: () => -1);

            result.Should().Be(20);
        }

        [Test]
        public void Match_WhenNone_InvokesNoneBranch()
        {
            var opt = Option<int>.None;

            var result = opt.Match(
                some: v => v * 2,
                none: () => -1);

            result.Should().Be(-1);
        }

        [Test]
        public void Match_NullSomeFunc_ThrowsArgumentNullException()
        {
            var opt = Option<int>.Some(1);
            opt.Invoking(o => o.Match<int>(some: null!, none: () => 0))
               .Should().Throw<ArgumentNullException>().WithParameterName("some");
        }

        [Test]
        public void Match_NullNoneFunc_ThrowsArgumentNullException()
        {
            var opt = Option<int>.None;
            opt.Invoking(o => o.Match<int>(some: v => v, none: null!))
               .Should().Throw<ArgumentNullException>().WithParameterName("none");
        }

        [Test]
        public void Match_WhenSome_DoesNotInvokeNoneBranch()
        {
            var noneCalled = false;
            var opt = Option<int>.Some(1);

            opt.Match(
                some: v => v,
                none: () => { noneCalled = true; return 0; });

            noneCalled.Should().BeFalse();
        }

        [Test]
        public void Match_WhenNone_DoesNotInvokeSomeBranch()
        {
            var someCalled = false;
            var opt = Option<int>.None;

            opt.Match(
                some: v => { someCalled = true; return v; },
                none: () => 0);

            someCalled.Should().BeFalse();
        }

        // ═══════════════════════════════════════════════════════════════
        // Or
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Or_WhenSome_ReturnsOriginalValue()
        {
            var opt = Option<string>.Some("original");
            opt.Or("fallback").Should().Be("original");
        }

        [Test]
        public void Or_WhenNone_ReturnsFallback()
        {
            var opt = Option<string>.None;
            opt.Or("fallback").Should().Be("fallback");
        }

        [Test]
        public void Or_NullFallback_ThrowsArgumentNullException()
        {
            var opt = Option<string>.None;
            opt.Invoking(o => o.Or(null!))
               .Should().Throw<ArgumentNullException>().WithParameterName("fallback");
        }

        [Test]
        public void Or_WhenSome_NullFallbackStillThrows()
        {
            // Some であっても fallback に null を渡すと例外（事前検証）
            var opt = Option<string>.Some("value");
            opt.Invoking(o => o.Or(null!))
               .Should().Throw<ArgumentNullException>();
        }

        // ═══════════════════════════════════════════════════════════════
        // OrElse
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void OrElse_WhenSome_ReturnsOriginalValueAndFactoryIsNotCalled()
        {
            var factoryCalled = false;
            var opt = Option<string>.Some("original");

            var result = opt.OrElse(() => { factoryCalled = true; return "fallback"; });

            result.Should().Be("original");
            factoryCalled.Should().BeFalse("Some の場合 factory は呼ばれない");
        }

        [Test]
        public void OrElse_WhenNone_InvokesFactoryAndReturnsResult()
        {
            var opt = Option<string>.None;

            var result = opt.OrElse(() => "generated");

            result.Should().Be("generated");
        }

        [Test]
        public void OrElse_NullFactory_ThrowsArgumentNullException()
        {
            var opt = Option<string>.None;
            opt.Invoking(o => o.OrElse(null!))
               .Should().Throw<ArgumentNullException>().WithParameterName("fallbackFactory");
        }

        [Test]
        public void OrElse_FactoryReturnsNull_ThrowsInvalidOperationException()
        {
            var opt = Option<string>.None;
            opt.Invoking(o => o.OrElse(() => null!))
               .Should().Throw<InvalidOperationException>()
               .WithMessage("*null*");
        }

        // ═══════════════════════════════════════════════════════════════
        // Equals / == / !=
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Equals_TwoSomeWithSameValue_AreEqual()
        {
            var a = Option<int>.Some(42);
            var b = Option<int>.Some(42);
            a.Should().Be(b);
            (a == b).Should().BeTrue();
            (a != b).Should().BeFalse();
        }

        [Test]
        public void Equals_TwoSomeWithDifferentValues_AreNotEqual()
        {
            var a = Option<int>.Some(1);
            var b = Option<int>.Some(2);
            a.Should().NotBe(b);
            (a == b).Should().BeFalse();
            (a != b).Should().BeTrue();
        }

        [Test]
        public void Equals_TwoNone_AreEqual()
        {
            var a = Option<string>.None;
            var b = Option<string>.None;
            a.Should().Be(b);
            (a == b).Should().BeTrue();
        }

        [Test]
        public void Equals_SomeAndNone_AreNotEqual()
        {
            var some = Option<int>.Some(0);
            var none = Option<int>.None;
            some.Should().NotBe(none);
            (some == none).Should().BeFalse();
            (some != none).Should().BeTrue();
        }

        [Test]
        public void Equals_BoxedObject_SameValue_IsEqual()
        {
            var opt = Option<int>.Some(7);
            object boxed = Option<int>.Some(7);
            opt.Equals(boxed).Should().BeTrue();
        }

        [Test]
        public void Equals_BoxedObject_DifferentType_IsFalse()
        {
            var opt = Option<int>.Some(7);
            opt.Equals("not an Option").Should().BeFalse();
        }

        // ═══════════════════════════════════════════════════════════════
        // GetHashCode
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void GetHashCode_TwoNone_HaveSameHashCode()
        {
            Option<string>.None.GetHashCode()
                .Should().Be(Option<string>.None.GetHashCode());
        }

        [Test]
        public void GetHashCode_TwoSomeWithSameValue_HaveSameHashCode()
        {
            Option<int>.Some(99).GetHashCode()
                .Should().Be(Option<int>.Some(99).GetHashCode());
        }

        [Test]
        public void GetHashCode_NoneIsZero()
        {
            Option<int>.None.GetHashCode().Should().Be(0);
        }

        // ═══════════════════════════════════════════════════════════════
        // ToString
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void ToString_WhenSome_ContainsValue()
        {
            Option<int>.Some(42).ToString().Should().Be("Some(42)");
        }

        [Test]
        public void ToString_WhenNone_IsNone()
        {
            Option<int>.None.ToString().Should().Be("None");
        }

        // ═══════════════════════════════════════════════════════════════
        // 型パラメータ別の基本動作
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Some_WithValueType_WorksCorrectly()
        {
            var opt = Option<double>.Some(3.14);
            opt.IsSome.Should().BeTrue();
            opt.Value.Should().BeApproximately(3.14, 1e-10);
        }

        [Test]
        public void Some_WithStructType_WorksCorrectly()
        {
            var opt = Option<(int x, int y)>.Some((1, 2));
            opt.IsSome.Should().BeTrue();
            opt.Value.Should().Be((1, 2));
        }

        [Test]
        public void Some_WithReferenceType_WorksCorrectly()
        {
            var list = new System.Collections.Generic.List<int> { 1, 2, 3 };
            var opt = Option<System.Collections.Generic.List<int>>.Some(list);
            opt.Value.Should().BeSameAs(list);
        }

        // ═══════════════════════════════════════════════════════════════
        // 統合シナリオ
        // ═══════════════════════════════════════════════════════════════

        [Test]
        public void Scenario_FindInDictionary_WhenFound_ReturnsSome()
        {
            // 辞書検索を Option でラップする典型的な使い方
            var dict = new System.Collections.Generic.Dictionary<string, int>
            {
                { "apple", 100 }
            };

            Option<int> Find(string key) =>
                dict.TryGetValue(key, out var v) ? Option<int>.Some(v) : Option<int>.None;

            var result = Find("apple");
            result.IsSome.Should().BeTrue();
            result.Value.Should().Be(100);
        }

        [Test]
        public void Scenario_FindInDictionary_WhenNotFound_ReturnsNone()
        {
            var dict = new System.Collections.Generic.Dictionary<string, int>();

            Option<int> Find(string key) =>
                dict.TryGetValue(key, out var v) ? Option<int>.Some(v) : Option<int>.None;

            var result = Find("missing");
            result.IsNone.Should().BeTrue();
            result.Or(0).Should().Be(0);
        }

        [Test]
        public void Scenario_ChainedMatch_TransformsValue()
        {
            var opt = Option<string>.Some("hello");

            var length = opt.Match(
                some: s => Option<int>.Some(s.Length),
                none: () => Option<int>.None);

            length.IsSome.Should().BeTrue();
            length.Value.Should().Be(5);
        }

        [Test]
        public void Scenario_ChainedMatch_PropagatesNone()
        {
            var opt = Option<string>.None;

            var length = opt.Match(
                some: s => Option<int>.Some(s.Length),
                none: () => Option<int>.None);

            length.IsNone.Should().BeTrue();
        }
    }
}