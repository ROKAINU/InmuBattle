#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Pos2D
    // ================================================================

    [TestFixture]
    public class Pos2DTests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・定数
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Origin_は_0_0()
        {
            Pos2D.Origin.Value.Should().Be(Float2.Zero);
        }

        [Test]
        public void Constructor_Float2から初期化()
        {
            var p = new Pos2D(new Float2(1f, 2f));
            p.Value.x.Should().BeApproximately(1f, Eps);
            p.Value.y.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void Constructor_XY_から初期化()
        {
            var p = new Pos2D(3f, 4f);
            p.Value.x.Should().BeApproximately(3f, Eps);
            p.Value.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y) = new Pos2D(5f, 6f);
            x.Should().BeApproximately(5f, Eps);
            y.Should().BeApproximately(6f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ImplicitToFloat2_値が取り出せる()
        {
            Pos2D p = new(1f, 2f);
            Float2 f = p;
            f.x.Should().BeApproximately(1f, Eps);
            f.y.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void ExplicitFromFloat2_変換できる()
        {
            var p = (Pos2D)new Float2(3f, 4f);
            p.Value.x.Should().BeApproximately(3f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ座標はtrue()
        {
            new Pos2D(1f, 2f).Should().Be(new Pos2D(1f, 2f));
        }

        [Test]
        public void Equals_異なる座標はfalse()
        {
            new Pos2D(1f, 2f).Should().NotBe(new Pos2D(1f, 3f));
        }

        [Test]
        public void EqualOp_同じ座標はtrue()
        {
            (new Pos2D(1f, 2f) == new Pos2D(1f, 2f)).Should().BeTrue();
        }

        [Test]
        public void NotEqualOp_異なる座標はtrue()
        {
            (new Pos2D(1f, 2f) != new Pos2D(3f, 4f)).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_Epsilon内はtrue()
        {
            var p = new Pos2D(1f, 2f);
            p.ApproximatelyEquals(new Float2(1f + 5e-7f, 2f), 1e-6f).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_Epsilon超はfalse()
        {
            var p = new Pos2D(1f, 2f);
            p.ApproximatelyEquals(new Float2(1f + 1e-5f, 2f), 1e-6f).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Add_Float2_座標にオフセット()
        {
            var p = new Pos2D(1f, 2f) + new Float2(3f, 4f);
            p.Value.x.Should().BeApproximately(4f, Eps);
            p.Value.y.Should().BeApproximately(6f, Eps);
        }

        [Test]
        public void Sub_Float2_座標からオフセット()
        {
            var p = new Pos2D(5f, 6f) - new Float2(1f, 2f);
            p.Value.x.Should().BeApproximately(4f, Eps);
            p.Value.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Add_Vel2D_速度を加える()
        {
            var p = new Pos2D(1f, 2f);
            var v = new Vel2D(new Float2(3f, 4f));
            var r = p + v;
            r.Value.x.Should().BeApproximately(4f, Eps);
            r.Value.y.Should().BeApproximately(6f, Eps);
        }

        [Test]
        public void Sub_Vel2D_速度を引く()
        {
            var p = new Pos2D(5f, 6f);
            var v = new Vel2D(new Float2(1f, 2f));
            var r = p - v;
            r.Value.x.Should().BeApproximately(4f, Eps);
            r.Value.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Sub_Pos_差分ベクトルを返す()
        {
            var a = new Pos2D(5f, 7f);
            var b = new Pos2D(2f, 3f);
            Float2 diff = a - b;
            diff.x.Should().BeApproximately(3f, Eps);
            diff.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Sub_Pos_結果はFloat2型()
        {
            // Pos - Pos は Pos ではなく Float2 を返す（型システムの保証）
            Float2 diff = new Pos2D(1f, 0f) - new Pos2D(0f, 0f);
            diff.Should().BeOfType<Float2>();
        }

        // ──────────────────────────────────────────────────────────────
        // 距離
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Distance_ユークリッド距離()
        {
            new Pos2D(0f, 0f).Distance(new Pos2D(3f, 4f))
                .Should().BeApproximately(5f, Eps);
        }

        [Test]
        public void SquaredDistance_二乗距離()
        {
            new Pos2D(0f, 0f).SquaredDistance(new Pos2D(3f, 4f))
                .Should().BeApproximately(25f, Eps);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            new Pos2D(0f, 0f).ManhattanDistance(new Pos2D(3f, 4f))
                .Should().BeApproximately(7f, Eps);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            new Pos2D(0f, 0f).ChebyshevDistance(new Pos2D(3f, 4f))
                .Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Distance_同じ座標は0()
        {
            var p = new Pos2D(1f, 2f);
            p.Distance(p).Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 補間
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            var a = new Pos2D(0f, 0f);
            var b = new Pos2D(4f, 8f);
            Pos2D.Lerp(a, b, 0f).Should().Be(a);
        }

        [Test]
        public void Lerp_t1はb()
        {
            var a = new Pos2D(0f, 0f);
            var b = new Pos2D(4f, 8f);
            Pos2D.Lerp(a, b, 1f).Should().Be(b);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Pos2D.Lerp(new Pos2D(0f, 0f), new Pos2D(4f, 8f), 0.5f);
            r.Value.x.Should().BeApproximately(2f, Eps);
            r.Value.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaで目標に到達()
        {
            var r = Pos2D.MoveTowards(new Pos2D(0f, 0f), new Pos2D(3f, 4f), 5f);
            r.Value.x.Should().BeApproximately(3f, Eps);
            r.Value.y.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaが小さい場合は途中で止まる()
        {
            var r = Pos2D.MoveTowards(new Pos2D(0f, 0f), new Pos2D(3f, 4f), 2.5f);
            r.Distance(Pos2D.Origin).Should().BeApproximately(2.5f, Eps);
        }

        [Test]
        public void ToString_フォーマット確認()
        {
            new Pos2D(1f, 2f).ToString().Should().StartWith("Pos2D");
        }
    }

    // ================================================================
    // Pos3D
    // ================================================================

    [TestFixture]
    public class Pos3DTests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・定数
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Origin_は_0_0_0()
        {
            Pos3D.Origin.Value.Should().Be(Float3.Zero);
        }

        [Test]
        public void Constructor_Float3から初期化()
        {
            var p = new Pos3D(new Float3(1f, 2f, 3f));
            p.Value.x.Should().BeApproximately(1f, Eps);
            p.Value.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Constructor_XYZ_から初期化()
        {
            var p = new Pos3D(1f, 2f, 3f);
            p.Value.x.Should().BeApproximately(1f, Eps);
            p.Value.y.Should().BeApproximately(2f, Eps);
            p.Value.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y, z) = new Pos3D(1f, 2f, 3f);
            x.Should().BeApproximately(1f, Eps);
            y.Should().BeApproximately(2f, Eps);
            z.Should().BeApproximately(3f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ImplicitToFloat3_値が取り出せる()
        {
            Pos3D p = new(1f, 2f, 3f);
            Float3 f = p;
            f.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void ExplicitFromFloat3_変換できる()
        {
            var p = (Pos3D)new Float3(1f, 2f, 3f);
            p.Value.x.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ座標はtrue()
        {
            new Pos3D(1f, 2f, 3f).Should().Be(new Pos3D(1f, 2f, 3f));
        }

        [Test]
        public void Equals_異なる座標はfalse()
        {
            new Pos3D(1f, 2f, 3f).Should().NotBe(new Pos3D(1f, 2f, 4f));
        }

        [Test]
        public void ApproximatelyEquals_Epsilon内はtrue()
        {
            var a = new Pos3D(1f, 2f, 3f);
            var b = new Pos3D(1f + 5e-7f, 2f, 3f);
            a.ApproximatelyEquals(b, 1e-6f).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_Epsilon超はfalse()
        {
            var a = new Pos3D(1f, 2f, 3f);
            var b = new Pos3D(1f + 1e-5f, 2f, 3f);
            a.ApproximatelyEquals(b, 1e-6f).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Add_Float3_座標にオフセット()
        {
            var r = new Pos3D(1f, 2f, 3f) + new Float3(1f, 1f, 1f);
            r.Value.x.Should().BeApproximately(2f, Eps);
            r.Value.y.Should().BeApproximately(3f, Eps);
            r.Value.z.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Sub_Float3_座標からオフセット()
        {
            var r = new Pos3D(5f, 6f, 7f) - new Float3(1f, 2f, 3f);
            r.Value.x.Should().BeApproximately(4f, Eps);
            r.Value.y.Should().BeApproximately(4f, Eps);
            r.Value.z.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Add_Vel3D_速度を加える()
        {
            var p = new Pos3D(1f, 2f, 3f);
            var v = new Vel3D(new Float3(1f, 1f, 1f));
            var r = p + v;
            r.Value.x.Should().BeApproximately(2f, Eps);
            r.Value.y.Should().BeApproximately(3f, Eps);
            r.Value.z.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Sub_Vel3D_速度を引く()
        {
            var p = new Pos3D(5f, 6f, 7f);
            var v = new Vel3D(new Float3(1f, 2f, 3f));
            var r = p - v;
            r.Value.x.Should().BeApproximately(4f, Eps);
            r.Value.y.Should().BeApproximately(4f, Eps);
            r.Value.z.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Sub_Pos_差分ベクトルを返す()
        {
            Float3 diff = new Pos3D(5f, 7f, 9f) - new Pos3D(2f, 3f, 4f);
            diff.x.Should().BeApproximately(3f, Eps);
            diff.y.Should().BeApproximately(4f, Eps);
            diff.z.Should().BeApproximately(5f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 距離
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Distance_ユークリッド距離()
        {
            new Pos3D(0f, 0f, 0f).Distance(new Pos3D(1f, 2f, 2f))
                .Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void SquaredDistance_二乗距離()
        {
            new Pos3D(0f, 0f, 0f).SquaredDistance(new Pos3D(1f, 2f, 2f))
                .Should().BeApproximately(9f, Eps);
        }

        [Test]
        public void ManhattanDistance_L1距離()
        {
            new Pos3D(0f, 0f, 0f).ManhattanDistance(new Pos3D(1f, 2f, 3f))
                .Should().BeApproximately(6f, Eps);
        }

        [Test]
        public void ChebyshevDistance_LInfinity距離()
        {
            new Pos3D(0f, 0f, 0f).ChebyshevDistance(new Pos3D(1f, 2f, 3f))
                .Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Distance_同じ座標は0()
        {
            var p = new Pos3D(1f, 2f, 3f);
            p.Distance(p).Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 補間
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            var a = new Pos3D(0f, 0f, 0f);
            var b = new Pos3D(2f, 4f, 6f);
            Pos3D.Lerp(a, b, 0f).Should().Be(a);
        }

        [Test]
        public void Lerp_t1はb()
        {
            var a = new Pos3D(0f, 0f, 0f);
            var b = new Pos3D(2f, 4f, 6f);
            Pos3D.Lerp(a, b, 1f).Should().Be(b);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Pos3D.Lerp(new Pos3D(0f,0f,0f), new Pos3D(2f,4f,6f), 0.5f);
            r.Value.x.Should().BeApproximately(1f, Eps);
            r.Value.y.Should().BeApproximately(2f, Eps);
            r.Value.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaで目標に到達()
        {
            var r = Pos3D.MoveTowards(
                new Pos3D(0f, 0f, 0f),
                new Pos3D(1f, 2f, 2f), // 長さ3
                3f);
            r.Value.x.Should().BeApproximately(1f, Eps);
            r.Value.y.Should().BeApproximately(2f, Eps);
            r.Value.z.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void MoveTowards_maxDeltaが小さい場合は途中で止まる()
        {
            var r = Pos3D.MoveTowards(
                new Pos3D(0f, 0f, 0f),
                new Pos3D(1f, 2f, 2f), // 長さ3
                1.5f);
            r.Distance(Pos3D.Origin).Should().BeApproximately(1.5f, Eps);
        }

        [Test]
        public void ToString_フォーマット確認()
        {
            new Pos3D(1f, 2f, 3f).ToString().Should().StartWith("Pos3D");
        }
    }
}