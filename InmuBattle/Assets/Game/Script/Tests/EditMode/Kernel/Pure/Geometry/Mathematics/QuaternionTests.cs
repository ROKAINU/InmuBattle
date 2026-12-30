#nullable enable
using System;
using FluentAssertions;
using NUnit.Framework;
using Game.Kernel;

namespace Game.Kernel.EditTests
{
    [TestFixture]
    public class QuaternionTests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 初期化・定数
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Identity_は_0_0_0_1()
        {
            var q = Quaternion.Identity;
            q.x.Should().Be(0f);
            q.y.Should().Be(0f);
            q.z.Should().Be(0f);
            q.w.Should().Be(1f);
        }

        [Test]
        public void Constructor_正規化済みならそのまま保持()
        {
            var q = new Quaternion(0f, 0f, 0f, 1f);
            q.w.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Constructor_非正規化は自動正規化()
        {
            var q = new Quaternion(0f, 0f, 0f, 2f); // 長さ2
            float mag = MathF.Sqrt(q.x*q.x + q.y*q.y + q.z*q.z + q.w*q.w);
            mag.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Constructor_ゼロベクトルはIdentityになる()
        {
            var q = new Quaternion(0f, 0f, 0f, 0f);
            q.Should().Be(Quaternion.Identity);
        }

        [Test]
        public void Deconstruct_各成分を取り出せる()
        {
            var (x, y, z, w) = Quaternion.Identity;
            x.Should().Be(0f);
            y.Should().Be(0f);
            z.Should().Be(0f);
            w.Should().Be(1f);
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ成分はtrue()
        {
            Quaternion.Identity.Should().Be(Quaternion.Identity);
        }

        [Test]
        public void Equals_q_と_マイナスq_は異なる()
        {
            var q  = Quaternion.Identity;
            var nq = -q;
            q.Should().NotBe(nq);
        }

        [Test]
        public void RotationEquals_q_と_マイナスq_は同じ回転()
        {
            var q  = Quaternion.Identity;
            var nq = -q;
            q.RotationEquals(nq).Should().BeTrue();
        }

        [Test]
        public void RotationEquals_異なる回転はfalse()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI);
            a.RotationEquals(b).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // 共役・逆
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Conjugate_虚部の符号が反転()
        {
            var q = new Quaternion(1f, 2f, 3f, 0f); // 正規化される
            var c = q.Conjugate;
            c.x.Should().BeApproximately(-q.x, Eps);
            c.y.Should().BeApproximately(-q.y, Eps);
            c.z.Should().BeApproximately(-q.z, Eps);
            c.w.Should().BeApproximately( q.w, Eps);
        }

        [Test]
        public void Inverse_q_x_InvQ_はIdentity()
        {
            var q   = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            var inv = q.Inverse;
            (q * inv).RotationEquals(Quaternion.Identity).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 乗算（Hamilton積）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Mul_Identityとの積は自身()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            (q * Quaternion.Identity).RotationEquals(q).Should().BeTrue();
            (Quaternion.Identity * q).RotationEquals(q).Should().BeTrue();
        }

        [Test]
        public void Mul_q_x_InvQ_はIdentity()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitY, MathF.PI / 3f);
            (q * q.Inverse).RotationEquals(Quaternion.Identity).Should().BeTrue();
        }

