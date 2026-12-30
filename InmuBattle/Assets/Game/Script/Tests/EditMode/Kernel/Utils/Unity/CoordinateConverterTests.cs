#nullable enable
using System;
using FluentAssertions;
using NUnit.Framework;
using UnityEngine;
using Game.Kernel;
using Game.Kernel.Utils.Unity;

namespace Game.Kernel.Utils.Unity.EditTests
{
    [TestFixture]
    public sealed class CoordinateConverterTests
    {
        private const float Epsilon = 1e-5f;

        // ---------------------------------------------------------------
        // Float2 / Vector2
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Float2Tests
        {
            [Test]
            public void ToUnity_Float2_ReturnsEquivalentVector2()
            {
                var f = new Float2(1.5f, -2.3f);
                var v = CoordinateConverter.ToUnity(f);

                v.x.Should().BeApproximately(f.x, Epsilon);
                v.y.Should().BeApproximately(f.y, Epsilon);
            }

            [Test]
            public void FromUnity_Vector2_ReturnsEquivalentFloat2()
            {
                var v = new Vector2(3.0f, -4.0f);
                var f = CoordinateConverter.FromUnity(v);

                f.x.Should().BeApproximately(v.x, Epsilon);
                f.y.Should().BeApproximately(v.y, Epsilon);
            }

            [Test]
            public void ToUnity_ThenFromUnity_RoundTrip()
            {
                var original = new Float2(7.7f, -8.8f);
                var roundTripped = CoordinateConverter.FromUnity(CoordinateConverter.ToUnity(original));

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
            }

            [Test]
            public void ToUnity_Zero_ReturnsZeroVector2()
            {
                var result = CoordinateConverter.ToUnity(new Float2(0f, 0f));
                result.Should().Be(Vector2.zero);
            }
        }

        // ---------------------------------------------------------------
        // Float3 / Vector3
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Float3Tests
        {
            [Test]
            public void ToUnity_Float3_ReturnsEquivalentVector3()
            {
                var f = new Float3(1f, 2f, 3f);
                var v = CoordinateConverter.ToUnity(f);

                v.x.Should().BeApproximately(f.x, Epsilon);
                v.y.Should().BeApproximately(f.y, Epsilon);
                v.z.Should().BeApproximately(f.z, Epsilon);
            }

            [Test]
            public void FromUnity_Vector3_ReturnsEquivalentFloat3()
            {
                var v = new Vector3(-1f, 0f, 5f);
                var f = CoordinateConverter.FromUnity(v);

                f.x.Should().BeApproximately(v.x, Epsilon);
                f.y.Should().BeApproximately(v.y, Epsilon);
                f.z.Should().BeApproximately(v.z, Epsilon);
            }

            [Test]
            public void ToUnity_ThenFromUnity_RoundTrip()
            {
                var original = new Float3(1.1f, 2.2f, 3.3f);
                var roundTripped = CoordinateConverter.FromUnity(CoordinateConverter.ToUnity(original));

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
                roundTripped.z.Should().BeApproximately(original.z, Epsilon);
            }
        }

        // ---------------------------------------------------------------
        // Int2 / Vector2Int
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Int2Tests
        {
            [Test]
            public void ToUnity_Int2_ReturnsEquivalentVector2Int()
            {
                var i = new Int2(3, -5);
                var v = CoordinateConverter.ToUnity(i);

                v.x.Should().Be(i.x);
                v.y.Should().Be(i.y);
            }

            [Test]
            public void FromUnity_Vector2Int_ReturnsEquivalentInt2()
            {
                var v = new Vector2Int(-7, 12);
                var i = CoordinateConverter.FromUnity(v);

                i.x.Should().Be(v.x);
                i.y.Should().Be(v.y);
            }

            [Test]
            public void ToUnity_ThenFromUnity_RoundTrip()
            {
                var original = new Int2(100, -200);
                var roundTripped = CoordinateConverter.FromUnity(CoordinateConverter.ToUnity(original));

                roundTripped.x.Should().Be(original.x);
                roundTripped.y.Should().Be(original.y);
            }
        }

