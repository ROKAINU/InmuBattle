#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Dir2D
    // ================================================================

    [TestFixture]
    public class Dir2DTests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 定数方向
        // ──────────────────────────────────────────────────────────────

        [Test] public void Up_は_0_1()    => Dir2D.Directions2D_4.Up   .Value.Should().Be(new Float2(0, 1));
        [Test] public void Down_は_0_m1() => Dir2D.Directions2D_4.Down .Value.Should().Be(new Float2(0,-1));
        [Test] public void Left_は_m1_0() => Dir2D.Directions2D_4.Left .Value.Should().Be(new Float2(-1,0));
        [Test] public void Right_は_1_0() => Dir2D.Directions2D_4.Right.Value.Should().Be(new Float2(1, 0));

        [Test]
        public void All4_は4要素()
        {
            Dir2D.Directions2D_4.All.Should().HaveCount(4);
        }

        [Test]
        public void All8_は8要素()
        {
            Dir2D.Directions2D_8.All.Should().HaveCount(8);
        }

        [Test]
        public void 斜め方向_UpRight_は正規化されている()
        {
            Dir2D.Directions2D_8.UpRight.Value.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // TryCreate
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void TryCreate_非ゼロベクトルはSomeを返す()
        {
            var result = Dir2D.TryCreate(new Float2(1f, 0f));
            result.IsSome.Should().BeTrue();
        }

        [Test]
        public void TryCreate_正規化されたDir2Dを返す()
        {
            var result = Dir2D.TryCreate(new Float2(3f, 4f)); // 長さ5
            result.Match(
                some: d => d.Value.Magnitude,
                none: ()  => -1f)
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void TryCreate_ゼロベクトルはNoneを返す()
        {
            var result = Dir2D.TryCreate(Float2.Zero);
            result.IsNone.Should().BeTrue();
        }

        [Test]
        public void TryCreate_Noneのとき_Matchのnoneが呼ばれる()
        {
            var called = false;
            Dir2D.TryCreate(Float2.Zero)
                .Match(
                    some: _ => false,
                    none: () => { called = true; return true; });
            called.Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // FromAngle：数学的にゼロベクトルにならない保証
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void FromAngle_0ラジアンはRight方向()
        {
            var d = Dir2D.FromAngle(0f);
            d.Value.x.Should().BeApproximately(1f, Eps);
            d.Value.y.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void FromAngle_π_2ラジアンはUp方向()
        {
            var d = Dir2D.FromAngle(MathF.PI / 2f);
            d.Value.x.Should().BeApproximately(0f, Eps);
            d.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void FromAngle_πラジアンはLeft方向()
        {
            var d = Dir2D.FromAngle(MathF.PI);
            d.Value.x.Should().BeApproximately(-1f, Eps);
            d.Value.y.Should().BeApproximately( 0f, Eps);
        }

        [Test]
        public void FromAngle_任意角度で長さは常に1()
        {
            float[] angles = { 0f, 0.1f, 1f, MathF.PI, MathF.PI * 2f, -1f, 100f };
            foreach (var rad in angles)
                Dir2D.FromAngle(rad).Value.Magnitude
                    .Should().BeApproximately(1f, Eps,
                        because: $"angle={rad} でもゼロベクトルにならない");
        }

        // ──────────────────────────────────────────────────────────────
        // 暗黙変換 / 明示変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ImplicitToFloat2_正規化値が取り出せる()
        {
            Dir2D d = Dir2D.FromAngle(0f);
            Float2 f = d;
            f.x.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ExplicitFromFloat2_正規化される()
        {
            var d = (Dir2D)new Float2(3f, 0f);
            d.Value.Magnitude.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Deconstruct
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var d = Dir2D.FromAngle(0f);
            var (x, y) = d;
            x.Should().BeApproximately(1f, Eps);
            y.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ方向はtrue()
        {
            Dir2D.Directions2D_4.Right.Should().Be(Dir2D.Directions2D_4.Right);
        }

        [Test]
        public void Equals_異なる方向はfalse()
        {
            Dir2D.Directions2D_4.Up.Should().NotBe(Dir2D.Directions2D_4.Down);
        }

        [Test]
        public void ApproximatelyEquals_近似方向はtrue()
        {
            var a = Dir2D.FromAngle(0f);
            var b = Dir2D.FromAngle(1e-7f);
            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_異なる方向はfalse()
        {
            var a = Dir2D.FromAngle(0f);
            var b = Dir2D.FromAngle(0.1f);
            a.ApproximatelyEquals(b).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Negate_反対方向になる()
        {
            var d = Dir2D.Directions2D_4.Up;
            var n = -d;
            n.Value.x.Should().BeApproximately(0f,  Eps);
            n.Value.y.Should().BeApproximately(-1f, Eps);
        }

        [Test]
        public void Negate_長さは1のまま()
        {
            (-Dir2D.Directions2D_4.Right).Value.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Dot_同じ方向は1()
        {
            Dir2D.Dot(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Right)
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Dot_直交方向は0()
        {
            Dir2D.Dot(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Up)
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Dot_反対方向はマイナス1()
        {
            Dir2D.Dot(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Left)
                .Should().BeApproximately(-1f, Eps);
        }

        [Test]
        public void Cross_Right_から_Up_は正()
        {
            Dir2D.Cross(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Up)
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Cross_Up_から_Right_は負()
        {
            Dir2D.Cross(Dir2D.Directions2D_4.Up, Dir2D.Directions2D_4.Right)
                .Should().BeApproximately(-1f, Eps);
        }

        [Test]
        public void Angle_直交方向はπ_2()
        {
            Dir2D.Angle(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Up)
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Angle_同じ方向は0()
        {
            Dir2D.Angle(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Right)
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void SignedAngle_反時計回りは正()
        {
            Dir2D.SignedAngle(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Up)
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void SignedAngle_時計回りは負()
        {
            Dir2D.SignedAngle(Dir2D.Directions2D_4.Right, Dir2D.Directions2D_4.Down)
                .Should().BeApproximately(-MathF.PI / 2f, Eps);
        }

        [Test]
        public void Rotate_π_2回転でRightがUpになる()
        {
            var d = Dir2D.Directions2D_4.Right.Rotate(MathF.PI / 2f);
            d.Value.x.Should().BeApproximately(0f, Eps);
            d.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Rotate_後も長さは1()
        {
            Dir2D.Directions2D_4.Right.Rotate(1.23f).Value.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Rotate_0回転は変わらない()
        {
            var d = Dir2D.Directions2D_4.Up;
            d.Rotate(0f).ApproximatelyEquals(d).Should().BeTrue();
        }
    }

    // ================================================================
    // Dir3D
    // ================================================================

    [TestFixture]
    public class Dir3DTests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 定数方向
        // ──────────────────────────────────────────────────────────────

        [Test] public void Up_は_0_1_0()      => Dir3D.Direction3D_6.Up     .Value.Should().Be(new Float3(0, 1, 0));
        [Test] public void Down_は_0_m1_0()   => Dir3D.Direction3D_6.Down   .Value.Should().Be(new Float3(0,-1, 0));
        [Test] public void Forward_は_0_0_1() => Dir3D.Direction3D_6.Forward.Value.Should().Be(new Float3(0, 0, 1));
        [Test] public void Back_は_0_0_m1()   => Dir3D.Direction3D_6.Back   .Value.Should().Be(new Float3(0, 0,-1));

        [Test]
        public void All6_は6要素()
        {
            Dir3D.Direction3D_6.All.Should().HaveCount(6);
        }

        // ──────────────────────────────────────────────────────────────
        // TryCreate
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void TryCreate_非ゼロはSome()
        {
            Dir3D.TryCreate(new Float3(1f, 0f, 0f)).IsSome.Should().BeTrue();
        }

        [Test]
        public void TryCreate_正規化されたDir3Dを返す()
        {
            Dir3D.TryCreate(new Float3(1f, 2f, 2f)) // 長さ3
                .Match(
                    some: d => d.Value.Magnitude,
                    none: ()  => -1f)
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void TryCreate_ゼロベクトルはNone()
        {
            Dir3D.TryCreate(Float3.Zero).IsNone.Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 暗黙変換 / 明示変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ImplicitToFloat3_正規化値が取り出せる()
        {
            Dir3D d = Dir3D.Direction3D_6.Up;
            Float3 f = d;
            f.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ExplicitFromFloat3_正規化される()
        {
            var d = (Dir3D)new Float3(0f, 5f, 0f);
            d.Value.Magnitude.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Deconstruct
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y, z) = Dir3D.Direction3D_6.Up;
            x.Should().BeApproximately(0f, Eps);
            y.Should().BeApproximately(1f, Eps);
            z.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ方向はtrue()
        {
            Dir3D.Direction3D_6.Up.Should().Be(Dir3D.Direction3D_6.Up);
        }

        [Test]
        public void Equals_異なる方向はfalse()
        {
            Dir3D.Direction3D_6.Up.Should().NotBe(Dir3D.Direction3D_6.Down);
        }

        [Test]
        public void ApproximatelyEquals_近似方向はtrue()
        {
            var a = (Dir3D)new Float3(1f, 0f, 0f);
            var b = (Dir3D)new Float3(1f, 1e-7f, 0f);
            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Negate_反対方向になる()
        {
            var n = -Dir3D.Direction3D_6.Up;
            n.Value.y.Should().BeApproximately(-1f, Eps);
        }

        [Test]
        public void Negate_長さは1のまま()
        {
            (-Dir3D.Direction3D_6.Forward).Value.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Dot_同じ方向は1()
        {
            Dir3D.Dot(Dir3D.Direction3D_6.Up, Dir3D.Direction3D_6.Up)
                .Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Dot_直交方向は0()
        {
            Dir3D.Dot(Dir3D.Direction3D_6.Up, Dir3D.Direction3D_6.Right)
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Dot_反対方向はマイナス1()
        {
            Dir3D.Dot(Dir3D.Direction3D_6.Up, Dir3D.Direction3D_6.Down)
                .Should().BeApproximately(-1f, Eps);
        }

        [Test]
        public void Cross_Right_x_Up_はForward方向()
        {
            var r = Dir3D.Cross(Dir3D.Direction3D_6.Right, Dir3D.Direction3D_6.Up);
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(0f, Eps);
            r.Value.z.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Cross_外積結果の長さは1()
        {
            var r = Dir3D.Cross(Dir3D.Direction3D_6.Right, Dir3D.Direction3D_6.Up);
            r.Value.Magnitude.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Angle_直交方向はπ_2()
        {
            Dir3D.Angle(Dir3D.Direction3D_6.Up, Dir3D.Direction3D_6.Right)
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Angle_同じ方向は0()
        {
            Dir3D.Angle(Dir3D.Direction3D_6.Up, Dir3D.Direction3D_6.Up)
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void SignedAngle_Z軸周りRight_からUp_は正()
        {
            var axis = Dir3D.Direction3D_6.Forward;
            Dir3D.SignedAngle(
                Dir3D.Direction3D_6.Right,
                Dir3D.Direction3D_6.Up,
                axis)
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void SignedAngle_Z軸周りUp_からRight_は負()
        {
            var axis = Dir3D.Direction3D_6.Forward;
            Dir3D.SignedAngle(
                Dir3D.Direction3D_6.Up,
                Dir3D.Direction3D_6.Right,
                axis)
                .Should().BeApproximately(-MathF.PI / 2f, Eps);
        }
    }
}