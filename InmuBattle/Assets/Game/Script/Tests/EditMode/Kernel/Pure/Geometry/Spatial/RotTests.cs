#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Rot2D
    // ================================================================

    [TestFixture]
    public class Rot2DTests
    {
        private const float Eps = 1e-6f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・正規化
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Zero_は_0ラジアン()
        {
            Rot2D.Zero.Angle.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Constructor_角度が_マイナスπ_から_π_の範囲に正規化される()
        {
            new Rot2D(0f).Angle.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Constructor_2π_は_0_に正規化される()
        {
            new Rot2D(MathF.PI * 2f).Angle.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Constructor_3π_は_πに正規化される()
        {
            MathF.Abs(new Rot2D(MathF.PI * 3f).Angle)
                .Should().BeApproximately(MathF.PI, Eps);
        }

        [Test]
        public void Constructor_マイナス2π_は_0_に正規化される()
        {
            new Rot2D(-MathF.PI * 2f).Angle.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void FromDegrees_90度はπ_2ラジアン()
        {
            Rot2D.FromDegrees(90f).Angle
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void FromDegrees_マイナス90度はマイナスπ_2ラジアン()
        {
            Rot2D.FromDegrees(-90f).Angle
                .Should().BeApproximately(-MathF.PI / 2f, Eps);
        }

        [Test]
        public void Degrees_ラジアンから度数法に変換()
        {
            new Rot2D(MathF.PI / 2f).Degrees
                .Should().BeApproximately(90f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Direction
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Direction_0ラジアンはRight方向()
        {
            var d = Rot2D.Zero.Direction;
            d.Value.x.Should().BeApproximately(1f, Eps);
            d.Value.y.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Direction_π_2ラジアンはUp方向()
        {
            var d = new Rot2D(MathF.PI / 2f).Direction;
            d.Value.x.Should().BeApproximately(0f, Eps);
            d.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Direction_長さは常に1()
        {
            float[] angles = { 0f, 0.5f, MathF.PI, -1f, 2.7f };
            foreach (var a in angles)
                new Rot2D(a).Direction.Value.Magnitude
                    .Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ角度はtrue()
        {
            new Rot2D(1f).Should().Be(new Rot2D(1f));
        }

        [Test]
        public void Equals_異なる角度はfalse()
        {
            new Rot2D(1f).Should().NotBe(new Rot2D(2f));
        }

        [Test]
        public void ApproximatelyEquals_Epsilon内はtrue()
        {
            new Rot2D(1f).ApproximatelyEquals(new Rot2D(1f + 5e-7f))
                .Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_Epsilon超はfalse()
        {
            new Rot2D(1f).ApproximatelyEquals(new Rot2D(1f + 1e-5f))
                .Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 四則演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Add_回転加算()
        {
            var r = new Rot2D(MathF.PI / 4f) + new Rot2D(MathF.PI / 4f);
            r.Angle.Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Add_2π超は正規化される()
        {
            var r = new Rot2D(MathF.PI) + new Rot2D(MathF.PI);
            MathF.Abs(r.Angle).Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Sub_回転減算()
        {
            var r = new Rot2D(MathF.PI / 2f) - new Rot2D(MathF.PI / 4f);
            r.Angle.Should().BeApproximately(MathF.PI / 4f, Eps);
        }

        [Test]
        public void Mul_スカラー倍()
        {
            var r = new Rot2D(MathF.PI / 4f) * 2f;
            r.Angle.Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Mul_スカラー倍_交換法則()
        {
            var a = new Rot2D(MathF.PI / 4f) * 2f;
            var b = 2f * new Rot2D(MathF.PI / 4f);
            a.Angle.Should().BeApproximately(b.Angle, Eps);
        }

        [Test]
        public void Negate_符号反転()
        {
            var r = -new Rot2D(MathF.PI / 2f);
            r.Angle.Should().BeApproximately(-MathF.PI / 2f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Rot * Pos / Vel / Dir
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void MulPos_π_2回転でX軸方向の点がY軸方向に移動()
        {
            var rot = new Rot2D(MathF.PI / 2f);
            var pos = new Pos2D(1f, 0f);
            var r   = rot * pos;
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulPos_結果はPos2D型()
        {
            var r = new Rot2D(MathF.PI / 2f) * new Pos2D(1f, 0f);
            r.Should().BeOfType<Pos2D>();
        }

        [Test]
        public void MulVel_π_2回転で速度方向が回転()
        {
            var rot = new Rot2D(MathF.PI / 2f);
            var vel = new Vel2D(new Float2(1f, 0f));
            var r   = rot * vel;
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulDir_π_2回転でRight方向がUp方向に()
        {
            var rot = new Rot2D(MathF.PI / 2f);
            var dir = Dir2D.Directions2D_4.Right;
            var r   = rot * dir;
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulDir_回転後も長さは1()
        {
            var r = new Rot2D(1.23f) * Dir2D.Directions2D_4.Up;
            r.Value.Magnitude.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Rotate
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Rotate_π_2でX軸をY軸方向に()
        {
            var r = new Rot2D(MathF.PI / 2f).Rotate(new Float2(1f, 0f));
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Rotate_0ラジアンはベクトルを変えない()
        {
            var v = new Float2(3f, 4f);
            Rot2D.Zero.Rotate(v).Should().Be(v);
        }

        // ──────────────────────────────────────────────────────────────
        // AngularDistance
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void AngularDistance_同じ回転は0()
        {
            Rot2D.AngularDistance(new Rot2D(1f), new Rot2D(1f))
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void AngularDistance_直角の差はπ_2()
        {
            Rot2D.AngularDistance(Rot2D.Zero, new Rot2D(MathF.PI / 2f))
                .Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void AngularDistance_πとマイナスπは0()
        {
            // π と -π は同じ角度
            Rot2D.AngularDistance(new Rot2D(MathF.PI), new Rot2D(-MathF.PI))
                .Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void AngularDistance_結果は常に非負()
        {
            Rot2D.AngularDistance(new Rot2D(1f), new Rot2D(-1f))
                .Should().BeGreaterThanOrEqualTo(0f);
        }

        // ──────────────────────────────────────────────────────────────
        // Lerp
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            var a = new Rot2D(0f);
            var b = new Rot2D(MathF.PI / 2f);
            Rot2D.Lerp(a, b, 0f).Angle.Should().BeApproximately(a.Angle, Eps);
        }

        [Test]
        public void Lerp_t1はb()
        {
            var a = new Rot2D(0f);
            var b = new Rot2D(MathF.PI / 2f);
            Rot2D.Lerp(a, b, 1f).Angle.Should().BeApproximately(b.Angle, Eps);
        }

        [Test]
        public void Lerp_t05は中間()
        {
            var r = Rot2D.Lerp(new Rot2D(0f), new Rot2D(MathF.PI / 2f), 0.5f);
            r.Angle.Should().BeApproximately(MathF.PI / 4f, Eps);
        }

        [Test]
        public void Lerp_最短経路を取る_πをまたぐ場合()
        {
            // π と -π は隣接しているため、最短経路で補間されるはず
            var a = new Rot2D( MathF.PI * 0.9f);
            var b = new Rot2D(-MathF.PI * 0.9f);
            var mid = Rot2D.Lerp(a, b, 0.5f);
            // 最短経路なら角度差が小さい方向（π付近）を通る
            MathF.Abs(mid.Angle).Should().BeGreaterThan(MathF.PI * 0.5f);
        }

        // ──────────────────────────────────────────────────────────────
        // 行列変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToMatrix3x3_π_2回転でX軸がY軸方向に()
        {
            var m = new Rot2D(MathF.PI / 2f).ToMatrix3x3();
            var r = m * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ToMatrix4x4_π_2回転でX軸がY軸方向に()
        {
            var m = new Rot2D(MathF.PI / 2f).ToMatrix4x4();
            var r = m * new Float4(1f, 0f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ToString_度数法で表示される()
        {
            Rot2D.FromDegrees(90f).ToString().Should().Contain("90");
        }
    }

    // ================================================================
    // Rot3D
    // ================================================================

    [TestFixture]
    public class Rot3DTests
    {
        private const float Eps = 1e-6f;

        // ──────────────────────────────────────────────────────────────
        // 初期化
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Identity_はゼロ回転()
        {
            Rot3D.Identity.ApproximatelyEquals(Rot3D.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void Constructor_Dir3D_軸と角度から初期化()
        {
            var axis = Dir3D.Direction3D_6.Up;
            var rot  = new Rot3D(axis, MathF.PI / 2f);
            // Z軸に向いたベクトルをY軸周りπ/2回転→X軸方向になる
            var r = rot * new Float3(0f, 0f, 1f);
            r.x.Should().BeApproximately(1f, Eps);
            r.z.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void FromEuler_ゼロ角はIdentity()
        {
            Rot3D.FromEuler(0f, 0f, 0f).ApproximatelyEquals(Rot3D.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void FromEulerRad_Z軸π_2回転でX軸がY軸方向に()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var r   = rot * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void FromMatrix3x3_Identity行列はIdentity()
        {
            Rot3D.FromMatrix3x3(Matrix3x3.Identity)
                .ApproximatelyEquals(Rot3D.Identity).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ImplicitToQuaternion_値が取り出せる()
        {
            Rot3D rot = Rot3D.Identity;
            Quaternion q = rot;
            q.w.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void ExplicitFromQuaternion_変換できる()
        {
            var rot = (Rot3D)Quaternion.Identity;
            rot.ApproximatelyEquals(Rot3D.Identity).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じQuaternionはtrue()
        {
            Rot3D.Identity.Should().Be(Rot3D.Identity);
        }

        [Test]
        public void ApproximatelyEquals_回転として等価はtrue()
        {
            var a = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Mul_回転合成_Z軸π_2を2回でπ回転()
        {
            var half = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var full = Rot3D.FromEulerRad(0f, 0f, MathF.PI);
            (half * half).ApproximatelyEquals(full).Should().BeTrue();
        }

        [Test]
        public void Mul_Identityとの積は自身()
        {
            var rot = Rot3D.FromEulerRad(0.1f, 0.2f, 0.3f);
            (rot * Rot3D.Identity).ApproximatelyEquals(rot).Should().BeTrue();
        }

        [Test]
        public void Negate_逆回転()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var inv = -rot;
            (rot * inv).ApproximatelyEquals(Rot3D.Identity).Should().BeTrue();
        }

        [Test]
        public void MulFloat3_ベクトルを回転()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var r   = rot * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulPos_座標を回転()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var r   = rot * new Pos3D(1f, 0f, 0f);
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulVel_速度を回転()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var vel = new Vel3D(new Float3(1f, 0f, 0f));
            var r   = rot * vel;
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulDir_方向を回転()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var r   = rot * Dir3D.Direction3D_6.Right;
            r.Value.x.Should().BeApproximately(0f, Eps);
            r.Value.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulDir_回転後も長さは1()
        {
            var rot = Rot3D.FromEulerRad(0.1f, 0.2f, 0.3f);
            (rot * Dir3D.Direction3D_6.Forward).Value.Magnitude
                .Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // ToAxisAngle
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToAxisAngle_Z軸π_2で正しい軸と角度()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            rot.ToAxisAngle(out Dir3D axis, out float angle);
            axis.Value.z.Should().BeApproximately(1f, Eps);
            angle.Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void ToAxisAngle_Identity_角度は0()
        {
            Rot3D.Identity.ToAxisAngle(out _, out float angle);
            angle.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Angle
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Angle_同じ回転は0()
        {
            var rot = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 4f);
            Rot3D.Angle(rot, rot).Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Angle_π_2の差はπ_2()
        {
            var a = Rot3D.Identity;
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            Rot3D.Angle(a, b).Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Lerp / Slerp
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            var a = Rot3D.Identity;
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            Rot3D.Lerp(a, b, 0f).ApproximatelyEquals(a).Should().BeTrue();
        }

        [Test]
        public void Lerp_t1はb()
        {
            var a = Rot3D.Identity;
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            Rot3D.Lerp(a, b, 1f).ApproximatelyEquals(b).Should().BeTrue();
        }

        [Test]
        public void Slerp_t05は中間の回転()
        {
            var a   = Rot3D.Identity;
            var b   = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var mid = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 4f);
            Rot3D.Slerp(a, b, 0.5f).ApproximatelyEquals(mid).Should().BeTrue();
        }

        [Test]
        public void Slerp_t0はa()
        {
            var a = Rot3D.Identity;
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            Rot3D.Slerp(a, b, 0f).ApproximatelyEquals(a).Should().BeTrue();
        }

        [Test]
        public void Slerp_t1はb()
        {
            var a = Rot3D.Identity;
            var b = Rot3D.FromEulerRad(0f, 0f, MathF.PI / 2f);
            Rot3D.Slerp(a, b, 1f).ApproximatelyEquals(b).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 行列変換
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToMatrix3x3_IdentityはIdentity行列()
        {
            Rot3D.Identity.ToMatrix3x3()
                .ApproximatelyEquals(Matrix3x3.Identity).Should().BeTrue();
        }

        [Test]
        public void ToMatrix4x4_IdentityはIdentity行列()
        {
            Rot3D.Identity.ToMatrix4x4()
                .ApproximatelyEquals(Matrix4x4.Identity).Should().BeTrue();
        }

        [Test]
        public void ToEuler_FromEuler_往復変換()
        {
            var rot = Rot3D.FromEuler(30f, 45f, 60f);
            var e   = rot.ToEuler();
            Rot3D.FromEuler(e.x, e.y, e.z).ApproximatelyEquals(rot)
                .Should().BeTrue();
        }
    }
}