        // ---------------------------------------------------------------
        // Int3 / Vector3Int
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Int3Tests
        {
            [Test]
            public void ToUnity_Int3_ReturnsEquivalentVector3Int()
            {
                var i = new Int3(1, -2, 3);
                var v = CoordinateConverter.ToUnity(i);

                v.x.Should().Be(i.x);
                v.y.Should().Be(i.y);
                v.z.Should().Be(i.z);
            }

            [Test]
            public void FromUnity_Vector3Int_ReturnsEquivalentInt3()
            {
                var v = new Vector3Int(10, 20, -30);
                var i = CoordinateConverter.FromUnity(v);

                i.x.Should().Be(v.x);
                i.y.Should().Be(v.y);
                i.z.Should().Be(v.z);
            }

            [Test]
            public void ToUnity_ThenFromUnity_RoundTrip()
            {
                var original = new Int3(-1, 0, 999);
                var roundTripped = CoordinateConverter.FromUnity(CoordinateConverter.ToUnity(original));

                roundTripped.x.Should().Be(original.x);
                roundTripped.y.Should().Be(original.y);
                roundTripped.z.Should().Be(original.z);
            }
        }

        // ---------------------------------------------------------------
        // Quaternion
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class QuaternionTests
        {
            [Test]
            public void ToUnity_KernelQuaternion_ReturnsEquivalentUnityQuaternion()
            {
                var kq = new Game.Kernel.Quaternion(0.1f, 0.2f, 0.3f, 0.9274f); // 正規化不要（変換のみ）
                var uq = CoordinateConverter.ToUnity(kq);

                uq.x.Should().BeApproximately(kq.x, Epsilon);
                uq.y.Should().BeApproximately(kq.y, Epsilon);
                uq.z.Should().BeApproximately(kq.z, Epsilon);
                uq.w.Should().BeApproximately(kq.w, Epsilon);
            }

            [Test]
            public void FromUnity_UnityQuaternion_ReturnsEquivalentKernelQuaternion()
            {
                var uq = UnityEngine.Quaternion.Euler(30f, 60f, 90f);
                var kq = CoordinateConverter.FromUnity(uq);

                kq.x.Should().BeApproximately(uq.x, Epsilon);
                kq.y.Should().BeApproximately(uq.y, Epsilon);
                kq.z.Should().BeApproximately(uq.z, Epsilon);
                kq.w.Should().BeApproximately(uq.w, Epsilon);
            }

            [Test]
            public void ToUnity_ThenFromUnity_RoundTrip()
            {
                var original = UnityEngine.Quaternion.Euler(45f, 90f, 180f);
                var roundTripped = CoordinateConverter.ToUnity(CoordinateConverter.FromUnity(original));

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
                roundTripped.z.Should().BeApproximately(original.z, Epsilon);
                roundTripped.w.Should().BeApproximately(original.w, Epsilon);
            }

            [Test]
            public void ToUnity_Identity_ReturnsUnityIdentity()
            {
                var kq = new Game.Kernel.Quaternion(0f, 0f, 0f, 1f);
                var uq = CoordinateConverter.ToUnity(kq);

                uq.Should().Be(UnityEngine.Quaternion.identity);
            }
        }

