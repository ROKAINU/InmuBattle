#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// クォータニオン。3D回転を表現。単位クォータニオンで回転を管理。
    /// Format: (x, y, z, w) または (imag, real)
    ///
    /// 右手座標系。
    /// クォータニオン乗算順序:
    /// result = a * b は、先に b を適用し、その後に a を適用する。
    /// Euler角の回転順序: Z-X-Y の内因回転（intrinsic rotation）。
    /// </summary>
    [System.Serializable]
    public readonly struct Quaternion : IEquatable<Quaternion>
    {
        public readonly float x;
        public readonly float y;
        public readonly float z;
        public readonly float w;

        private const float Epsilon = 1e-6f;

        /// <summary>恒等回転 (0, 0, 0, 1)</summary>
        public static Quaternion Identity => new(0f, 0f, 0f, 1f);

        /// <summary>
        /// 初期化。(x, y, z, w)
        /// 正規化されていない場合は自動的に正規化される。
        /// </summary>
        public Quaternion(float x, float y, float z, float w)
        {
            float magSq = x * x + y * y + z * z + w * w;

            if (MathF.Abs(magSq - 1f) < Epsilon)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.w = w;
                return;
            }

            if (magSq < Epsilon)
            {
                this.x = 0f;
                this.y = 0f;
                this.z = 0f;
                this.w = 1f;
                return;
            }

            float invMag = 1f / MathF.Sqrt(magSq);

            this.x = x * invMag;
            this.y = y * invMag;
            this.z = z * invMag;
            this.w = w * invMag;
        }

        /// <summary>分解。タプルのように、個々の成分を直接取得できる。</summary>
        public void Deconstruct(out float x, out float y, out float z, out float w)
        {
            x = this.x;
            y = this.y;
            z = this.z;
            w = this.w;
        }

        #region Equality

        /// <summary>
        /// 生のクォータニオン成分による完全一致比較。
        /// 回転の等価性ではない。
        /// q と -q は異なる値として扱われる。
        /// </summary>
        public override bool Equals(object? obj) => obj is Quaternion other && Equals(other);

        public bool Equals(Quaternion other) =>
            x == other.x && y == other.y && z == other.z && w == other.w;

        public override int GetHashCode() => HashCode.Combine(x, y, z, w);

        public static bool operator ==(Quaternion a, Quaternion b) => a.Equals(b);

        public static bool operator !=(Quaternion a, Quaternion b) => !a.Equals(b);

        /// <summary>
        /// 回転が等しいか。クォータニオンは単位であっても符号反転しても同じ回転を表すため、ドット積が 1 に近いかで判断する。
        /// </summary>
        public bool RotationEquals(Quaternion other, float epsilon = Epsilon)
        {
            float dot =
                x * other.x +
                y * other.y +
                z * other.z +
                w * other.w;

            return MathF.Abs(dot) >= 1f - epsilon;
        }

        #endregion

        #region Conjugate & Inverse

        /// <summary>共役クォータニオン。回転を逆にする。(-x, -y, -z, w)</summary>
        public Quaternion Conjugate => new(-x, -y, -z, w);

        /// <summary>
        /// 逆クォータニオン。単位クォータニオンの場合は共役と同じ。
        /// </summary>
        public Quaternion Inverse => Conjugate;

        #endregion

        #region Arithmetic

        /// <summary>
        /// クォータニオン乗算（Hamilton積）。
        /// 回転の合成。
        /// b を適用した後に a を適用。
        /// </summary>
        public static Quaternion operator *(Quaternion a, Quaternion b)
        {
            return new Quaternion(
                a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
                a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
                a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w,
                a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        }

        /// <summary>
        /// ベクトルを回転。
        /// </summary>
        public static Float3 operator *(Quaternion q, Float3 v)
        {
            Float3 u = new(q.x, q.y, q.z);

            Float3 uv = Float3.Cross(u, v);
            Float3 uuv = Float3.Cross(u, uv);

            uv *= 2f * q.w;
            uuv *= 2f;

            return v + uv + uuv;
        }

        /// <summary>
        /// 同一回転を表す符号反転。
        /// q と -q は同じ回転。
        /// 数学的には別クォータニオン。
        /// </summary>
        public static Quaternion operator -(Quaternion q)
        {
            return new Quaternion(-q.x, -q.y, -q.z, -q.w);
        }

        #endregion

        #region Creators

        /// <summary>
        /// 軸と角度からクォータニオンを作成。
        /// axisが正規化されていない場合でも自動的に正規化される。
        /// angleはラジアン。
        /// </summary>
        public static Quaternion FromAxisAngle(
            Float3 axis,
            float angleRad)
        {
            axis = axis.Normalized;

            float halfAngle = angleRad * 0.5f;

            float sin = MathF.Sin(halfAngle);
            float cos = MathF.Cos(halfAngle);

            return new Quaternion(
                axis.x * sin,
                axis.y * sin,
                axis.z * sin,
                cos);
        }

        /// <summary>
        /// Euler角（度数法）からクォータニオンを作成。
        /// 回転順序: Z-X-Y
        /// </summary>
        public static Quaternion FromEuler(float x, float y, float z)
        {
            float xRad = x * MathF.PI / 180f;
            float yRad = y * MathF.PI / 180f;
            float zRad = z * MathF.PI / 180f;

            return FromEulerRad(xRad, yRad, zRad);
        }

        /// <summary>
        /// Euler角（ラジアン）からクォータニオンを作成。
        /// 回転順序: Z-X-Y
        /// </summary>
        public static Quaternion FromEulerRad(float xRad, float yRad, float zRad)
        {
            // Z-X-Y オイラー角の合成
            Quaternion qx = FromAxisAngle(Float3.UnitX, xRad);
            Quaternion qy = FromAxisAngle(Float3.UnitY, yRad);
            Quaternion qz = FromAxisAngle(Float3.UnitZ, zRad);

            return qz * qx * qy;
        }

        /// <summary>
        /// 3x3回転行列からクォータニオンを作成。
        /// </summary>
        public static Quaternion FromMatrix3x3(Matrix3x3 m)
        {
            float trace = m.m00 + m.m11 + m.m22;

            if (trace > 0f)
            {
                float s = 0.5f / MathF.Sqrt(trace + 1f);
                return new Quaternion(
                    (m.m21 - m.m12) * s,
                    (m.m02 - m.m20) * s,
                    (m.m10 - m.m01) * s,
                    0.25f / s);
            }
            else if (m.m00 > m.m11 && m.m00 > m.m22)
            {
                float s = 2f * MathF.Sqrt(1f + m.m00 - m.m11 - m.m22);
                return new Quaternion(
                    0.25f * s,
                    (m.m01 + m.m10) / s,
                    (m.m02 + m.m20) / s,
                    (m.m21 - m.m12) / s);
            }
            else if (m.m11 > m.m22)
            {
                float s = 2f * MathF.Sqrt(1f + m.m11 - m.m00 - m.m22);
                return new Quaternion(
                    (m.m01 + m.m10) / s,
                    0.25f * s,
                    (m.m12 + m.m21) / s,
                    (m.m02 - m.m20) / s);
            }
            else
            {
                float s = 2f * MathF.Sqrt(1f + m.m22 - m.m00 - m.m11);
                return new Quaternion(
                    (m.m02 + m.m20) / s,
                    (m.m12 + m.m21) / s,
                    0.25f * s,
                    (m.m10 - m.m01) / s);
            }
        }

        /// <summary>
        /// 4x4変換行列の回転部分からクォータニオンを作成。
        /// </summary>
        public static Quaternion FromMatrix4x4(Matrix4x4 m)
        {
            return FromMatrix3x3(new Matrix3x3(
                m.m00, m.m01, m.m02,
                m.m10, m.m11, m.m12,
                m.m20, m.m21, m.m22));
        }

        #endregion

        #region Conversions

        /// <summary>クォータニオンを3x3回転行列に変換。</summary>
        public Matrix3x3 ToMatrix3x3()
        {
            float xx = x * x;
            float yy = y * y;
            float zz = z * z;
            float xy = x * y;
            float xz = x * z;
            float yz = y * z;
            float wx = w * x;
            float wy = w * y;
            float wz = w * z;

            return new Matrix3x3(
                1f - 2f * (yy + zz), 2f * (xy - wz), 2f * (xz + wy),
                2f * (xy + wz), 1f - 2f * (xx + zz), 2f * (yz - wx),
                2f * (xz - wy), 2f * (yz + wx), 1f - 2f * (xx + yy));
        }

        /// <summary>クォータニオンを4x4変換行列に変換。平行移動はなし。</summary>
        public Matrix4x4 ToMatrix4x4()
        {
            Matrix3x3 m3 = ToMatrix3x3();

            return new Matrix4x4(
                m3.m00, m3.m01, m3.m02, 0f,
                m3.m10, m3.m11, m3.m12, 0f,
                m3.m20, m3.m21, m3.m22, 0f,
                0f, 0f, 0f, 1f);
        }

        /// <summary>
        /// クォータニオンをEuler角（度数法）に変換。
        /// 回転順序: Z-X-Y
        /// </summary>
        public Float3 ToEuler()
        {
            Matrix3x3 m = ToMatrix3x3();

            // Z-X-Y intrinsic
            float xRad = MathF.Asin(
                Math.Clamp(m.m21, -1f, 1f));

            float cosX = MathF.Cos(xRad);

            float yRad;
            float zRad;

            if (MathF.Abs(cosX) > Epsilon)
            {
                yRad = MathF.Atan2(
                    -m.m20,
                    m.m22);

                zRad = MathF.Atan2(
                    -m.m01,
                    m.m11);
            }
            else
            {
                // Gimbal Lock
                yRad = 0f;

                zRad = MathF.Atan2(
                    m.m10,
                    m.m00);
            }

            const float Rad2Deg = 180f / MathF.PI;

            return new Float3(
                xRad * Rad2Deg,
                yRad * Rad2Deg,
                zRad * Rad2Deg);
        }

        /// <summary>軸と角度を取得。angleはラジアン。</summary>
        public void ToAxisAngle(out Float3 axis, out float angle)
        {
            Quaternion q = this;

            float sinHalfSq = q.x * q.x + q.y * q.y + q.z * q.z;
            float sinHalf = MathF.Sqrt(sinHalfSq);

            if (sinHalf < Epsilon)
            {
                axis = Float3.UnitZ;
                angle = 0f;
            }
            else
            {
                axis = new Float3(q.x, q.y, q.z) / sinHalf;
                angle = 2f * MathF.Atan2(sinHalf, q.w);
            }
        }

        #endregion

        #region Interpolation

        /// <summary>
        /// 線形補間（球面線形補間の近似）。
        /// 短い距離のみで使用。長い距離はSlerp を使う。
        /// </summary>
        public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
        {
            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

            Quaternion c = b;
            if (dot < 0f)
            {
                c = -b;
                dot = -dot;
            }

            return Blend(a, 1f - t, c, t);
        }

        /// <summary>
        /// 球面線形補間（Spherical Linear Interpolation）。
        /// 2つのクォータニオン間を滑らかに補間。
        /// </summary>
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t)
        {
            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

            Quaternion c = b;
            if (dot < 0f)
            {
                c = -b;
                dot = -dot;
            }

            dot = Math.Clamp(dot, -1f, 1f);
            float theta = MathF.Acos(dot);
            float sinTheta = MathF.Sin(theta);

            if (MathF.Abs(sinTheta) < Epsilon)
                return Lerp(a, b, t);

            float w1 = MathF.Sin((1f - t) * theta) / sinTheta;
            float w2 = MathF.Sin(t * theta) / sinTheta;

            return Blend(a, w1, c, w2);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// 2つのクォータニオン間の角度（ラジアン）。
        /// </summary>
        public static float Angle(Quaternion a, Quaternion b)
        {
            float dot = MathF.Abs(
                a.x * b.x +
                a.y * b.y +
                a.z * b.z +
                a.w * b.w);

            dot = Math.Clamp(dot, 0f, 1f);

            if (dot > 1f - Epsilon)
                return 0f;

            return 2f * MathF.Acos(dot);
        }

        #endregion

        #region String Representation

        public override string ToString() => $"({x}, {y}, {z}, {w})";

        #endregion

        #region Private Helpers
        private static Quaternion Blend(
            Quaternion a,
            float wa,
            Quaternion b,
            float wb)
        {
            return new Quaternion(
                a.x * wa + b.x * wb,
                a.y * wa + b.y * wb,
                a.z * wa + b.z * wb,
                a.w * wa + b.w * wb);
        }
        #endregion
    }
}