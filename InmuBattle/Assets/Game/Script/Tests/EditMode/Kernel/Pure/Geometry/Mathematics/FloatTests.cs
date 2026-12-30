#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Float2
    // ================================================================

    [TestFixture]
    public class Float2Tests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・定数
        // ──────────────────────────────────────────────────────────────

        [Test] public void Zero_は_0_0() => Float2.Zero.Should().Be(new Float2(0, 0));
        [Test] public void One_は_1_1()  => Float2.One .Should().Be(new Float2(1, 1));

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y) = new Float2(3f, 4f);
            x.Should().BeApproximately(3f, Eps);
            y.Should().BeApproximately(4f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test] public void Equals_同じ値はtrue()  => new Float2(1, 2).Should().Be(new Float2(1, 2));
        [Test] public void Equals_異なる値はfalse() => new Float2(1, 2).Should().NotBe(new Float2(1, 3));

        [Test]
        public void ApproximatelyEquals_Epsilon内はtrue()
        {
            var a = new Float2(1f, 2f);
            var b = new Float2(1f + 5e-7f, 2f - 5e-7f);
            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_Epsilon超はfalse()
        {
            var a = new Float2(1f, 2f);
            var b = new Float2(1f + 1e-5f, 2f);
            a.ApproximatelyEquals(b).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 四則演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Add_加算()
        {
            var r = new Float2(1, 2) + new Float2(3, 4);
            r.Should().Be(new Float2(4, 6));
        }

        [Test]
        public void Sub_減算()
        {
            var r = new Float2(5, 7) - new Float2(2, 3);
            r.Should().Be(new Float2(3, 4));
        }

        [Test]
        public void Mul_スカラー倍()
        {
            var r = new Float2(2, 3) * 2f;
            r.Should().Be(new Float2(4, 6));
        }

        [Test]
        public void Mul_スカラー倍_交換法則()
        {
            (2f * new Float2(2, 3)).Should().Be(new Float2(2, 3) * 2f);
        }

        [Test]
        public void Div_スカラー除算()
        {
            var r = new Float2(4, 6) / 2f;
            r.Should().Be(new Float2(2, 3));
        }

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = new Float2(1, 2) / 0f; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Negate_符号反転()
        {
            (-new Float2(1, -2)).Should().Be(new Float2(-1, 2));
        }

        [Test]
        public void Scale_要素積()
        {
            Float2.Scale(new Float2(2, 3), new Float2(4, 5)).Should().Be(new Float2(8, 15));
        }

        [Test]
        public void Min_要素ごとの最小値()
        {
            Float2.Min(new Float2(1, 5), new Float2(3, 2)).Should().Be(new Float2(1, 2));
        }

        [Test]
        public void Max_要素ごとの最大値()
        {
            Float2.Max(new Float2(1, 5), new Float2(3, 2)).Should().Be(new Float2(3, 5));
        }

        // ──────────────────────────────────────────────────────────────
        // 内積・外積
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Dot_内積()
        {
            Float2.Dot(new Float2(1, 2), new Float2(3, 4))
                .Should().BeApproximately(11f, Eps);
        }

        [Test]
        public void Dot_直交ベクトルは0()
        {
            Float2.Dot(new Float2(1, 0), new Float2(0, 1))
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Cross_外積Z成分()
        {
            Float2.Cross(new Float2(1, 0), new Float2(0, 1))
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Cross_反対方向は負()
        {
            Float2.Cross(new Float2(0, 1), new Float2(1, 0))
                .Should().BeApproximately(-1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 正規化
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Normalized_長さが1になる()
        {
            new Float2(3, 4).Normalized.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_方向を保つ()
        {
            var n = new Float2(3, 0).Normalized;
            n.x.Should().BeApproximately(1f, Eps);
            n.y.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Normalized_ゼロベクトルはゼロベクトルを返す()
        {
            Float2.Zero.Normalized.Should().Be(Float2.Zero);
        }

        [Test]
        public void Perpendicular_90度回転()
        {
            var p = new Float2(1, 0).Perpendicular;
            p.Should().Be(new Float2(0, 1));
        }

        // ──────────────────────────────────────────────────────────────
        // Magnitude
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Magnitude_3_4の長さは5()
        {
            new Float2(3, 4).Magnitude.Should().BeApproximately(5f, Eps);
        }

        [Test]
        public void MagnitudeSquared_3_4の二乗は25()
        {
            new Float2(3, 4).MagnitudeSquared.Should().BeApproximately(25f, Eps);
        }

        [Test]
        public void IsZero_ゼロベクトルはtrue()  => Float2.Zero.IsZero.Should().BeTrue();
        [Test]
        public void IsZero_非ゼロベクトルはfalse() => new Float2(1, 0).IsZero.Should().BeFalse();

        [Test]
        public void IsFinite_有限値はtrue()
        {
            new Float2(1f, 2f).IsFinite.Should().BeTrue();
        }

        [Test]
        public void IsFinite_Nanはfalse()
        {
            new Float2(float.NaN, 0f).IsFinite.Should().BeFalse();
        }

        [Test]
        public void IsFinite_Infはfalse()
        {
            new Float2(float.PositiveInfinity, 0f).IsFinite.Should().BeFalse();
        }

        [Test]
        public void ClampMagnitude_長さがmax以下ならそのまま()
        {
            var v = new Float2(1, 0);
            v.ClampMagnitude(5f).Should().Be(v);
        }

        [Test]
        public void ClampMagnitude_長さをmaxに制限する()
        {
            var v = new Float2(3, 4); // 長さ5
            var c = v.ClampMagnitude(2f);
            c.Magnitude.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void ClampMagnitude_負のmaxは例外()
        {
            Action act = () => new Float2(1, 0).ClampMagnitude(-1f);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        // ──────────────────────────────────────────────────────────────
        // 距離
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Distance_ユークリッド距離()
        {
            Float2.Distance(new Float2(0, 0), new Float2(3, 4))
                .Should().BeApproximately(5f, Eps);
        }

        [Test]
        public void SquaredDistance_二乗距離()
        {
            Float2.SquaredDistance(new Float2(0, 0), new Float2(3, 4))
                .Should().BeApproximately(25f, Eps);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            Float2.ManhattanDistance(new Float2(0, 0), new Float2(3, 4))
                .Should().BeApproximately(7f, Eps);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            Float2.ChebyshevDistance(new Float2(0, 0), new Float2(3, 4))
                .Should().BeApproximately(4f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 補間
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            Float2.Lerp(new Float2(0, 0), new Float2(2, 4), 0f)
                .Should().Be(new Float2(0, 0));
        }

        [Test]
        public void Lerp_t1はb()
        {
            Float2.Lerp(new Float2(0, 0), new Float2(2, 4), 1f)
                .Should().Be(new Float2(2, 4));
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Float2.Lerp(new Float2(0, 0), new Float2(2, 4), 0.5f);
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaで目標に到達する()
        {
            var r = Float2.MoveTowards(new Float2(0, 0), new Float2(3, 4), 5f);
            r.x.Should().BeApproximately(3f, Eps);
            r.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaが小さい場合は途中で止まる()
        {
            var r = Float2.MoveTowards(new Float2(0, 0), new Float2(3, 4), 2.5f);
            r.Magnitude.Should().BeApproximately(2.5f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 角度
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Angle_直交ベクトルはπ_2()
        {
            Float2.Angle(new Float2(1, 0), new Float2(0, 1))
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Angle_同じ方向は0()
        {
            Float2.Angle(new Float2(1, 0), new Float2(1, 0))
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void SignedAngle_反時計回りは正()
        {
            Float2.SignedAngle(new Float2(1, 0), new Float2(0, 1))
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void SignedAngle_時計回りは負()
        {
            Float2.SignedAngle(new Float2(1, 0), new Float2(0, -1))
                .Should().BeApproximately(-MathF.PI / 2f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Reflect
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Reflect_水平面への反射()
        {
            var r = Float2.Reflect(new Float2(1, -1), new Float2(0, 1));
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToInt2_切り捨て変換()
        {
            new Float2(3.9f, 4.1f).ToInt2().Should().Be(new Int2(3, 4));
        }

        [Test]
        public void ToString_フォーマット確認()
        {
            new Float2(1f, 2f).ToString().Should().Be("(1, 2)");
        }
    }

    // ================================================================
    // Float3
    // ================================================================

    [TestFixture]
    public class Float3Tests
    {
        private const float Eps = 1e-5f;

        [Test] public void Zero_は_0_0_0() => Float3.Zero.Should().Be(new Float3(0, 0, 0));
        [Test] public void One_は_1_1_1()  => Float3.One .Should().Be(new Float3(1, 1, 1));

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y, z) = new Float3(1f, 2f, 3f);
            x.Should().BeApproximately(1f, Eps);
            y.Should().BeApproximately(2f, Eps);
            z.Should().BeApproximately(3f, Eps);
        }

        [Test] public void Add_加算() => (new Float3(1,2,3)+new Float3(4,5,6)).Should().Be(new Float3(5,7,9));
        [Test] public void Sub_減算() => (new Float3(5,7,9)-new Float3(1,2,3)).Should().Be(new Float3(4,5,6));
        [Test] public void Mul_スカラー倍() => (new Float3(1,2,3)*2f).Should().Be(new Float3(2,4,6));
        [Test] public void Negate_符号反転() => (-new Float3(1,-2,3)).Should().Be(new Float3(-1,2,-3));

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = new Float3(1,2,3) / 0f; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Dot_内積()
        {
            Float3.Dot(new Float3(1,2,3), new Float3(4,5,6))
                .Should().BeApproximately(32f, Eps);
        }

        [Test]
        public void Cross_外積_右手系()
        {
            var r = Float3.Cross(new Float3(1,0,0), new Float3(0,1,0));
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_長さが1になる()
        {
            new Float3(1,2,3).Normalized.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_ゼロベクトルはゼロを返す()
        {
            Float3.Zero.Normalized.Should().Be(Float3.Zero);
        }

        [Test]
        public void Magnitude_1_2_2の長さは3()
        {
            new Float3(1,2,2).Magnitude.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void IsZero_ゼロはtrue()  => Float3.Zero.IsZero.Should().BeTrue();
        [Test]
        public void IsZero_非ゼロはfalse() => new Float3(1,0,0).IsZero.Should().BeFalse();

        [Test]
        public void ClampMagnitude_上限を超える場合に制限される()
        {
            new Float3(1,2,2).ClampMagnitude(1f).Magnitude  // 元の長さ3
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ClampMagnitude_負のmaxは例外()
        {
            Action act = () => new Float3(1,0,0).ClampMagnitude(-1f);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void Distance_ユークリッド距離()
        {
            Float3.Distance(Float3.Zero, new Float3(1,2,2))
                .Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            Float3.ManhattanDistance(Float3.Zero, new Float3(1,2,3))
                .Should().BeApproximately(6f, Eps);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            Float3.ChebyshevDistance(Float3.Zero, new Float3(1,2,3))
                .Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Float3.Lerp(Float3.Zero, new Float3(2,4,6), 0.5f);
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Angle_直交ベクトルはπ_2()
        {
            Float3.Angle(new Float3(1,0,0), new Float3(0,1,0))
                .Should().BeApproximately(MathF.PI/2f, Eps);
        }

        [Test]
        public void Reflect_水平面への反射()
        {
            var r = Float3.Reflect(new Float3(1,-1,0), new Float3(0,1,0));
            r.x.Should().BeApproximately( 1f, Eps);
            r.y.Should().BeApproximately( 1f, Eps);
            r.z.Should().BeApproximately( 0f, Eps);
        }

        [Test]
        public void ToFloat2XY_XY成分を取り出す()
        {
            new Float3(1,2,3).ToFloat2XY().Should().Be(new Float2(1,2));
        }

        [Test]
        public void ToFloat2XZ_XZ成分を取り出す()
        {
            new Float3(1,2,3).ToFloat2XZ().Should().Be(new Float2(1,3));
        }
    }

    // ================================================================
    // Float4
    // ================================================================

    [TestFixture]
    public class Float4Tests
    {
        private const float Eps = 1e-5f;

        [Test] public void Zero_は_0_0_0_0() => Float4.Zero.Should().Be(new Float4(0,0,0,0));
        [Test] public void One_は_1_1_1_1()  => Float4.One .Should().Be(new Float4(1,1,1,1));

        [Test]
        public void Constructor_Float3からwデフォルト1()
        {
            var v = new Float4(new Float3(1,2,3));
            v.x.Should().BeApproximately(1f, Eps);
            v.y.Should().BeApproximately(2f, Eps);
            v.z.Should().BeApproximately(3f, Eps);
            v.w.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x,y,z,w) = new Float4(1,2,3,4);
            x.Should().BeApproximately(1f,Eps);
            y.Should().BeApproximately(2f,Eps);
            z.Should().BeApproximately(3f,Eps);
            w.Should().BeApproximately(4f,Eps);
        }

        [Test] public void Add_加算() => (new Float4(1,2,3,4)+new Float4(1,1,1,1)).Should().Be(new Float4(2,3,4,5));
        [Test] public void Sub_減算() => (new Float4(2,3,4,5)-new Float4(1,1,1,1)).Should().Be(new Float4(1,2,3,4));
        [Test] public void Mul_スカラー倍() => (new Float4(1,2,3,4)*2f).Should().Be(new Float4(2,4,6,8));
        [Test] public void Negate_符号反転() => (-new Float4(1,-2,3,-4)).Should().Be(new Float4(-1,2,-3,4));

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = new Float4(1,2,3,4) / 0f; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Dot_内積()
        {
            Float4.Dot(new Float4(1,2,3,4), new Float4(1,1,1,1))
                .Should().BeApproximately(10f, Eps);
        }

        [Test]
        public void Normalized_長さが1になる()
        {
            new Float4(1,2,3,4).Normalized.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_ゼロベクトルはゼロを返す()
        {
            Float4.Zero.Normalized.Should().Be(Float4.Zero);
        }

        [Test]
        public void IsZero_ゼロはtrue()  => Float4.Zero.IsZero.Should().BeTrue();
        [Test]
        public void IsZero_非ゼロはfalse() => new Float4(1,0,0,0).IsZero.Should().BeFalse();

        [Test]
        public void IsFinite_NaNはfalse()
        {
            new Float4(float.NaN,0,0,0).IsFinite.Should().BeFalse();
        }

        [Test]
        public void ClampMagnitude_上限を超える場合に制限される()
        {
            new Float4(2,0,0,0).ClampMagnitude(1f).Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ClampMagnitude_負のmaxは例外()
        {
            Action act = () => new Float4(1,0,0,0).ClampMagnitude(-1f);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void Distance_ユークリッド距離()
        {
            Float4.Distance(Float4.Zero, new Float4(1,0,0,0))
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            Float4.ManhattanDistance(Float4.Zero, new Float4(1,2,3,4))
                .Should().BeApproximately(10f, Eps);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            Float4.ChebyshevDistance(Float4.Zero, new Float4(1,2,3,4))
                .Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Float4.Lerp(Float4.Zero, new Float4(2,4,6,8), 0.5f);
            r.x.Should().BeApproximately(1f,Eps);
            r.y.Should().BeApproximately(2f,Eps);
            r.z.Should().BeApproximately(3f,Eps);
            r.w.Should().BeApproximately(4f,Eps);
        }

        [Test]
        public void Angle_直交ベクトルはπ_2()
        {
            Float4.Angle(new Float4(1,0,0,0), new Float4(0,1,0,0))
                .Should().BeApproximately(MathF.PI/2f, Eps);
        }

        [Test]
        public void Reflect_反射()
        {
            var r = Float4.Reflect(new Float4(1,-1,0,0), new Float4(0,1,0,0));
            r.x.Should().BeApproximately( 1f, Eps);
            r.y.Should().BeApproximately( 1f, Eps);
        }

        [Test]
        public void ToFloat3_XYZ成分を取り出す()
        {
            new Float4(1,2,3,4).ToFloat3().Should().Be(new Float3(1,2,3));
        }
    }
}