        // ---------------------------------------------------------------
        // Dir2D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Dir2DTests
        {
            [Test]
            public void ToUnity_Dir2D_ReturnsNormalizedVector2()
            {
                var dir = Dir2D.TryCreate(new Float2(1f, 0f)).Match(d => d, () => throw new Exception());
                var v = CoordinateConverter.ToUnity(dir);

                v.magnitude.Should().BeApproximately(1f, Epsilon);
                v.x.Should().BeApproximately(1f, Epsilon);
                v.y.Should().BeApproximately(0f, Epsilon);
            }

            [Test]
            public void FromUnityAsDir2D_NormalizedVector2_ReturnsDir2D()
            {
                var v = new Vector2(0f, 1f);
                var dir = CoordinateConverter.FromUnityAsDir2D(v);
                var result = CoordinateConverter.ToUnity(dir);

                result.x.Should().BeApproximately(0f, Epsilon);
                result.y.Should().BeApproximately(1f, Epsilon);
            }

            [Test]
            public void FromUnityAsDir2D_NonNormalizedVector2_AutoNormalizes()
            {
                var v = new Vector2(3f, 4f); // magnitude = 5
                var dir = CoordinateConverter.FromUnityAsDir2D(v);
                var result = CoordinateConverter.ToUnity(dir);

                result.magnitude.Should().BeApproximately(1f, Epsilon);
            }

            [Test]
            public void FromUnityAsDir2D_ZeroVector_ThrowsInvalidOperationException()
            {
                Action act = () => CoordinateConverter.FromUnityAsDir2D(Vector2.zero);
                act.Should().Throw<InvalidOperationException>();
            }
        }

        // ---------------------------------------------------------------
        // Dir3D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Dir3DTests
        {
            [Test]
            public void ToUnity_Dir3D_ReturnsNormalizedVector3()
            {
                var dir = Dir3D.TryCreate(new Float3(0f, 0f, 1f)).Match(d => d, () => throw new Exception());
                var v = CoordinateConverter.ToUnity(dir);

                v.magnitude.Should().BeApproximately(1f, Epsilon);
                v.z.Should().BeApproximately(1f, Epsilon);
            }

            [Test]
            public void FromUnityAsDir3D_NonNormalizedVector3_AutoNormalizes()
            {
                var v = new Vector3(1f, 1f, 1f);
                var dir = CoordinateConverter.FromUnityAsDir3D(v);
                var result = CoordinateConverter.ToUnity(dir);

                result.magnitude.Should().BeApproximately(1f, Epsilon);
            }

            [Test]
            public void FromUnityAsDir3D_ZeroVector_ThrowsInvalidOperationException()
            {
                Action act = () => CoordinateConverter.FromUnityAsDir3D(Vector3.zero);
                act.Should().Throw<InvalidOperationException>();
            }
        }

        // ---------------------------------------------------------------
        // Pos2D / Pos3D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Pos2DTests
        {
            [Test]
            public void ToUnity_Pos2D_ReturnsEquivalentVector2()
            {
                var pos = new Pos2D(new Float2(5f, -3f));
                var v = CoordinateConverter.ToUnity(pos);

                v.x.Should().BeApproximately(5f, Epsilon);
                v.y.Should().BeApproximately(-3f, Epsilon);
            }

            [Test]
            public void FromUnityAsPos2D_ThenToUnity_RoundTrip()
            {
                var v = new Vector2(1.5f, 2.5f);
                var roundTripped = CoordinateConverter.ToUnity(CoordinateConverter.FromUnityAsPos2D(v));

                roundTripped.x.Should().BeApproximately(v.x, Epsilon);
                roundTripped.y.Should().BeApproximately(v.y, Epsilon);
            }
        }

        [TestFixture]
        public sealed class Pos3DTests
        {
            [Test]
            public void ToUnity_Pos3D_ReturnsEquivalentVector3()
            {
                var pos = new Pos3D(new Float3(1f, 2f, 3f));
                var v = CoordinateConverter.ToUnity(pos);

                v.x.Should().BeApproximately(1f, Epsilon);
                v.y.Should().BeApproximately(2f, Epsilon);
                v.z.Should().BeApproximately(3f, Epsilon);
            }

