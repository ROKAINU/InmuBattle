#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Int2
    // ================================================================

    [TestFixture]
    public class Int2Tests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・定数
        // ──────────────────────────────────────────────────────────────

        [Test] public void Zero_は_0_0() => Int2.Zero.Should().Be(new Int2(0, 0));
        [Test] public void One_は_1_1()  => Int2.One .Should().Be(new Int2(1, 1));

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y) = new Int2(3, 4);
            x.Should().Be(3);
            y.Should().Be(4);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test] public void Equals_同じ値はtrue()    => new Int2(1, 2).Should().Be(new Int2(1, 2));
        [Test] public void Equals_異なる値はfalse() => new Int2(1, 2).Should().NotBe(new Int2(1, 3));
        [Test] public void EqualOp_同じ値はtrue()   => (new Int2(1,2) == new Int2(1,2)).Should().BeTrue();
        [Test] public void NotEqualOp_異なる値はtrue() => (new Int2(1,2) != new Int2(3,4)).Should().BeTrue();

        // ──────────────────────────────────────────────────────────────
        // 四則演算
        // ──────────────────────────────────────────────────────────────

        [Test] public void Add() => (new Int2(1,2) + new Int2(3,4)).Should().Be(new Int2(4,6));
        [Test] public void Sub() => (new Int2(5,7) - new Int2(2,3)).Should().Be(new Int2(3,4));
        [Test] public void Mul_スカラー倍()       => (new Int2(2,3) * 3).Should().Be(new Int2(6,9));
        [Test] public void Mul_交換法則()         => (3 * new Int2(2,3)).Should().Be(new Int2(2,3) * 3);
        [Test] public void Div_スカラー除算()     => (new Int2(6,9) / 3).Should().Be(new Int2(2,3));
        [Test] public void Negate_符号反転()      => (-new Int2(1,-2)).Should().Be(new Int2(-1,2));

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = new Int2(1,2) / 0; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test] public void Scale_要素積() => Int2.Scale(new Int2(2,3), new Int2(4,5)).Should().Be(new Int2(8,15));
        [Test] public void Min_要素最小() => Int2.Min(new Int2(1,5), new Int2(3,2)).Should().Be(new Int2(1,2));
        [Test] public void Max_要素最大() => Int2.Max(new Int2(1,5), new Int2(3,2)).Should().Be(new Int2(3,5));

        // ──────────────────────────────────────────────────────────────
        // 内積・外積
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Dot_内積()
        {
            Int2.Dot(new Int2(1,2), new Int2(3,4)).Should().Be(11L);
        }

        [Test]
        public void Dot_直交は0()
        {
            Int2.Dot(new Int2(1,0), new Int2(0,1)).Should().Be(0L);
        }

        [Test]
        public void Cross_外積Z成分_反時計回りは正()
        {
            Int2.Cross(new Int2(1,0), new Int2(0,1)).Should().Be(1L);
        }

        [Test]
        public void Cross_外積Z成分_時計回りは負()
        {
            Int2.Cross(new Int2(0,1), new Int2(1,0)).Should().Be(-1L);
        }

        [Test]
        public void Dot_大きな値でオーバーフローしない()
        {
            // int の最大値を超えるが long で安全
            var a = new Int2(int.MaxValue, int.MaxValue);
            var b = new Int2(1, 1);
            long result = Int2.Dot(a, b);
            result.Should().Be((long)int.MaxValue * 2);
        }

        // ──────────────────────────────────────────────────────────────
        // 正規化
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Normalized_長さが1になる()
        {
            new Int2(3, 4).Normalized.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_方向を保つ()
        {
            var n = new Int2(3, 0).Normalized;
            n.x.Should().BeApproximately(1f, Eps);
            n.y.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Normalized_ゼロベクトルはゼロを返す()
        {
            Int2.Zero.Normalized.Should().Be(Float2.Zero);
        }

        [Test]
        public void Perpendicular_反時計回り90度()
        {
            new Int2(1, 0).Perpendicular.Should().Be(new Int2(0, 1));
        }

        // ──────────────────────────────────────────────────────────────
        // Magnitude
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Magnitude_3_4の長さは5()
        {
            new Int2(3, 4).Magnitude.Should().BeApproximately(5f, Eps);
        }

        [Test]
        public void MagnitudeSquared_3_4の二乗は25()
        {
            new Int2(3, 4).MagnitudeSquared.Should().Be(25L);
        }

        [Test] public void IsZero_ゼロはtrue()    => Int2.Zero.IsZero.Should().BeTrue();
        [Test] public void IsZero_非ゼロはfalse() => new Int2(1,0).IsZero.Should().BeFalse();
        [Test] public void IsFinite_常にtrue()    => new Int2(int.MaxValue, int.MinValue).IsFinite.Should().BeTrue();

        [Test]
        public void ClampMagnitude_長さがmax以下ならToFloat2と同じ()
        {
            var v = new Int2(1, 0);
            v.ClampMagnitude(5f).Should().Be(v.ToFloat2());
        }

        [Test]
        public void ClampMagnitude_負のmaxは例外()
        {
            Action act = () => new Int2(1, 0).ClampMagnitude(-1f);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        /// <summary>
        /// バグ検出テスト：長さ超過時に制限されていない実装を検出する。
        /// Float2.ClampMagnitude は正しく制限するが Int2 版は制限していない。
        /// </summary>
        [Test]
        public void ClampMagnitude_長さ超過時に制限される_バグ検出()
        {
            var v = new Int2(3, 4); // 長さ5
            var result = v.ClampMagnitude(2f);

            // 現状の実装はバグがあり、このテストは失敗する
            // 修正後は BeApproximately(2f, Eps) になるはず
            result.Magnitude.Should().BeApproximately(2f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 距離
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Distance_ユークリッド距離()
        {
            Int2.Distance(new Int2(0,0), new Int2(3,4))
                .Should().BeApproximately(5f, Eps);
        }

        [Test]
        public void SquaredEuclideanDistance_二乗距離()
        {
            Int2.SquaredEuclideanDistance(new Int2(0,0), new Int2(3,4))
                .Should().Be(25L);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            Int2.ManhattanDistance(new Int2(0,0), new Int2(3,4))
                .Should().Be(7);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            Int2.ChebyshevDistance(new Int2(0,0), new Int2(3,4))
                .Should().Be(4);
        }

        [Test]
        public void SquaredEuclideanDistance_大きな値でオーバーフローしない()
        {
            var a = new Int2(int.MaxValue, 0);
            var b = new Int2(0, 0);
            long result = Int2.SquaredEuclideanDistance(a, b);
            result.Should().Be((long)int.MaxValue * int.MaxValue);
        }

        // ──────────────────────────────────────────────────────────────
        // 補間
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            Int2.Lerp(new Int2(0,0), new Int2(4,8), 0f)
                .Should().Be(new Float2(0,0));
        }

        [Test]
        public void Lerp_t1はb()
        {
            Int2.Lerp(new Int2(0,0), new Int2(4,8), 1f)
                .Should().Be(new Float2(4,8));
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Int2.Lerp(new Int2(0,0), new Int2(4,8), 0.5f);
            r.x.Should().BeApproximately(2f, Eps);
            r.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaで目標に到達する()
        {
            var r = Int2.MoveTowards(new Int2(0,0), new Int2(3,4), 5f);
            r.x.Should().BeApproximately(3f, Eps);
            r.y.Should().BeApproximately(4f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 角度
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Angle_直交ベクトルはπ_2()
        {
            Int2.Angle(new Int2(1,0), new Int2(0,1))
                .Should().BeApproximately(MathF.PI/2f, Eps);
        }

        [Test]
        public void SignedAngle_反時計回りは正()
        {
            Int2.SignedAngle(new Int2(1,0), new Int2(0,1))
                .Should().BeApproximately(MathF.PI/2f, Eps);
        }

        [Test]
        public void SignedAngle_時計回りは負()
        {
            Int2.SignedAngle(new Int2(1,0), new Int2(0,-1))
                .Should().BeApproximately(-MathF.PI/2f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Reflect
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Reflect_水平面への反射()
        {
            var r = Int2.Reflect(new Int2(1,-1), new Float2(0,1));
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToFloat2_変換()
        {
            new Int2(3,4).ToFloat2().Should().Be(new Float2(3,4));
        }

        [Test]
        public void ToString_フォーマット確認()
        {
            new Int2(3,4).ToString().Should().Be("(3, 4)");
        }
    }

    // ================================================================
    // Int3
    // ================================================================

    [TestFixture]
    public class Int3Tests
    {
        private const float Eps = 1e-5f;

        [Test] public void Zero_は_0_0_0() => Int3.Zero.Should().Be(new Int3(0,0,0));
        [Test] public void One_は_1_1_1()  => Int3.One .Should().Be(new Int3(1,1,1));

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x,y,z) = new Int3(1,2,3);
            x.Should().Be(1); y.Should().Be(2); z.Should().Be(3);
        }

        [Test] public void Add() => (new Int3(1,2,3)+new Int3(4,5,6)).Should().Be(new Int3(5,7,9));
        [Test] public void Sub() => (new Int3(5,7,9)-new Int3(1,2,3)).Should().Be(new Int3(4,5,6));
        [Test] public void Mul_スカラー倍()   => (new Int3(1,2,3)*2).Should().Be(new Int3(2,4,6));
        [Test] public void Mul_交換法則()     => (2*new Int3(1,2,3)).Should().Be(new Int3(2,4,6));
        [Test] public void Negate_符号反転()  => (-new Int3(1,-2,3)).Should().Be(new Int3(-1,2,-3));

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = new Int3(1,2,3) / 0; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test] public void Scale() => Int3.Scale(new Int3(2,3,4), new Int3(1,2,3)).Should().Be(new Int3(2,6,12));
        [Test] public void Min()   => Int3.Min(new Int3(1,5,3), new Int3(2,2,4)).Should().Be(new Int3(1,2,3));
        [Test] public void Max()   => Int3.Max(new Int3(1,5,3), new Int3(2,2,4)).Should().Be(new Int3(2,5,4));

        [Test]
        public void Dot_内積()
        {
            Int3.Dot(new Int3(1,2,3), new Int3(4,5,6)).Should().Be(32L);
        }

        [Test]
        public void Dot_大きな値でオーバーフローしない()
        {
            var a = new Int3(int.MaxValue, 0, 0);
            Int3.Dot(a, new Int3(1,0,0)).Should().Be((long)int.MaxValue);
        }

        [Test]
        public void Cross_右手系()
        {
            Int3.Cross(new Int3(1,0,0), new Int3(0,1,0))
                .Should().Be(new Int3(0,0,1));
        }

        [Test]
        public void Cross_反対方向は符号反転()
        {
            Int3.Cross(new Int3(0,1,0), new Int3(1,0,0))
                .Should().Be(new Int3(0,0,-1));
        }

        [Test]
        public void Normalized_長さが1になる()
        {
            new Int3(1,2,2).Normalized.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Normalized_ゼロベクトルはゼロを返す()
        {
            Int3.Zero.Normalized.Should().Be(Float3.Zero);
        }

        [Test]
        public void Magnitude_1_2_2の長さは3()
        {
            new Int3(1,2,2).Magnitude.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void MagnitudeSquared_1_2_2の二乗は9()
        {
            new Int3(1,2,2).MagnitudeSquared.Should().Be(9L);
        }

        [Test] public void IsZero_ゼロはtrue()    => Int3.Zero.IsZero.Should().BeTrue();
        [Test] public void IsZero_非ゼロはfalse() => new Int3(1,0,0).IsZero.Should().BeFalse();
        [Test] public void IsFinite_常にtrue()    => new Int3(int.MaxValue,0,0).IsFinite.Should().BeTrue();

        [Test]
        public void ClampMagnitude_長さがmax以下ならToFloat3と同じ()
        {
            var v = new Int3(1,0,0);
            v.ClampMagnitude(5f).Should().Be(v.ToFloat3());
        }

        [Test]
        public void ClampMagnitude_負のmaxは例外()
        {
            Action act = () => new Int3(1,0,0).ClampMagnitude(-1f);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        /// <summary>
        /// バグ検出テスト：Int2 と同様に長さ超過時に制限されていない実装を検出する。
        /// </summary>
        [Test]
        public void ClampMagnitude_長さ超過時に制限される_バグ検出()
        {
            var v = new Int3(1,2,2); // 長さ3
            var result = v.ClampMagnitude(1f);
            result.Magnitude.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Distance_ユークリッド距離()
        {
            Int3.Distance(Int3.Zero, new Int3(1,2,2))
                .Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void SquaredEuclideanDistance_二乗距離()
        {
            Int3.SquaredEuclideanDistance(Int3.Zero, new Int3(1,2,2))
                .Should().Be(9L);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            Int3.ManhattanDistance(Int3.Zero, new Int3(1,2,3))
                .Should().Be(6);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            Int3.ChebyshevDistance(Int3.Zero, new Int3(1,2,3))
                .Should().Be(3);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Int3.Lerp(Int3.Zero, new Int3(2,4,6), 0.5f);
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Angle_直交ベクトルはπ_2()
        {
            Int3.Angle(new Int3(1,0,0), new Int3(0,1,0))
                .Should().BeApproximately(MathF.PI/2f, Eps);
        }

        [Test]
        public void Reflect_水平面への反射()
        {
            var r = Int3.Reflect(new Int3(1,-1,0), new Float3(0,1,0));
            r.x.Should().BeApproximately( 1f, Eps);
            r.y.Should().BeApproximately( 1f, Eps);
            r.z.Should().BeApproximately( 0f, Eps);
        }

        [Test]
        public void ToFloat3_変換()
        {
            new Int3(1,2,3).ToFloat3().Should().Be(new Float3(1,2,3));
        }

        [Test]
        public void ToString_フォーマット確認()
        {
            new Int3(1,2,3).ToString().Should().Be("(1, 2, 3)");
        }
    }
}