        [Test]
        public void Mul_回転の合成_Z軸π_2を2回でπ回転()
        {
            var halfTurn = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            var fullTurn = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI);
            (halfTurn * halfTurn).RotationEquals(fullTurn).Should().BeTrue();
        }

        [Test]
        public void Negate_マイナスqは同じ回転を表す()
        {
            var q  = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            var nq = -q;
            q.RotationEquals(nq).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // ベクトル回転
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void MulVec_Identity_はベクトルを変換しない()
        {
            var v = new Float3(1f, 2f, 3f);
            var r = Quaternion.Identity * v;
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void MulVec_Z軸π_2でX軸をY軸方向に回転()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            var r = q * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
            r.z.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void MulVec_X軸π_2でY軸をZ軸方向に回転()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitX, MathF.PI / 2f);
            var r = q * new Float3(0f, 1f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulVec_Y軸π_2でZ軸をX軸方向に回転()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitY, MathF.PI / 2f);
            var r = q * new Float3(0f, 0f, 1f);
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void MulVec_ベクトルの長さが保たれる()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 3f);
            var v = new Float3(1f, 2f, 3f);
            var r = q * v;
            r.Magnitude.Should().BeApproximately(v.Magnitude, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // FromAxisAngle
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void FromAxisAngle_0度はIdentity()
        {
            Quaternion.FromAxisAngle(Float3.UnitZ, 0f)
                .RotationEquals(Quaternion.Identity).Should().BeTrue();
        }

        [Test]
        public void FromAxisAngle_2π回転はIdentity()
        {
            Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI * 2f)
                .RotationEquals(Quaternion.Identity).Should().BeTrue();
        }

        [Test]
        public void FromAxisAngle_非正規化軸でも正しく動作する()
        {
            // 長さ2の軸を渡す（自動正規化されるはず）
            var axis = new Float3(0f, 0f, 2f);
            var q = Quaternion.FromAxisAngle(axis, MathF.PI / 2f);
            var r = q * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // FromEuler
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void FromEuler_ゼロ角はIdentity()
        {
            Quaternion.FromEuler(0f, 0f, 0f)
                .RotationEquals(Quaternion.Identity).Should().BeTrue();
        }

        [Test]
        public void FromEulerRad_Z軸π_2回転でX軸がY軸方向に()
        {
            var q = Quaternion.FromEulerRad(0f, 0f, MathF.PI / 2f);
            var r = q * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // FromMatrix3x3 / ToMatrix3x3
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToMatrix3x3_IdentityはIdentity行列()
        {
            Quaternion.Identity.ToMatrix3x3()
                .ApproximatelyEquals(Matrix3x3.Identity).Should().BeTrue();
        }

        [Test]
        public void ToMatrix3x3_回転後のベクトルが一致する()
        {
            var q   = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            var v   = new Float3(1f, 0f, 0f);
            var rq  = q * v;
            var rm  = q.ToMatrix3x3() * v;
            rq.x.Should().BeApproximately(rm.x, Eps);
            rq.y.Should().BeApproximately(rm.y, Eps);
            rq.z.Should().BeApproximately(rm.z, Eps);
        }

        [Test]
        public void FromMatrix3x3_ToMatrix3x3_往復変換()
        {
            var q1  = Quaternion.FromAxisAngle(Float3.UnitY, MathF.PI / 3f);
            var m   = q1.ToMatrix3x3();
            var q2  = Quaternion.FromMatrix3x3(m);
            q1.RotationEquals(q2).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // ToMatrix4x4 / FromMatrix4x4
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToMatrix4x4_IdentityはIdentity行列()
        {
            Quaternion.Identity.ToMatrix4x4()
                .ApproximatelyEquals(Matrix4x4.Identity).Should().BeTrue();
        }

        [Test]
        public void FromMatrix4x4_往復変換()
        {
            var q1 = Quaternion.FromAxisAngle(Float3.UnitX, MathF.PI / 4f);
            var m  = q1.ToMatrix4x4();
            var q2 = Quaternion.FromMatrix4x4(m);
            q1.RotationEquals(q2).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // ToEuler
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToEuler_IdentityはゼロEuler角()
        {
            var e = Quaternion.Identity.ToEuler();
            e.x.Should().BeApproximately(0f, Eps);
            e.y.Should().BeApproximately(0f, Eps);
            e.z.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void FromEuler_ToEuler_往復変換()
        {
            var q  = Quaternion.FromEuler(30f, 45f, 60f);
            var e  = q.ToEuler();
            var q2 = Quaternion.FromEuler(e.x, e.y, e.z);
            q.RotationEquals(q2).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // ToAxisAngle
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ToAxisAngle_Z軸π_2で正しい軸と角度()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            q.ToAxisAngle(out var axis, out float angle);
            axis.z.Should().BeApproximately(1f, Eps);
            angle.Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void ToAxisAngle_Identity_角度は0()
        {
            Quaternion.Identity.ToAxisAngle(out _, out float angle);
            angle.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // Lerp / Slerp
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Lerp_t0はa()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            Quaternion.Lerp(a, b, 0f).RotationEquals(a).Should().BeTrue();
        }

        [Test]
        public void Lerp_t1はb()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            Quaternion.Lerp(a, b, 1f).RotationEquals(b).Should().BeTrue();
        }

        [Test]
        public void Slerp_t0はa()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            Quaternion.Slerp(a, b, 0f).RotationEquals(a).Should().BeTrue();
        }

        [Test]
        public void Slerp_t1はb()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            Quaternion.Slerp(a, b, 1f).RotationEquals(b).Should().BeTrue();
        }

        [Test]
        public void Slerp_t05は中間の回転()
        {
            var a = Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            var mid = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            Quaternion.Slerp(a, b, 0.5f).RotationEquals(mid).Should().BeTrue();
        }

        [Test]
        public void Slerp_反対方向クォータニオンでも最短経路()
        {
            var a =  Quaternion.FromAxisAngle(Float3.UnitZ, 0f);
            var b = -Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            // -b と b は同じ回転。最短経路を取るため b に到達すること
            var r = Quaternion.Slerp(a, b, 1f);
            r.RotationEquals(Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f))
                .Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // Angle
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Angle_同じ回転は0()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            Quaternion.Angle(q, q).Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Angle_π_2回転の差はπ_2()
        {
            var a = Quaternion.Identity;
            var b = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2f);
            Quaternion.Angle(a, b).Should().BeApproximately(MathF.PI / 2f, Eps);
        }

        [Test]
        public void Angle_q_と_マイナスq_の差は0_同じ回転()
        {
            var q = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 4f);
            Quaternion.Angle(q, -q).Should().BeApproximately(0f, Eps);
        }
    }
}