            [Test]
            public void FromUnityAsPos3D_ThenToUnity_RoundTrip()
            {
                var v = new Vector3(-9f, 0f, 4f);
                var roundTripped = CoordinateConverter.ToUnity(CoordinateConverter.FromUnityAsPos3D(v));

                roundTripped.x.Should().BeApproximately(v.x, Epsilon);
                roundTripped.y.Should().BeApproximately(v.y, Epsilon);
                roundTripped.z.Should().BeApproximately(v.z, Epsilon);
            }
        }

        // ---------------------------------------------------------------
        // Rot2D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Rot2DTests
        {
            [Test]
            public void ToUnity_Rot2D_Zero_ReturnsIdentityQuaternion()
            {
                var rot = Rot2D.FromDegrees(0f);
                var q = CoordinateConverter.ToUnity(rot);

                q.eulerAngles.z.Should().BeApproximately(0f, Epsilon);
            }

            [Test]
            public void ToUnity_Rot2D_90Degrees_ReturnsCorrectQuaternion()
            {
                var rot = Rot2D.FromDegrees(90f);
                var q = CoordinateConverter.ToUnity(rot);

                // Z軸回転90度
                q.eulerAngles.z.Should().BeApproximately(90f, Epsilon);
            }

            [Test]
            public void FromUnityAsRot2D_ZAxisRotation_ExtractsCorrectDegrees()
            {
                var q = UnityEngine.Quaternion.Euler(0f, 0f, 45f);
                var rot = CoordinateConverter.FromUnityAsRot2D(q);

                rot.Degrees.Should().BeApproximately(45f, Epsilon);
            }

            [Test]
            public void ToUnity_ThenFromUnityAsRot2D_RoundTrip()
            {
                var original = Rot2D.FromDegrees(120f);
                var q = CoordinateConverter.ToUnity(original);
                var roundTripped = CoordinateConverter.FromUnityAsRot2D(q);

                roundTripped.Degrees.Should().BeApproximately(original.Degrees, Epsilon);
            }
        }

        // ---------------------------------------------------------------
        // Rot3D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Rot3DTests
        {
            [Test]
            public void ToUnity_Rot3D_ReturnsEquivalentUnityQuaternion()
            {
                var uq = UnityEngine.Quaternion.Euler(30f, 60f, 90f);
                var kq = CoordinateConverter.FromUnity(uq);
                var rot = new Rot3D(kq);
                var result = CoordinateConverter.ToUnity(rot);

                result.x.Should().BeApproximately(uq.x, Epsilon);
                result.y.Should().BeApproximately(uq.y, Epsilon);
                result.z.Should().BeApproximately(uq.z, Epsilon);
                result.w.Should().BeApproximately(uq.w, Epsilon);
            }

            [Test]
            public void FromUnityAsRot3D_ThenToUnity_RoundTrip()
            {
                var original = UnityEngine.Quaternion.Euler(15f, 30f, 45f);
                var rot = CoordinateConverter.FromUnityAsRot3D(original);
                var roundTripped = CoordinateConverter.ToUnity(rot);

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
                roundTripped.z.Should().BeApproximately(original.z, Epsilon);
                roundTripped.w.Should().BeApproximately(original.w, Epsilon);
            }
        }

        // ---------------------------------------------------------------
        // Vel2D / Vel3D
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class Vel2DTests
        {
            [Test]
            public void ToUnity_Vel2D_ReturnsEquivalentVector2()
            {
                var vel = new Vel2D(new Float2(3f, -1f));
                var v = CoordinateConverter.ToUnity(vel);

                v.x.Should().BeApproximately(3f, Epsilon);
                v.y.Should().BeApproximately(-1f, Epsilon);
            }

            [Test]
            public void FromUnityAsVel2D_ThenToUnity_RoundTrip()
            {
                var original = new Vector2(2f, -5f);
                var roundTripped = CoordinateConverter.ToUnity(CoordinateConverter.FromUnityAsVel2D(original));

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
            }

            [Test]
            public void FromUnityAsVel2D_ZeroVector_DoesNotThrow()
            {
                Action act = () => CoordinateConverter.FromUnityAsVel2D(Vector2.zero);
                act.Should().NotThrow();
            }
        }

