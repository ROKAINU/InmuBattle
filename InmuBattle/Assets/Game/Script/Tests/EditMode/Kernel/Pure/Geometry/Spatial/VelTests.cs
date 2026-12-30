#nullable enable
using System;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    // ================================================================
    // Vel2D
    // ================================================================
    [TestFixture]
    public class Vel2DTests
    {
        // -------------------------------------------------------
        // 定数・ファクトリ
        // -------------------------------------------------------

        [Test]
        public void Zero_XYともに0()
        {
            var v = Vel2D.Zero;

            v.Value.x.Should().Be(0f);
            v.Value.y.Should().Be(0f);
        }

        // -------------------------------------------------------
        // コンストラクタ
        // -------------------------------------------------------

        [Test]
        public void Constructor_Float2_Valueが保持される()
        {
            var v = new Vel2D(new Float2(3f, 4f));

            v.Value.x.Should().Be(3f);
            v.Value.y.Should().Be(4f);
        }

        [Test]
        public void Constructor_XY_Valueが保持される()
        {
            var v = new Vel2D(1f, 2f);

            v.Value.x.Should().Be(1f);
            v.Value.y.Should().Be(2f);
        }

        [Test]
        public void Constructor_DirectionMagnitude_大きさが正しい()
        {
            var dir = Dir2D.Directions2D_4.Right; // (1, 0)
            var v   = new Vel2D(dir, 5f);

            v.Magnitude.Should().BeApproximately(5f, 1e-5f);
        }

        // -------------------------------------------------------
        // Deconstruct
        // -------------------------------------------------------

        [Test]
        public void Deconstruct_XYが分解できる()
        {
            var v = new Vel2D(3f, -4f);
            var (x, y) = v;

            x.Should().Be(3f);
            y.Should().Be(-4f);
        }

        // -------------------------------------------------------
        // 暗黙変換 / 明示変換
        // -------------------------------------------------------

        [Test]
        public void ImplicitToFloat2_変換後に同じ値()
        {
            var v = new Vel2D(1f, 2f);
            Float2 f = v;

            f.x.Should().Be(1f);
            f.y.Should().Be(2f);
        }

        [Test]
        public void ExplicitFromFloat2_変換後に同じ値()
        {
            var f = new Float2(5f, 6f);
            var v = (Vel2D)f;

            v.Value.x.Should().Be(5f);
            v.Value.y.Should().Be(6f);
        }

        // -------------------------------------------------------
        // プロパティ
        // -------------------------------------------------------

        [Test]
        public void Magnitude_3_4のとき5()
        {
            var v = new Vel2D(3f, 4f);

            v.Magnitude.Should().BeApproximately(5f, 1e-5f);
        }

        [Test]
        public void MagnitudeSquared_3_4のとき25()
        {
            var v = new Vel2D(3f, 4f);

            v.MagnitudeSquared.Should().BeApproximately(25f, 1e-5f);
        }

        [Test]
        public void IsZero_ゼロベクトルのときtrue()
        {
            Vel2D.Zero.IsZero.Should().BeTrue();
        }

        [Test]
        public void IsZero_非ゼロのときfalse()
        {
            new Vel2D(0.001f, 0f).IsZero.Should().BeFalse();
        }

        [Test]
        public void Direction_非ゼロ速度の方向が正しい()
        {
            var v = new Vel2D(3f, 0f);

            v.Direction.Should().Be(Dir2D.Directions2D_4.Right);
        }

        // -------------------------------------------------------
        // 等値判定
        // -------------------------------------------------------

        [Test]
        public void Equals_同じ値のとき等しい()
        {
            var a = new Vel2D(1f, 2f);
            var b = new Vel2D(1f, 2f);

            a.Equals(b).Should().BeTrue();
        }

        [Test]
        public void Equals_異なる値のとき等しくない()
        {
            var a = new Vel2D(1f, 2f);
            var b = new Vel2D(1f, 3f);

            a.Equals(b).Should().BeFalse();
        }

        [Test]
        public void OperatorEqual_同じ値のときtrue()
        {
            (new Vel2D(1f, 2f) == new Vel2D(1f, 2f)).Should().BeTrue();
        }

        [Test]
        public void OperatorNotEqual_異なる値のときtrue()
        {
            (new Vel2D(1f, 2f) != new Vel2D(9f, 9f)).Should().BeTrue();
        }

        [Test]
        public void EqualsObject_同じ値のボックス化でtrue()
        {
            object a = new Vel2D(1f, 2f);
            var    b = new Vel2D(1f, 2f);

            b.Equals(a).Should().BeTrue();
        }

        [Test]
        public void EqualsObject_nullでfalse()
        {
            new Vel2D(1f, 2f).Equals(null).Should().BeFalse();
        }

        [Test]
        public void ApproximatelyEquals_微小誤差でtrue()
        {
            var a = new Vel2D(1f, 2f);
            var b = new Vel2D(1f + 1e-7f, 2f - 1e-7f);

            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_大きな差でfalse()
        {
            var a = new Vel2D(1f, 0f);
            var b = new Vel2D(2f, 0f);

            a.ApproximatelyEquals(b).Should().BeFalse();
        }

        [Test]
        public void GetHashCode_同じ値のとき同じハッシュ()
        {
            var a = new Vel2D(3f, 4f);
            var b = new Vel2D(3f, 4f);

            a.GetHashCode().Should().Be(b.GetHashCode());
        }

        // -------------------------------------------------------
        // 算術演算
        // -------------------------------------------------------

        [Test]
        public void Add_成分ごとに加算される()
        {
            var result = new Vel2D(1f, 2f) + new Vel2D(3f, 4f);

            result.Value.x.Should().BeApproximately(4f, 1e-6f);
            result.Value.y.Should().BeApproximately(6f, 1e-6f);
        }

        [Test]
        public void Subtract_成分ごとに減算される()
        {
            var result = new Vel2D(5f, 3f) - new Vel2D(2f, 1f);

            result.Value.x.Should().BeApproximately(3f, 1e-6f);
            result.Value.y.Should().BeApproximately(2f, 1e-6f);
        }

        [Test]
        public void MultiplyRight_スカラー倍の大きさが正しい()
        {
            var result = new Vel2D(1f, 0f) * 3f;

            result.Magnitude.Should().BeApproximately(3f, 1e-6f);
        }

        [Test]
        public void MultiplyLeft_スカラー倍が可換()
        {
            var a = new Vel2D(2f, 1f) * 4f;
            var b = 4f * new Vel2D(2f, 1f);

            a.Should().Be(b);
        }

        [Test]
        public void Divide_スカラー除算の大きさが正しい()
        {
            var result = new Vel2D(6f, 0f) / 2f;

            result.Magnitude.Should().BeApproximately(3f, 1e-6f);
        }

        [Test]
        public void Divide_ゼロ除算でDivideByZeroException()
        {
            Action act = () => { var _ = new Vel2D(1f, 0f) / 0f; };

            act.Should().Throw<DivideByZeroException>();
        }

        [TestCase(1e-7f)]
        [TestCase(-1e-7f)]
        public void Divide_Epsilon未満の除数でDivideByZeroException(float divisor)
        {
            Action act = () => { var _ = new Vel2D(1f, 0f) / divisor; };

            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Negate_符号反転で成分が逆になる()
        {
            var result = -new Vel2D(3f, -4f);

            result.Value.x.Should().BeApproximately(-3f, 1e-6f);
            result.Value.y.Should().BeApproximately(4f, 1e-6f);
        }

        // -------------------------------------------------------
        // ClampMagnitude
        // -------------------------------------------------------

        [Test]
        public void ClampMagnitude_大きさが制限値以下のとき変化しない()
        {
            var v      = new Vel2D(3f, 4f); // magnitude = 5
            var result = v.ClampMagnitude(10f);

            result.Magnitude.Should().BeApproximately(5f, 1e-5f);
        }

        [Test]
        public void ClampMagnitude_大きさが制限値超のとき制限される()
        {
            var v      = new Vel2D(3f, 4f); // magnitude = 5
            var result = v.ClampMagnitude(2f);

            result.Magnitude.Should().BeApproximately(2f, 1e-5f);
        }

        // -------------------------------------------------------
        // Dot
        // -------------------------------------------------------

        [Test]
        public void Dot_直交ベクトルのとき0()
        {
            var a = new Vel2D(1f, 0f);
            var b = new Vel2D(0f, 1f);

            Vel2D.Dot(a, b).Should().BeApproximately(0f, 1e-6f);
        }

        [Test]
        public void Dot_同一ベクトルのとき大きさの二乗()
        {
            var v = new Vel2D(3f, 4f); // magnitude = 5 → dot = 25

            Vel2D.Dot(v, v).Should().BeApproximately(25f, 1e-5f);
        }

        [Test]
        public void Dot_逆向きベクトルのとき負()
        {
            var a = new Vel2D(1f, 0f);
            var b = new Vel2D(-1f, 0f);

            Vel2D.Dot(a, b).Should().BeApproximately(-1f, 1e-6f);
        }

        // -------------------------------------------------------
        // Rotate
        // -------------------------------------------------------

        [Test]
        public void Rotate_90度回転でX軸がY軸に変わる()
        {
            var v      = new Vel2D(1f, 0f);
            var result = v.Rotate(MathF.PI / 2f);

            result.Value.x.Should().BeApproximately(0f, 1e-5f);
            result.Value.y.Should().BeApproximately(1f, 1e-5f);
        }

        [Test]
        public void Rotate_180度回転で符号が反転する()
        {
            var v      = new Vel2D(2f, 0f);
            var result = v.Rotate(MathF.PI);

            result.Value.x.Should().BeApproximately(-2f, 1e-5f);
            result.Value.y.Should().BeApproximately(0f, 1e-5f);
        }

        [Test]
        public void Rotate_0度回転で変化しない()
        {
            var v      = new Vel2D(3f, 4f);
            var result = v.Rotate(0f);

            result.Value.x.Should().BeApproximately(3f, 1e-5f);
            result.Value.y.Should().BeApproximately(4f, 1e-5f);
        }

        [Test]
        public void Rotate_大きさは変化しない()
        {
            var v      = new Vel2D(3f, 4f);
            var result = v.Rotate(1.23f);

            result.Magnitude.Should().BeApproximately(v.Magnitude, 1e-5f);
        }

        // -------------------------------------------------------
        // ToString
        // -------------------------------------------------------

        [Test]
        public void ToString_Vel2Dプレフィックスを含む()
        {
            new Vel2D(1f, 2f).ToString().Should().StartWith("Vel2D");
        }
    }

    // ================================================================
    // Vel3D
    // ================================================================
    [TestFixture]
    public class Vel3DTests
    {
        // -------------------------------------------------------
        // 定数・ファクトリ
        // -------------------------------------------------------

        [Test]
        public void Zero_XYZともに0()
        {
            var v = Vel3D.Zero;

            v.Value.x.Should().Be(0f);
            v.Value.y.Should().Be(0f);
            v.Value.z.Should().Be(0f);
        }

        // -------------------------------------------------------
        // コンストラクタ
        // -------------------------------------------------------

        [Test]
        public void Constructor_Float3_Valueが保持される()
        {
            var v = new Vel3D(new Float3(1f, 2f, 3f));

            v.Value.x.Should().Be(1f);
            v.Value.y.Should().Be(2f);
            v.Value.z.Should().Be(3f);
        }

        [Test]
        public void Constructor_XYZ_Valueが保持される()
        {
            var v = new Vel3D(4f, 5f, 6f);

            v.Value.x.Should().Be(4f);
            v.Value.y.Should().Be(5f);
            v.Value.z.Should().Be(6f);
        }

        [Test]
        public void Constructor_DirectionMagnitude_大きさが正しい()
        {
            var dir = Dir3D.Direction3D_6.Right; // (1, 0, 0)
            var v   = new Vel3D(dir, 7f);

            v.Magnitude.Should().BeApproximately(7f, 1e-5f);
        }

        // -------------------------------------------------------
        // Deconstruct
        // -------------------------------------------------------

        [Test]
        public void Deconstruct_XYZが分解できる()
        {
            var v = new Vel3D(1f, -2f, 3f);
            var (x, y, z) = v;

            x.Should().Be(1f);
            y.Should().Be(-2f);
            z.Should().Be(3f);
        }

        // -------------------------------------------------------
        // 暗黙変換 / 明示変換
        // -------------------------------------------------------

        [Test]
        public void ImplicitToFloat3_変換後に同じ値()
        {
            var v = new Vel3D(1f, 2f, 3f);
            Float3 f = v;

            f.x.Should().Be(1f);
            f.y.Should().Be(2f);
            f.z.Should().Be(3f);
        }

        [Test]
        public void ExplicitFromFloat3_変換後に同じ値()
        {
            var f = new Float3(7f, 8f, 9f);
            var v = (Vel3D)f;

            v.Value.x.Should().Be(7f);
            v.Value.y.Should().Be(8f);
            v.Value.z.Should().Be(9f);
        }

        // -------------------------------------------------------
        // プロパティ
        // -------------------------------------------------------

        [Test]
        public void Magnitude_3_4_0のとき5()
        {
            var v = new Vel3D(3f, 4f, 0f);

            v.Magnitude.Should().BeApproximately(5f, 1e-5f);
        }

        [Test]
        public void MagnitudeSquared_1_2_2のとき9()
        {
            // 1² + 2² + 2² = 9
            var v = new Vel3D(1f, 2f, 2f);

            v.MagnitudeSquared.Should().BeApproximately(9f, 1e-5f);
        }

        [Test]
        public void IsZero_ゼロベクトルのときtrue()
        {
            Vel3D.Zero.IsZero.Should().BeTrue();
        }

        [Test]
        public void IsZero_非ゼロのときfalse()
        {
            new Vel3D(0f, 0.001f, 0f).IsZero.Should().BeFalse();
        }

        [Test]
        public void Direction_非ゼロ速度の方向が正しい()
        {
            var v = new Vel3D(5f, 0f, 0f);

            v.Direction.Should().Be(Dir3D.Direction3D_6.Right);
        }

        // -------------------------------------------------------
        // 等値判定
        // -------------------------------------------------------

        [Test]
        public void Equals_同じ値のとき等しい()
        {
            var a = new Vel3D(1f, 2f, 3f);
            var b = new Vel3D(1f, 2f, 3f);

            a.Equals(b).Should().BeTrue();
        }

        [Test]
        public void Equals_異なる値のとき等しくない()
        {
            var a = new Vel3D(1f, 2f, 3f);
            var b = new Vel3D(1f, 2f, 4f);

            a.Equals(b).Should().BeFalse();
        }

        [Test]
        public void OperatorEqual_同じ値のときtrue()
        {
            (new Vel3D(1f, 2f, 3f) == new Vel3D(1f, 2f, 3f)).Should().BeTrue();
        }

        [Test]
        public void OperatorNotEqual_異なる値のときtrue()
        {
            (new Vel3D(1f, 2f, 3f) != new Vel3D(9f, 9f, 9f)).Should().BeTrue();
        }

        [Test]
        public void EqualsObject_nullでfalse()
        {
            new Vel3D(1f, 2f, 3f).Equals(null).Should().BeFalse();
        }

        [Test]
        public void ApproximatelyEquals_微小誤差でtrue()
        {
            var a = new Vel3D(1f, 2f, 3f);
            var b = new Vel3D(1f + 1e-7f, 2f - 1e-7f, 3f + 1e-7f);

            a.ApproximatelyEquals(b).Should().BeTrue();
        }

        [Test]
        public void ApproximatelyEquals_大きな差でfalse()
        {
            var a = new Vel3D(1f, 0f, 0f);
            var b = new Vel3D(2f, 0f, 0f);

            a.ApproximatelyEquals(b).Should().BeFalse();
        }

        [Test]
        public void GetHashCode_同じ値のとき同じハッシュ()
        {
            var a = new Vel3D(1f, 2f, 3f);
            var b = new Vel3D(1f, 2f, 3f);

            a.GetHashCode().Should().Be(b.GetHashCode());
        }

        // -------------------------------------------------------
        // 算術演算
        // -------------------------------------------------------

        [Test]
        public void Add_成分ごとに加算される()
        {
            var result = new Vel3D(1f, 2f, 3f) + new Vel3D(4f, 5f, 6f);

            result.Value.x.Should().BeApproximately(5f, 1e-6f);
            result.Value.y.Should().BeApproximately(7f, 1e-6f);
            result.Value.z.Should().BeApproximately(9f, 1e-6f);
        }

        [Test]
        public void Subtract_成分ごとに減算される()
        {
            var result = new Vel3D(5f, 5f, 5f) - new Vel3D(1f, 2f, 3f);

            result.Value.x.Should().BeApproximately(4f, 1e-6f);
            result.Value.y.Should().BeApproximately(3f, 1e-6f);
            result.Value.z.Should().BeApproximately(2f, 1e-6f);
        }

        [Test]
        public void MultiplyRight_スカラー倍の大きさが正しい()
        {
            var result = new Vel3D(1f, 0f, 0f) * 5f;

            result.Magnitude.Should().BeApproximately(5f, 1e-6f);
        }

        [Test]
        public void MultiplyLeft_スカラー倍が可換()
        {
            var a = new Vel3D(2f, 1f, 3f) * 4f;
            var b = 4f * new Vel3D(2f, 1f, 3f);

            a.Should().Be(b);
        }

        [Test]
        public void Divide_スカラー除算の大きさが正しい()
        {
            var result = new Vel3D(6f, 0f, 0f) / 3f;

            result.Magnitude.Should().BeApproximately(2f, 1e-6f);
        }

        [Test]
        public void Divide_ゼロ除算でDivideByZeroException()
        {
            Action act = () => { var _ = new Vel3D(1f, 0f, 0f) / 0f; };

            act.Should().Throw<DivideByZeroException>();
        }

        [TestCase(1e-7f)]
        [TestCase(-1e-7f)]
        public void Divide_Epsilon未満の除数でDivideByZeroException(float divisor)
        {
            Action act = () => { var _ = new Vel3D(1f, 0f, 0f) / divisor; };

            act.Should().Throw<DivideByZeroException>();
        }

        [Test]
        public void Negate_符号反転で成分が逆になる()
        {
            var result = -new Vel3D(1f, -2f, 3f);

            result.Value.x.Should().BeApproximately(-1f, 1e-6f);
            result.Value.y.Should().BeApproximately(2f, 1e-6f);
            result.Value.z.Should().BeApproximately(-3f, 1e-6f);
        }

        // -------------------------------------------------------
        // ClampMagnitude
        // -------------------------------------------------------

        [Test]
        public void ClampMagnitude_大きさが制限値以下のとき変化しない()
        {
            var v      = new Vel3D(3f, 4f, 0f); // magnitude = 5
            var result = v.ClampMagnitude(10f);

            result.Magnitude.Should().BeApproximately(5f, 1e-5f);
        }

        [Test]
        public void ClampMagnitude_大きさが制限値超のとき制限される()
        {
            var v      = new Vel3D(3f, 4f, 0f); // magnitude = 5
            var result = v.ClampMagnitude(2f);

            result.Magnitude.Should().BeApproximately(2f, 1e-5f);
        }

        // -------------------------------------------------------
        // Dot
        // -------------------------------------------------------

        [Test]
        public void Dot_直交ベクトルのとき0()
        {
            var a = new Vel3D(1f, 0f, 0f);
            var b = new Vel3D(0f, 1f, 0f);

            Vel3D.Dot(a, b).Should().BeApproximately(0f, 1e-6f);
        }

        [Test]
        public void Dot_同一ベクトルのとき大きさの二乗()
        {
            // 1² + 2² + 2² = 9
            var v = new Vel3D(1f, 2f, 2f);

            Vel3D.Dot(v, v).Should().BeApproximately(9f, 1e-5f);
        }

        [Test]
        public void Dot_逆向きベクトルのとき負()
        {
            var a = new Vel3D(1f, 0f, 0f);
            var b = new Vel3D(-1f, 0f, 0f);

            Vel3D.Dot(a, b).Should().BeApproximately(-1f, 1e-6f);
        }

        // -------------------------------------------------------
        // ToString
        // -------------------------------------------------------

        [Test]
        public void ToString_Vel3Dプレフィックスを含む()
        {
            new Vel3D(1f, 2f, 3f).ToString().Should().StartWith("Vel3D");
        }

        // -------------------------------------------------------
        // 複合シナリオ
        // -------------------------------------------------------

        [Test]
        public void 加算してから除算しても大きさが保たれる()
        {
            // v1 + v2 の合成速度を正規化した後の大きさを確認
            var v1     = new Vel3D(3f, 0f, 0f);
            var v2     = new Vel3D(0f, 4f, 0f);
            var sum    = v1 + v2; // (3,4,0) magnitude=5
            var halved = sum / 5f; // magnitude=1

            halved.Magnitude.Should().BeApproximately(1f, 1e-5f);
        }

        [Test]
        public void 速度反転後に加算するとゼロに近い()
        {
            var v      = new Vel3D(3f, 4f, 5f);
            var result = v + (-v);

            result.IsZero.Should().BeTrue();
        }
    }
}