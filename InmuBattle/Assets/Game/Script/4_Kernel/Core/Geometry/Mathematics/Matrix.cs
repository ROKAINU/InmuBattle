#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 3x3行列。回転、スケーリング、2D変換に使用。
    /// 行優先（row-major）で格納。
    /// </summary>
    [System.Serializable]
    public readonly struct Matrix3x3 : IEquatable<Matrix3x3>
    {
        // 行優先で9つの要素を格納
        public readonly float m00, m01, m02;
        public readonly float m10, m11, m12;
        public readonly float m20, m21, m22;

        private const float Epsilon = 1e-6f;

        /// <summary>単位行列</summary>
        public static Matrix3x3 Identity => new(
            1f, 0f, 0f,
            0f, 1f, 0f,
            0f, 0f, 1f);

        /// <summary>零行列</summary>
        public static Matrix3x3 Zero => new(
            0f, 0f, 0f,
            0f, 0f, 0f,
            0f, 0f, 0f);

        /// <summary>初期化。行優先で指定。</summary>
        public Matrix3x3(
            float m00, float m01, float m02,
            float m10, float m11, float m12,
            float m20, float m21, float m22)
        {
            this.m00 = m00; this.m01 = m01; this.m02 = m02;
            this.m10 = m10; this.m11 = m11; this.m12 = m12;
            this.m20 = m20; this.m21 = m21; this.m22 = m22;
        }

        /// <summary>
        /// インデックスでアクセス。行優先: index = row * 3 + col
        /// </summary>
        public float Get(int index)
        {
            if (index < 0 || index >= 9)
                throw new IndexOutOfRangeException($"Matrix3x3 index {index} out of range [0, 8]");

            return index switch
            {
                0 => m00, 1 => m01, 2 => m02,
                3 => m10, 4 => m11, 5 => m12,
                6 => m20, 7 => m21, 8 => m22,
                _ => throw new IndexOutOfRangeException()
            };
        }

        /// <summary>
        /// (row, col) でアクセス。
        /// </summary>
        public float Get(int row, int col)
        {
            if (row < 0 || row >= 3 || col < 0 || col >= 3)
                throw new IndexOutOfRangeException($"Matrix3x3[{row}, {col}] out of range");

            return Get(row * 3 + col);
        }

        #region Equality

        public override bool Equals(object? obj) => obj is Matrix3x3 other && Equals(other);

        public bool Equals(Matrix3x3 other) =>
            m00 == other.m00 && m01 == other.m01 && m02 == other.m02 &&
            m10 == other.m10 && m11 == other.m11 && m12 == other.m12 &&
            m20 == other.m20 && m21 == other.m21 && m22 == other.m22;

        public override int GetHashCode()
        {
            var h = new HashCode();
            h.Add(m00); h.Add(m01); h.Add(m02);
            h.Add(m10); h.Add(m11); h.Add(m12);
            h.Add(m20); h.Add(m21); h.Add(m22);
            return h.ToHashCode();
        }

        public static bool operator ==(Matrix3x3 a, Matrix3x3 b) => a.Equals(b);

        public static bool operator !=(Matrix3x3 a, Matrix3x3 b) => !a.Equals(b);

        /// <summary>Epsilon比較による近似等値判定。</summary>
        public bool ApproximatelyEquals(Matrix3x3 other) =>
            MathF.Abs(m00 - other.m00) < Epsilon &&
            MathF.Abs(m01 - other.m01) < Epsilon &&
            MathF.Abs(m02 - other.m02) < Epsilon &&
            MathF.Abs(m10 - other.m10) < Epsilon &&
            MathF.Abs(m11 - other.m11) < Epsilon &&
            MathF.Abs(m12 - other.m12) < Epsilon &&
            MathF.Abs(m20 - other.m20) < Epsilon &&
            MathF.Abs(m21 - other.m21) < Epsilon &&
            MathF.Abs(m22 - other.m22) < Epsilon;

        #endregion

        #region Arithmetic

        /// <summary>行列加算</summary>
        public static Matrix3x3 operator +(Matrix3x3 a, Matrix3x3 b) => new(
            a.m00 + b.m00, a.m01 + b.m01, a.m02 + b.m02,
            a.m10 + b.m10, a.m11 + b.m11, a.m12 + b.m12,
            a.m20 + b.m20, a.m21 + b.m21, a.m22 + b.m22);

        /// <summary>行列減算</summary>
        public static Matrix3x3 operator -(Matrix3x3 a, Matrix3x3 b) => new(
            a.m00 - b.m00, a.m01 - b.m01, a.m02 - b.m02,
            a.m10 - b.m10, a.m11 - b.m11, a.m12 - b.m12,
            a.m20 - b.m20, a.m21 - b.m21, a.m22 - b.m22);

        /// <summary>行列乗算。左行列の列数と右行列の行数が一致する必要がある。</summary>
        public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b) => new(
            a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20,
            a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21,
            a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22,

            a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20,
            a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21,
            a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22,

            a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20,
            a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21,
            a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22);

        /// <summary>行列とベクトルの積。ベクトルは列ベクトルとして扱う。</summary>
        public static Float3 operator *(Matrix3x3 m, Float3 v) => new(
            m.m00 * v.x + m.m01 * v.y + m.m02 * v.z,
            m.m10 * v.x + m.m11 * v.y + m.m12 * v.z,
            m.m20 * v.x + m.m21 * v.y + m.m22 * v.z);

        /// <summary>スカラー倍</summary>
        public static Matrix3x3 operator *(Matrix3x3 m, float scalar) => new(
            m.m00 * scalar, m.m01 * scalar, m.m02 * scalar,
            m.m10 * scalar, m.m11 * scalar, m.m12 * scalar,
            m.m20 * scalar, m.m21 * scalar, m.m22 * scalar);

        /// <summary>スカラー倍</summary>
        public static Matrix3x3 operator *(float scalar, Matrix3x3 m) => m * scalar;

        /// <summary>スカラー除算</summary>
        public static Matrix3x3 operator /(Matrix3x3 m, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Matrix3x3 division by zero.");

            return m * (1f / scalar);
        }

        /// <summary>符号反転</summary>
        public static Matrix3x3 operator -(Matrix3x3 m) => new(
            -m.m00, -m.m01, -m.m02,
            -m.m10, -m.m11, -m.m12,
            -m.m20, -m.m21, -m.m22);

        #endregion

        #region Determinant & Inverse

        /// <summary>行列式を計算。</summary>
        public float Determinant =>
            m00 * (m11 * m22 - m12 * m21) -
            m01 * (m10 * m22 - m12 * m20) +
            m02 * (m10 * m21 - m11 * m20);

        /// <summary>逆行列を計算。行列式が0の場合は例外を投げる。</summary>
        public Matrix3x3 Inverse
        {
            get
            {
                float det = Determinant;

                if (MathF.Abs(det) < Epsilon)
                    throw new InvalidOperationException("Matrix3x3 is singular and cannot be inverted.");

                float invDet = 1f / det;

                return new Matrix3x3(
                    (m11 * m22 - m12 * m21) * invDet,
                    (m02 * m21 - m01 * m22) * invDet,
                    (m01 * m12 - m02 * m11) * invDet,

                    (m12 * m20 - m10 * m22) * invDet,
                    (m00 * m22 - m02 * m20) * invDet,
                    (m02 * m10 - m00 * m12) * invDet,

                    (m10 * m21 - m11 * m20) * invDet,
                    (m01 * m20 - m00 * m21) * invDet,
                    (m00 * m11 - m01 * m10) * invDet);
            }
        }

        #endregion

        #region Transpose

        /// <summary>転置行列。</summary>
        public Matrix3x3 Transpose => new(
            m00, m10, m20,
            m01, m11, m21,
            m02, m12, m22);

        #endregion

        #region Creators

        /// <summary>回転行列を作成。角度はラジアン。Z軸周りの2D回転。</summary>
        public static Matrix3x3 Rotation2D(float angleRad) => RotationZ(angleRad);

        /// <summary>Z軸周りの回転行列。角度はラジアン。3D。</summary>
        public static Matrix3x3 RotationZ(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix3x3(
                cos,  -sin, 0f,
                sin,   cos, 0f,
                0f,    0f,  1f);
        }

        /// <summary>X軸周りの回転行列。角度はラジアン。</summary>
        public static Matrix3x3 RotationX(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix3x3(
                1f,  0f,   0f,
                0f,  cos, -sin,
                0f,  sin,  cos);
        }

        /// <summary>Y軸周りの回転行列。角度はラジアン。</summary>
        public static Matrix3x3 RotationY(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix3x3(
                 cos, 0f, sin,
                 0f,  1f, 0f,
                -sin, 0f, cos);
        }

        /// <summary>
        /// Euler角（度数法）からの回転行列。
        /// 回転順序: Z-X-Y（ゲーム開発での一般的な順序）
        /// </summary>
        public static Matrix3x3 RotationEuler(float x, float y, float z)
        {
            float xRad = x * MathF.PI / 180f;
            float yRad = y * MathF.PI / 180f;
            float zRad = z * MathF.PI / 180f;

            return RotationEulerRad(xRad, yRad, zRad);
        }

        /// <summary>
        /// Euler角（ラジアン）からの回転行列。
        /// 回転順序: Z-X-Y
        /// </summary>
        public static Matrix3x3 RotationEulerRad(float xRad, float yRad, float zRad)
        {
            return RotationZ(zRad) * RotationX(xRad) * RotationY(yRad);
        }

        /// <summary>スケーリング行列。</summary>
        public static Matrix3x3 Scale(float x, float y, float z) => new(
            x,  0f, 0f,
            0f, y,  0f,
            0f, 0f, z);

        /// <summary>スケーリング行列。Float3版。</summary>
        public static Matrix3x3 Scale(Float3 scale) => Scale(scale.x, scale.y, scale.z);

        /// <summary>
        /// 任意軸周りの回転行列（Rodriguesの回転公式）。
        /// axisは単位ベクトルである必要があります。
        /// </summary>
        public static Matrix3x3 RotationAxisAngle(Float3 axis, float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);
            float oneMinusCos = 1f - cos;

            float x = axis.x, y = axis.y, z = axis.z;

            return new Matrix3x3(
                cos + x * x * oneMinusCos,
                x * y * oneMinusCos - z * sin,
                x * z * oneMinusCos + y * sin,

                y * x * oneMinusCos + z * sin,
                cos + y * y * oneMinusCos,
                y * z * oneMinusCos - x * sin,

                z * x * oneMinusCos - y * sin,
                z * y * oneMinusCos + x * sin,
                cos + z * z * oneMinusCos);
        }

        #endregion

        #region String Representation

        public override string ToString() =>
            $"[{m00:F3}, {m01:F3}, {m02:F3}]\n" +
            $"[{m10:F3}, {m11:F3}, {m12:F3}]\n" +
            $"[{m20:F3}, {m21:F3}, {m22:F3}]";

        #endregion
    }

    /// <summary>
    /// 4x4行列。3D変換、射影変換に使用。
    /// 行優先（row-major）で格納。
    /// </summary>
    [System.Serializable]
    public readonly struct Matrix4x4 : IEquatable<Matrix4x4>
    {
        // 行優先で16の要素を格納
        public readonly float m00, m01, m02, m03;
        public readonly float m10, m11, m12, m13;
        public readonly float m20, m21, m22, m23;
        public readonly float m30, m31, m32, m33;

        private const float Epsilon = 1e-6f;

        /// <summary>単位行列</summary>
        public static Matrix4x4 Identity => new(
            1f, 0f, 0f, 0f,
            0f, 1f, 0f, 0f,
            0f, 0f, 1f, 0f,
            0f, 0f, 0f, 1f);

        /// <summary>零行列</summary>
        public static Matrix4x4 Zero => new(
            0f, 0f, 0f, 0f,
            0f, 0f, 0f, 0f,
            0f, 0f, 0f, 0f,
            0f, 0f, 0f, 0f);

        /// <summary>初期化。行優先で指定。</summary>
        public Matrix4x4(
            float m00, float m01, float m02, float m03,
            float m10, float m11, float m12, float m13,
            float m20, float m21, float m22, float m23,
            float m30, float m31, float m32, float m33)
        {
            this.m00 = m00; this.m01 = m01; this.m02 = m02; this.m03 = m03;
            this.m10 = m10; this.m11 = m11; this.m12 = m12; this.m13 = m13;
            this.m20 = m20; this.m21 = m21; this.m22 = m22; this.m23 = m23;
            this.m30 = m30; this.m31 = m31; this.m32 = m32; this.m33 = m33;
        }

        /// <summary>
        /// インデックスでアクセス。行優先: index = row * 4 + col
        /// </summary>
        public float Get(int index)
        {
            if (index < 0 || index >= 16)
                throw new IndexOutOfRangeException($"Matrix4x4 index {index} out of range [0, 15]");

            return index switch
            {
                0 => m00, 1 => m01, 2 => m02, 3 => m03,
                4 => m10, 5 => m11, 6 => m12, 7 => m13,
                8 => m20, 9 => m21, 10 => m22, 11 => m23,
                12 => m30, 13 => m31, 14 => m32, 15 => m33,
                _ => throw new IndexOutOfRangeException()
            };
        }

        /// <summary>
        /// (row, col) でアクセス。
        /// </summary>
        public float Get(int row, int col)
        {
            if (row < 0 || row >= 4 || col < 0 || col >= 4)
                throw new IndexOutOfRangeException($"Matrix4x4[{row}, {col}] out of range");

            return Get(row * 4 + col);
        }

        #region Equality

        public override bool Equals(object? obj) => obj is Matrix4x4 other && Equals(other);

        public bool Equals(Matrix4x4 other) =>
            m00 == other.m00 && m01 == other.m01 && m02 == other.m02 && m03 == other.m03 &&
            m10 == other.m10 && m11 == other.m11 && m12 == other.m12 && m13 == other.m13 &&
            m20 == other.m20 && m21 == other.m21 && m22 == other.m22 && m23 == other.m23 &&
            m30 == other.m30 && m31 == other.m31 && m32 == other.m32 && m33 == other.m33;

        public override int GetHashCode()
        {
            var h = new HashCode();
            h.Add(m00); h.Add(m01); h.Add(m02); h.Add(m03);
            h.Add(m10); h.Add(m11); h.Add(m12); h.Add(m13);
            h.Add(m20); h.Add(m21); h.Add(m22); h.Add(m23);
            h.Add(m30); h.Add(m31); h.Add(m32); h.Add(m33);
            return h.ToHashCode();
        }

        public static bool operator ==(Matrix4x4 a, Matrix4x4 b) => a.Equals(b);

        public static bool operator !=(Matrix4x4 a, Matrix4x4 b) => !a.Equals(b);

        /// <summary>Epsilon比較による近似等値判定。</summary>
        public bool ApproximatelyEquals(Matrix4x4 other) =>
            MathF.Abs(m00 - other.m00) < Epsilon &&
            MathF.Abs(m01 - other.m01) < Epsilon &&
            MathF.Abs(m02 - other.m02) < Epsilon &&
            MathF.Abs(m03 - other.m03) < Epsilon &&
            MathF.Abs(m10 - other.m10) < Epsilon &&
            MathF.Abs(m11 - other.m11) < Epsilon &&
            MathF.Abs(m12 - other.m12) < Epsilon &&
            MathF.Abs(m13 - other.m13) < Epsilon &&
            MathF.Abs(m20 - other.m20) < Epsilon &&
            MathF.Abs(m21 - other.m21) < Epsilon &&
            MathF.Abs(m22 - other.m22) < Epsilon &&
            MathF.Abs(m23 - other.m23) < Epsilon &&
            MathF.Abs(m30 - other.m30) < Epsilon &&
            MathF.Abs(m31 - other.m31) < Epsilon &&
            MathF.Abs(m32 - other.m32) < Epsilon &&
            MathF.Abs(m33 - other.m33) < Epsilon;

        #endregion

        #region Arithmetic

        /// <summary>行列加算</summary>
        public static Matrix4x4 operator +(Matrix4x4 a, Matrix4x4 b) => new(
            a.m00 + b.m00, a.m01 + b.m01, a.m02 + b.m02, a.m03 + b.m03,
            a.m10 + b.m10, a.m11 + b.m11, a.m12 + b.m12, a.m13 + b.m13,
            a.m20 + b.m20, a.m21 + b.m21, a.m22 + b.m22, a.m23 + b.m23,
            a.m30 + b.m30, a.m31 + b.m31, a.m32 + b.m32, a.m33 + b.m33);

        /// <summary>行列減算</summary>
        public static Matrix4x4 operator -(Matrix4x4 a, Matrix4x4 b) => new(
            a.m00 - b.m00, a.m01 - b.m01, a.m02 - b.m02, a.m03 - b.m03,
            a.m10 - b.m10, a.m11 - b.m11, a.m12 - b.m12, a.m13 - b.m13,
            a.m20 - b.m20, a.m21 - b.m21, a.m22 - b.m22, a.m23 - b.m23,
            a.m30 - b.m30, a.m31 - b.m31, a.m32 - b.m32, a.m33 - b.m33);

        /// <summary>行列乗算。</summary>
        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b) => new(
            a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20 + a.m03 * b.m30,
            a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21 + a.m03 * b.m31,
            a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22 + a.m03 * b.m32,
            a.m00 * b.m03 + a.m01 * b.m13 + a.m02 * b.m23 + a.m03 * b.m33,

            a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20 + a.m13 * b.m30,
            a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21 + a.m13 * b.m31,
            a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22 + a.m13 * b.m32,
            a.m10 * b.m03 + a.m11 * b.m13 + a.m12 * b.m23 + a.m13 * b.m33,

            a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20 + a.m23 * b.m30,
            a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21 + a.m23 * b.m31,
            a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22 + a.m23 * b.m32,
            a.m20 * b.m03 + a.m21 * b.m13 + a.m22 * b.m23 + a.m23 * b.m33,

            a.m30 * b.m00 + a.m31 * b.m10 + a.m32 * b.m20 + a.m33 * b.m30,
            a.m30 * b.m01 + a.m31 * b.m11 + a.m32 * b.m21 + a.m33 * b.m31,
            a.m30 * b.m02 + a.m31 * b.m12 + a.m32 * b.m22 + a.m33 * b.m32,
            a.m30 * b.m03 + a.m31 * b.m13 + a.m32 * b.m23 + a.m33 * b.m33);

        /// <summary>行列とベクトルの積。ベクトルは列ベクトルとして扱う。</summary>
        public static Float4 operator *(Matrix4x4 m, Float4 v) => new(
            m.m00 * v.x + m.m01 * v.y + m.m02 * v.z + m.m03 * v.w,
            m.m10 * v.x + m.m11 * v.y + m.m12 * v.z + m.m13 * v.w,
            m.m20 * v.x + m.m21 * v.y + m.m22 * v.z + m.m23 * v.w,
            m.m30 * v.x + m.m31 * v.y + m.m32 * v.z + m.m33 * v.w);

        /// <summary>スカラー倍</summary>
        public static Matrix4x4 operator *(Matrix4x4 m, float scalar) => new(
            m.m00 * scalar, m.m01 * scalar, m.m02 * scalar, m.m03 * scalar,
            m.m10 * scalar, m.m11 * scalar, m.m12 * scalar, m.m13 * scalar,
            m.m20 * scalar, m.m21 * scalar, m.m22 * scalar, m.m23 * scalar,
            m.m30 * scalar, m.m31 * scalar, m.m32 * scalar, m.m33 * scalar);

        /// <summary>スカラー倍</summary>
        public static Matrix4x4 operator *(float scalar, Matrix4x4 m) => m * scalar;

        /// <summary>スカラー除算</summary>
        public static Matrix4x4 operator /(Matrix4x4 m, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Matrix4x4 division by zero.");

            return m * (1f / scalar);
        }

        /// <summary>符号反転</summary>
        public static Matrix4x4 operator -(Matrix4x4 m) => new(
            -m.m00, -m.m01, -m.m02, -m.m03,
            -m.m10, -m.m11, -m.m12, -m.m13,
            -m.m20, -m.m21, -m.m22, -m.m23,
            -m.m30, -m.m31, -m.m32, -m.m33);

        #endregion

        #region Determinant & Inverse

        /// <summary>3x3小行列式の計算ヘルパー。</summary>
        private float Minor3x3(
            float a, float b, float c,
            float d, float e, float f,
            float g, float h, float i)
        {
            return a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g);
        }

        /// <summary>行列式を計算。</summary>
        public float Determinant
        {
            get
            {
                return
                    m00 * Minor3x3(m11, m12, m13, m21, m22, m23, m31, m32, m33) -
                    m01 * Minor3x3(m10, m12, m13, m20, m22, m23, m30, m32, m33) +
                    m02 * Minor3x3(m10, m11, m13, m20, m21, m23, m30, m31, m33) -
                    m03 * Minor3x3(m10, m11, m12, m20, m21, m22, m30, m31, m32);
            }
        }

        /// <summary>逆行列を計算。行列式が0の場合は例外を投げる。</summary>
        public Matrix4x4 Inverse
        {
            get
            {
                float det = Determinant;

                if (MathF.Abs(det) < Epsilon)
                    throw new InvalidOperationException("Matrix4x4 is singular and cannot be inverted.");

                float invDet = 1f / det;

                return new Matrix4x4(
                    Minor3x3(m11, m12, m13, m21, m22, m23, m31, m32, m33) * invDet,
                    -Minor3x3(m01, m02, m03, m21, m22, m23, m31, m32, m33) * invDet,
                    Minor3x3(m01, m02, m03, m11, m12, m13, m31, m32, m33) * invDet,
                    -Minor3x3(m01, m02, m03, m11, m12, m13, m21, m22, m23) * invDet,

                    -Minor3x3(m10, m12, m13, m20, m22, m23, m30, m32, m33) * invDet,
                    Minor3x3(m00, m02, m03, m20, m22, m23, m30, m32, m33) * invDet,
                    -Minor3x3(m00, m02, m03, m10, m12, m13, m30, m32, m33) * invDet,
                    Minor3x3(m00, m02, m03, m10, m12, m13, m20, m22, m23) * invDet,

                    Minor3x3(m10, m11, m13, m20, m21, m23, m30, m31, m33) * invDet,
                    -Minor3x3(m00, m01, m03, m20, m21, m23, m30, m31, m33) * invDet,
                    Minor3x3(m00, m01, m03, m10, m11, m13, m30, m31, m33) * invDet,
                    -Minor3x3(m00, m01, m03, m10, m11, m13, m20, m21, m23) * invDet,

                    -Minor3x3(m10, m11, m12, m20, m21, m22, m30, m31, m32) * invDet,
                    Minor3x3(m00, m01, m02, m20, m21, m22, m30, m31, m32) * invDet,
                    -Minor3x3(m00, m01, m02, m10, m11, m12, m30, m31, m32) * invDet,
                    Minor3x3(m00, m01, m02, m10, m11, m12, m20, m21, m22) * invDet);
            }
        }

        #endregion

        #region Transpose

        /// <summary>転置行列。</summary>
        public Matrix4x4 Transpose => new(
            m00, m10, m20, m30,
            m01, m11, m21, m31,
            m02, m12, m22, m32,
            m03, m13, m23, m33);

        #endregion

        #region Translation, Rotation, Scale

        /// <summary>
        /// 平行移動、回転、スケーリングから行列を構成。
        /// 順序: Scale → Rotate → Translate
        /// </summary>
        public static Matrix4x4 TRS(Float3 translation, Matrix3x3 rotation, Float3 scale)
        {
            // 3x3回転にスケールを適用
            float rs00 = rotation.m00 * scale.x;
            float rs01 = rotation.m01 * scale.y;
            float rs02 = rotation.m02 * scale.z;

            float rs10 = rotation.m10 * scale.x;
            float rs11 = rotation.m11 * scale.y;
            float rs12 = rotation.m12 * scale.z;

            float rs20 = rotation.m20 * scale.x;
            float rs21 = rotation.m21 * scale.y;
            float rs22 = rotation.m22 * scale.z;

            return new Matrix4x4(
                rs00, rs01, rs02, translation.x,
                rs10, rs11, rs12, translation.y,
                rs20, rs21, rs22, translation.z,
                0f,   0f,   0f,   1f);
        }

        /// <summary>平行移動行列。</summary>
        public static Matrix4x4 Translation(Float3 translation) => new(
            1f, 0f, 0f, translation.x,
            0f, 1f, 0f, translation.y,
            0f, 0f, 1f, translation.z,
            0f, 0f, 0f, 1f);

        /// <summary>Z軸周りの回転行列。角度はラジアン。</summary>
        public static Matrix4x4 RotationZ(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix4x4(
                cos,  -sin, 0f, 0f,
                sin,   cos, 0f, 0f,
                0f,    0f,  1f, 0f,
                0f,    0f,  0f, 1f);
        }

        /// <summary>X軸周りの回転行列。角度はラジアン。</summary>
        public static Matrix4x4 RotationX(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix4x4(
                1f,  0f,   0f,  0f,
                0f,  cos, -sin, 0f,
                0f,  sin,  cos, 0f,
                0f,  0f,   0f,  1f);
        }

        /// <summary>Y軸周りの回転行列。角度はラジアン。</summary>
        public static Matrix4x4 RotationY(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Matrix4x4(
                 cos, 0f, sin, 0f,
                 0f,  1f, 0f,  0f,
                -sin, 0f, cos, 0f,
                 0f,  0f, 0f,  1f);
        }

        /// <summary>
        /// Euler角（度数法）からの回転行列。
        /// 回転順序: Z-X-Y
        /// </summary>
        public static Matrix4x4 RotationEuler(float x, float y, float z)
        {
            float xRad = x * MathF.PI / 180f;
            float yRad = y * MathF.PI / 180f;
            float zRad = z * MathF.PI / 180f;

            return RotationEulerRad(xRad, yRad, zRad);
        }

        /// <summary>
        /// Euler角（ラジアン）からの回転行列。
        /// 回転順序: Z-X-Y
        /// </summary>
        public static Matrix4x4 RotationEulerRad(float xRad, float yRad, float zRad)
        {
            return RotationZ(zRad) * RotationX(xRad) * RotationY(yRad);
        }

        /// <summary>スケーリング行列。</summary>
        public static Matrix4x4 Scale(float x, float y, float z) => new(
            x,  0f, 0f, 0f,
            0f, y,  0f, 0f,
            0f, 0f, z,  0f,
            0f, 0f, 0f, 1f);

        /// <summary>スケーリング行列。Float3版。</summary>
        public static Matrix4x4 Scale(Float3 scale) => Scale(scale.x, scale.y, scale.z);

        /// <summary>
        /// 任意軸周りの回転行列（Rodriguesの回転公式）。
        /// axisは単位ベクトルである必要があります。
        /// </summary>
        public static Matrix4x4 RotationAxisAngle(Float3 axis, float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);
            float oneMinusCos = 1f - cos;

            float x = axis.x, y = axis.y, z = axis.z;

            return new Matrix4x4(
                cos + x * x * oneMinusCos,
                x * y * oneMinusCos - z * sin,
                x * z * oneMinusCos + y * sin,
                0f,

                y * x * oneMinusCos + z * sin,
                cos + y * y * oneMinusCos,
                y * z * oneMinusCos - x * sin,
                0f,

                z * x * oneMinusCos - y * sin,
                z * y * oneMinusCos + x * sin,
                cos + z * z * oneMinusCos,
                0f,

                0f, 0f, 0f, 1f);
        }

        #endregion

        #region Projection

        /// <summary>
        /// 正投影行列（Orthographic Projection）。
        /// 左手座標系用。
        /// </summary>
        public static Matrix4x4 Orthographic(float left, float right, float bottom, float top, float near, float far)
        {
            float invRightLeft = 1f / (right - left);
            float invTopBottom = 1f / (top - bottom);
            float invFarNear = 1f / (far - near);

            return new Matrix4x4(
                2f * invRightLeft, 0f, 0f, -(right + left) * invRightLeft,
                0f, 2f * invTopBottom, 0f, -(top + bottom) * invTopBottom,
                0f, 0f, invFarNear, -near * invFarNear,
                0f, 0f, 0f, 1f);
        }

        /// <summary>
        /// 透視投影行列（Perspective Projection）。
        /// FOV: 視野角（ラジアン）
        /// aspect: アスペクト比（width / height）
        /// near, far: ニアプレーン、ファープレーンの距離
        /// 左手座標系用。
        /// </summary>
        public static Matrix4x4 Perspective(float fovRad, float aspect, float near, float far)
        {
            float height    = 1f / MathF.Tan(fovRad * 0.5f);
            float width     = height / aspect;
            float invFarNear = 1f / (far - near);

            return new Matrix4x4(
                width,  0f,      0f,                       0f,
                0f,     height,  0f,                       0f,
                0f,     0f,      far * invFarNear,          -(near * far) * invFarNear,
                0f,     0f,      1f,                        0f);
        }

        /// <summary>
        /// ビュー行列（View Matrix）。
        /// カメラの位置、注視点、上向きベクトルから計算。
        /// 左手座標系用。
        /// </summary>
        public static Matrix4x4 LookAt(Float3 eye, Float3 target, Float3 up)
        {
            Float3 forward = (target - eye).Normalized;

            // up と forward が平行な場合のフォールバック
            float parallelCheck = MathF.Abs(Float3.Dot(forward, up.Normalized));
            Float3 safeUp = parallelCheck > 1f - 1e-6f
                ? (MathF.Abs(forward.y) < 0.9f ? new Float3(0f, 1f, 0f) : new Float3(1f, 0f, 0f))
                : up;

            // 右手系: right = up × forward
            Float3 right = Float3.Cross(safeUp, forward).Normalized;

            // forward と right は正規化済み・直交済みのため
            // newUp = forward × right は理論上単位ベクトルになる
            // ただし数値誤差があるため Normalized を使う
            Float3 newUp = Float3.Cross(forward, right).Normalized;

            return new Matrix4x4(
                right.x,   right.y,   right.z,   -Float3.Dot(right,   eye),
                newUp.x,   newUp.y,   newUp.z,   -Float3.Dot(newUp,   eye),
                forward.x, forward.y, forward.z, -Float3.Dot(forward, eye),
                0f,        0f,        0f,         1f);
        }

        #endregion

        #region String Representation

        public override string ToString() =>
            $"[{m00:F3}, {m01:F3}, {m02:F3}, {m03:F3}]\n" +
            $"[{m10:F3}, {m11:F3}, {m12:F3}, {m13:F3}]\n" +
            $"[{m20:F3}, {m21:F3}, {m22:F3}, {m23:F3}]\n" +
            $"[{m30:F3}, {m31:F3}, {m32:F3}, {m33:F3}]";

        #endregion
    }
}