        [TestFixture]
        public sealed class Vel3DTests
        {
            [Test]
            public void ToUnity_Vel3D_ReturnsEquivalentVector3()
            {
                var vel = new Vel3D(new Float3(1f, 2f, -3f));
                var v = CoordinateConverter.ToUnity(vel);

                v.x.Should().BeApproximately(1f, Epsilon);
                v.y.Should().BeApproximately(2f, Epsilon);
                v.z.Should().BeApproximately(-3f, Epsilon);
            }

            [Test]
            public void FromUnityAsVel3D_ThenToUnity_RoundTrip()
            {
                var original = new Vector3(0f, 10f, -5f);
                var roundTripped = CoordinateConverter.ToUnity(CoordinateConverter.FromUnityAsVel3D(original));

                roundTripped.x.Should().BeApproximately(original.x, Epsilon);
                roundTripped.y.Should().BeApproximately(original.y, Epsilon);
                roundTripped.z.Should().BeApproximately(original.z, Epsilon);
            }
        }

        // ---------------------------------------------------------------
        // Matrix4x4 Helpers
        // ---------------------------------------------------------------

        [TestFixture]
        public sealed class MatrixHelperTests
        {
            [Test]
            public void TRS_IdentityComponents_ReturnsIdentityMatrix()
            {
                var m = CoordinateConverter.TRS(
                    Vector3.zero,
                    UnityEngine.Quaternion.identity,
                    Vector3.one);

                m.Should().Be(UnityEngine.Matrix4x4.identity);
            }

            [Test]
            public void TRS_Translation_ReturnsCorrectPosition()
            {
                var t = new Vector3(1f, 2f, 3f);
                var m = CoordinateConverter.TRS(t, UnityEngine.Quaternion.identity, Vector3.one);

                m.GetPosition().x.Should().BeApproximately(1f, Epsilon);
                m.GetPosition().y.Should().BeApproximately(2f, Epsilon);
                m.GetPosition().z.Should().BeApproximately(3f, Epsilon);
            }

            [Test]
            public void RotationX_HalfPi_ReturnsCorrectMatrix()
            {
                var m = CoordinateConverter.RotationX(Mathf.PI / 2f);
                var q = m.rotation;

                // X軸90度回転 ≒ Euler(90, 0, 0)
                q.eulerAngles.x.Should().BeApproximately(90f, 0.01f);
            }

            [Test]
            public void RotationY_HalfPi_ReturnsCorrectMatrix()
            {
                var m = CoordinateConverter.RotationY(Mathf.PI / 2f);
                var q = m.rotation;

                q.eulerAngles.y.Should().BeApproximately(90f, 0.01f);
            }

            [Test]
            public void RotationZ_HalfPi_ReturnsCorrectMatrix()
            {
                var m = CoordinateConverter.RotationZ(Mathf.PI / 2f);
                var q = m.rotation;

                q.eulerAngles.z.Should().BeApproximately(90f, 0.01f);
            }

            [Test]
            public void Perspective_ValidParams_ReturnsNonIdentityMatrix()
            {
                var m = CoordinateConverter.Perspective(
                    fovRad: Mathf.PI / 3f,
                    aspect: 16f / 9f,
                    near: 0.1f,
                    far: 1000f);

                m.Should().NotBe(UnityEngine.Matrix4x4.identity);
            }

            [Test]
            public void Orthographic_ValidParams_ReturnsNonIdentityMatrix()
            {
                var m = CoordinateConverter.Orthographic(
                    l: -10f, r: 10f,
                    b: -10f, t: 10f,
                    n: 0.1f, f: 100f);

                m.Should().NotBe(UnityEngine.Matrix4x4.identity);
            }
        }
    }
}