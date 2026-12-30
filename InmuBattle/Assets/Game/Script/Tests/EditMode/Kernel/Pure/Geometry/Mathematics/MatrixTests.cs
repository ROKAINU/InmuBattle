#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Matrix3x3
    // ================================================================

    [TestFixture]
    public class Matrix3x3Tests
    {
        private const float Eps = 1e-5f;

        // ──────────────────────────────────────────────────────────────
        // 定数
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Identity_対角成分が1_それ以外が0()
        {
            var I = Matrix3x3.Identity;
            I.m00.Should().Be(1f); I.m11.Should().Be(1f); I.m22.Should().Be(1f);
            I.m01.Should().Be(0f); I.m10.Should().Be(0f);
        }

        [Test]
        public void Zero_全成分が0()
        {
            var Z = Matrix3x3.Zero;
            for (int i = 0; i < 9; i++)
                Z.Get(i).Should().Be(0f);
        }

        // ──────────────────────────────────────────────────────────────
        // アクセサ
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Get_インデックスアクセス_正常()
        {
            var m = Matrix3x3.Identity;
            m.Get(0).Should().Be(1f); // m00
            m.Get(4).Should().Be(1f); // m11
            m.Get(8).Should().Be(1f); // m22
        }

        [Test]
        public void Get_インデックス範囲外は例外()
        {
            Action act = () => Matrix3x3.Identity.Get(9);
            act.Should().Throw<IndexOutOfRangeException>();
        }

        [Test]
        public void Get_負のインデックスは例外()
        {
            Action act = () => Matrix3x3.Identity.Get(-1);
            act.Should().Throw<IndexOutOfRangeException>();
        }

        [Test]
        public void Get_rowcol_正常()
        {
            var m = Matrix3x3.Identity;
            m.Get(0, 0).Should().Be(1f);
            m.Get(1, 1).Should().Be(1f);
            m.Get(0, 1).Should().Be(0f);
        }

        [Test]
        public void Get_rowcol_範囲外は例外()
        {
            Action act = () => Matrix3x3.Identity.Get(3, 0);
            act.Should().Throw<IndexOutOfRangeException>();
        }

        // ──────────────────────────────────────────────────────────────
        // 等値
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Equals_同じ行列はtrue()
        {
            Matrix3x3.Identity.Should().Be(Matrix3x3.Identity);
        }

        [Test]
        public void Equals_異なる行列はfalse()
        {
            Matrix3x3.Identity.Should().NotBe(Matrix3x3.Zero);
        }

        [Test]
        public void ApproximatelyEquals_Epsilon内はtrue()
        {
            var a = Matrix3x3.Identity;
            var b = new Matrix3x3(
                1f + 5e-7f, 0f, 0f,
                0f, 1f, 0f,
                0f, 0f, 1f);
            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 四則演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Add_零行列との加算は自身()
        {
            (Matrix3x3.Identity + Matrix3x3.Zero).Should().Be(Matrix3x3.Identity);
        }

        [Test]
        public void Sub_自身との減算は零行列()
        {
            (Matrix3x3.Identity - Matrix3x3.Identity).Should().Be(Matrix3x3.Zero);
        }

        [Test]
        public void Mul_単位行列との積は自身()
        {
            var m = Matrix3x3.Scale(2f, 3f, 4f);
            (m * Matrix3x3.Identity).Should().Be(m);
            (Matrix3x3.Identity * m).Should().Be(m);
        }

        [Test]
        public void Mul_スカラー倍()
        {
            var m = Matrix3x3.Identity * 2f;
            m.m00.Should().BeApproximately(2f, Eps);
            m.m11.Should().BeApproximately(2f, Eps);
            m.m22.Should().BeApproximately(2f, Eps);
        }

        [Test]
        public void Mul_スカラー倍_交換法則()
        {
            var a = Matrix3x3.Identity * 3f;
            var b = 3f * Matrix3x3.Identity;
            a.Should().Be(b);
        }

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = Matrix3x3.Identity / 0f; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Negate_符号反転()
        {
            var m = -Matrix3x3.Identity;
            m.m00.Should().BeApproximately(-1f, Eps);
            m.m11.Should().BeApproximately(-1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // ベクトル積
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void MulVec_単位行列はベクトルを変換しない()
        {
            var v = new Float3(1f, 2f, 3f);
            var r = Matrix3x3.Identity * v;
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void MulVec_スケール行列はベクトルをスケールする()
        {
            var v = new Float3(1f, 2f, 3f);
            var r = Matrix3x3.Scale(2f, 3f, 4f) * v;
            r.x.Should().BeApproximately(2f,  Eps);
            r.y.Should().BeApproximately(6f,  Eps);
            r.z.Should().BeApproximately(12f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 行列式
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Determinant_単位行列は1()
        {
            Matrix3x3.Identity.Determinant.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Determinant_零行列は0()
        {
            Matrix3x3.Zero.Determinant.Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Determinant_スケール行列はxyz積()
        {
            Matrix3x3.Scale(2f, 3f, 4f).Determinant
                .Should().BeApproximately(24f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 逆行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Inverse_単位行列の逆は単位行列()
        {
            Matrix3x3.Identity.Inverse.ApproximatelyEquals(Matrix3x3.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void Inverse_M_x_InvM_は単位行列()
        {
            var m = Matrix3x3.Scale(2f, 3f, 4f);
            (m * m.Inverse).ApproximatelyEquals(Matrix3x3.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void Inverse_特異行列は例外()
        {
            Action act = () => { var _ = Matrix3x3.Zero.Inverse; };
            act.Should().Throw<InvalidOperationException>();
        }

        // ──────────────────────────────────────────────────────────────
        // 転置
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Transpose_行と列が入れ替わる()
        {
            var m = new Matrix3x3(
                1f, 2f, 3f,
                4f, 5f, 6f,
                7f, 8f, 9f);
            var t = m.Transpose;
            t.m01.Should().BeApproximately(4f, Eps);
            t.m10.Should().BeApproximately(2f, Eps);
            t.m02.Should().BeApproximately(7f, Eps);
            t.m20.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Transpose_二重転置は元に戻る()
        {
            var m = Matrix3x3.Scale(2f, 3f, 4f);
            m.Transpose.Transpose.Should().Be(m);
        }

        [Test]
        public void Transpose_単位行列の転置は単位行列()
        {
            Matrix3x3.Identity.Transpose.Should().Be(Matrix3x3.Identity);
        }

        // ──────────────────────────────────────────────────────────────
        // 回転行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void RotationZ_0度は単位行列()
        {
            Matrix3x3.RotationZ(0f).ApproximatelyEquals(Matrix3x3.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void RotationZ_X軸をY軸方向に回転()
        {
            var r = Matrix3x3.RotationZ(MathF.PI / 2f) * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void RotationZ_2π回転は単位行列に近似()
        {
            Matrix3x3.RotationZ(MathF.PI * 2f).ApproximatelyEquals(Matrix3x3.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void RotationX_Y軸をZ軸方向に回転()
        {
            var r = Matrix3x3.RotationX(MathF.PI / 2f) * new Float3(0f, 1f, 0f);
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void RotationY_Z軸をX軸方向に回転()
        {
            var r = Matrix3x3.RotationY(MathF.PI / 2f) * new Float3(0f, 0f, 1f);
            r.z.Should().BeApproximately(0f, Eps);
            r.x.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Rotation2D_はRotationZと同じ()
        {
            float angle = MathF.PI / 4f;
            Matrix3x3.Rotation2D(angle).ApproximatelyEquals(Matrix3x3.RotationZ(angle))
                .Should().BeTrue();
        }

        [Test]
        public void RotationAxisAngle_Z軸でπ_2回転()
        {
            var axis = new Float3(0f, 0f, 1f);
            var r = Matrix3x3.RotationAxisAngle(axis, MathF.PI / 2f) * new Float3(1f, 0f, 0f);
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // スケール行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Scale_各軸にスケールが適用される()
        {
            var m = Matrix3x3.Scale(2f, 3f, 4f);
            m.m00.Should().BeApproximately(2f, Eps);
            m.m11.Should().BeApproximately(3f, Eps);
            m.m22.Should().BeApproximately(4f, Eps);
        }

        [Test]
        public void Scale_Float3版()
        {
            Matrix3x3.Scale(new Float3(2f, 3f, 4f))
                .Should().Be(Matrix3x3.Scale(2f, 3f, 4f));
        }
    }

    // ================================================================
    // Matrix4x4
    // ================================================================

    [TestFixture]
    public class Matrix4x4Tests
    {
        private const float Eps = 1e-4f; // 4x4は計算誤差が大きめ

        // ──────────────────────────────────────────────────────────────
        // 定数
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Identity_対角成分が1_それ以外が0()
        {
            var I = Matrix4x4.Identity;
            I.m00.Should().Be(1f); I.m11.Should().Be(1f);
            I.m22.Should().Be(1f); I.m33.Should().Be(1f);
            I.m01.Should().Be(0f); I.m10.Should().Be(0f);
        }

        [Test]
        public void Zero_全成分が0()
        {
            var Z = Matrix4x4.Zero;
            for (int i = 0; i < 16; i++)
                Z.Get(i).Should().Be(0f);
        }

        // ──────────────────────────────────────────────────────────────
        // アクセサ
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Get_インデックス範囲外は例外()
        {
            Action act = () => Matrix4x4.Identity.Get(16);
            act.Should().Throw<IndexOutOfRangeException>();
        }

        [Test]
        public void Get_rowcol_範囲外は例外()
        {
            Action act = () => Matrix4x4.Identity.Get(4, 0);
            act.Should().Throw<IndexOutOfRangeException>();
        }

        // ──────────────────────────────────────────────────────────────
        // 四則演算
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Mul_単位行列との積は自身()
        {
            var m = Matrix4x4.Scale(2f, 3f, 4f);
            (m * Matrix4x4.Identity).Should().Be(m);
        }

        [Test]
        public void Div_ゼロ除算は例外()
        {
            Action act = () => { var _ = Matrix4x4.Identity / 0f; };
            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Negate_符号反転()
        {
            var m = -Matrix4x4.Identity;
            m.m00.Should().BeApproximately(-1f, Eps);
            m.m33.Should().BeApproximately(-1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // ベクトル積
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void MulVec_単位行列はベクトルを変換しない()
        {
            var v = new Float4(1f, 2f, 3f, 1f);
            var r = Matrix4x4.Identity * v;
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
            r.w.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void MulVec_スケール行列()
        {
            var v = new Float4(1f, 2f, 3f, 1f);
            var r = Matrix4x4.Scale(2f, 3f, 4f) * v;
            r.x.Should().BeApproximately(2f,  Eps);
            r.y.Should().BeApproximately(6f,  Eps);
            r.z.Should().BeApproximately(12f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 行列式
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Determinant_単位行列は1()
        {
            Matrix4x4.Identity.Determinant.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void Determinant_スケール行列はxyzw積()
        {
            Matrix4x4.Scale(2f, 3f, 4f).Determinant
                .Should().BeApproximately(24f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 逆行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Inverse_単位行列の逆は単位行列()
        {
            Matrix4x4.Identity.Inverse.ApproximatelyEquals(Matrix4x4.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void Inverse_M_x_InvM_は単位行列()
        {
            var m = Matrix4x4.Scale(2f, 3f, 4f);
            (m * m.Inverse).ApproximatelyEquals(Matrix4x4.Identity)
                .Should().BeTrue();
        }

        [Test]
        public void Inverse_特異行列は例外()
        {
            Action act = () => { var _ = Matrix4x4.Zero.Inverse; };
            act.Should().Throw<InvalidOperationException>();
        }

        // ──────────────────────────────────────────────────────────────
        // 転置
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Transpose_行と列が入れ替わる()
        {
            var m = Matrix4x4.Translation(new Float3(1f, 2f, 3f));
            var t = m.Transpose;
            // 平行移動成分は m03/m13/m23 → 転置後は m30/m31/m32
            t.m30.Should().BeApproximately(1f, Eps);
            t.m31.Should().BeApproximately(2f, Eps);
            t.m32.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Transpose_二重転置は元に戻る()
        {
            var m = Matrix4x4.Scale(2f, 3f, 4f);
            m.Transpose.Transpose.Should().Be(m);
        }

        // ──────────────────────────────────────────────────────────────
        // 回転行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void RotationZ_X軸をY軸方向に回転()
        {
            var v = new Float4(1f, 0f, 0f, 0f);
            var r = Matrix4x4.RotationZ(MathF.PI / 2f) * v;
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void RotationX_Y軸をZ軸方向に回転()
        {
            var v = new Float4(0f, 1f, 0f, 0f);
            var r = Matrix4x4.RotationX(MathF.PI / 2f) * v;
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void RotationY_Z軸をX軸方向に回転()
        {
            var v = new Float4(0f, 0f, 1f, 0f);
            var r = Matrix4x4.RotationY(MathF.PI / 2f) * v;
            r.z.Should().BeApproximately(0f, Eps);
            r.x.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void RotationAxisAngle_Z軸でπ_2回転()
        {
            var v  = new Float4(1f, 0f, 0f, 0f);
            var r  = Matrix4x4.RotationAxisAngle(new Float3(0f,0f,1f), MathF.PI/2f) * v;
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(1f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // 平行移動
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Translation_点を移動する()
        {
            var v = new Float4(0f, 0f, 0f, 1f);
            var r = Matrix4x4.Translation(new Float3(1f, 2f, 3f)) * v;
            r.x.Should().BeApproximately(1f, Eps);
            r.y.Should().BeApproximately(2f, Eps);
            r.z.Should().BeApproximately(3f, Eps);
        }

        [Test]
        public void Translation_方向ベクトルは移動しない()
        {
            // w=0 の場合は方向ベクトルなので移動しない
            var v = new Float4(0f, 0f, 0f, 0f);
            var r = Matrix4x4.Translation(new Float3(1f, 2f, 3f)) * v;
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(0f, Eps);
            r.z.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // TRS
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void TRS_スケールのみの場合はScale行列と同じ()
        {
            var trs = Matrix4x4.TRS(
                Float3.Zero,
                Matrix3x3.Identity,
                new Float3(2f, 3f, 4f));
            var s = Matrix4x4.Scale(2f, 3f, 4f);
            trs.ApproximatelyEquals(s).Should().BeTrue();
        }

        [Test]
        public void TRS_平行移動のみの場合はTranslation行列と同じ()
        {
            var t = new Float3(1f, 2f, 3f);
            var trs = Matrix4x4.TRS(t, Matrix3x3.Identity, Float3.One);
            var trans = Matrix4x4.Translation(t);
            trs.ApproximatelyEquals(trans).Should().BeTrue();
        }

        // ──────────────────────────────────────────────────────────────
        // 射影行列
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Perspective_nearクリップで点がクリップ空間に正しく変換される()
        {
            float fov    = MathF.PI / 2f; // 90度
            float aspect = 1f;
            float near   = 1f;
            float far    = 100f;

            var m = Matrix4x4.Perspective(fov, aspect, near, far);
            // near 平面上の点 (0, 0, near, 1) の z' は 0 に近いはず（左手系）
            var v = new Float4(0f, 0f, near, 1f);
            var r = m * v;
            // near 平面で z/w ≈ 0
            (r.z / r.w).Should().BeApproximately(0f, Eps);
        }

        [Test]
        public void Orthographic_中心点が原点にマップされる()
        {
            var m = Matrix4x4.Orthographic(-1f, 1f, -1f, 1f, 0f, 1f);
            var v = new Float4(0f, 0f, 0f, 1f);
            var r = m * v;
            r.x.Should().BeApproximately(0f, Eps);
            r.y.Should().BeApproximately(0f, Eps);
        }

        // ──────────────────────────────────────────────────────────────
        // LookAt
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void LookAt_カメラ位置から注視点方向を向く()
        {
            var eye    = new Float3(0f, 0f, -5f);
            var target = Float3.Zero;
            var up     = new Float3(0f, 1f, 0f);

            var m = Matrix4x4.LookAt(eye, target, up);
            // forward = normalize(target - eye) = (0,0,1)
            // LookAt 行列の第3行（forward 成分）を確認
            m.m20.Should().BeApproximately(0f, Eps);
            m.m21.Should().BeApproximately(0f, Eps);
            m.m22.Should().BeApproximately(1f, Eps);
        }

        [Test]
        public void LookAt_upとforwardが平行でもフォールバックして例外を投げない()
        {
            var eye    = new Float3(0f, 5f, 0f);
            var target = Float3.Zero;
            var up     = new Float3(0f, 1f, 0f); // forward と平行

            Action act = () => { var _ = Matrix4x4.LookAt(eye, target, up); };
            act.Should().NotThrow();
        }
    }
}