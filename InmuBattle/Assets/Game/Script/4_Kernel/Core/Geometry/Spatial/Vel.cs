#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 2D速度ベクトル。移動の方向と大きさを表現。
    /// </summary>
    [System.Serializable]
    public readonly struct Vel2D : IEquatable<Vel2D>
    {
        /// <summary>速度ベクトル。</summary>
        public readonly Float2 Value;

        private const float Epsilon = 1e-6f;

        /// <summary>静止状態 (0, 0)</summary>
        public static Vel2D Zero => new(Float2.Zero);

        /// <summary>初期化。</summary>
        public Vel2D(Float2 velocity)
        {
            Value = velocity;
        }

        /// <summary>X, Y から初期化。</summary>
        public Vel2D(float x, float y) : this(new Float2(x, y)) { }

        /// <summary>方向と大きさから初期化。</summary>
        public Vel2D(Dir2D direction, float magnitude) : this((Float2)direction * magnitude) { }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y) = vel;
        /// </summary>
        public void Deconstruct(out float x, out float y)
        {
            x = Value.x;
            y = Value.y;
        }

        /// <summary>Float2に暗黙変換。</summary>
        public static implicit operator Float2(Vel2D v) => v.Value;

        /// <summary>明示的な変換。</summary>
        public static explicit operator Vel2D(Float2 v) => new(v);

        /// <summary>速度の大きさ（スカラー）。</summary>
        public float Magnitude => Value.Magnitude;

        /// <summary>速度の大きさの二乗。</summary>
        public float MagnitudeSquared => Value.MagnitudeSquared;

        /// <summary>速度の方向。ゼロベクトルの場合はRight。</summary>
        public Dir2D Direction => (Dir2D)Value;

        /// <summary>速度がゼロに近いかどうか。</summary>
        public bool IsZero => Value.IsZero;

        #region Equality

        /// <summary>
        /// 厳密な等値判定。完全に同じ速度を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の速度である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Vel2D other && Equals(other);

        public bool Equals(Vel2D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Vel2D a, Vel2D b) => a.Equals(b);

        public static bool operator !=(Vel2D a, Vel2D b) => !a.Equals(b);

        /// <summary>
        /// 近似的な等値判定。速度がほぼ同じであれば等しいと判断される。HashSetやDictionaryには使用しないこと。
        /// </summary>
        public bool ApproximatelyEquals(Vel2D other) =>
            Value.ApproximatelyEquals(other.Value);

        #endregion

        #region Operations

        /// <summary>速度加算。</summary>
        public static Vel2D operator +(Vel2D a, Vel2D b) => new(a.Value + b.Value);

        /// <summary>速度減算。</summary>
        public static Vel2D operator -(Vel2D a, Vel2D b) => new(a.Value - b.Value);

        /// <summary>速度スカラー倍。</summary>
        public static Vel2D operator *(Vel2D v, float scalar) => new(v.Value * scalar);

        /// <summary>速度スカラー倍。</summary>
        public static Vel2D operator *(float scalar, Vel2D v) => v * scalar;

        /// <summary>速度スカラー除算。</summary>
        public static Vel2D operator /(Vel2D v, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Vel2D division by zero.");

            return v * (1f / scalar);
        }

        /// <summary>速度符号反転。</summary>
        public static Vel2D operator -(Vel2D v) => new(-v.Value);

        #endregion

        #region Normalization

        /// <summary>速度の大きさを制限。</summary>
        public Vel2D ClampMagnitude(float max) => new(Value.ClampMagnitude(max));

        #endregion

        #region Dot

        /// <summary>速度の内積。</summary>
        public static float Dot(Vel2D a, Vel2D b) => Float2.Dot(a.Value, b.Value);

        #endregion

        #region Rotation

        /// <summary>速度を角度だけ回転。</summary>
        public Vel2D Rotate(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Vel2D(new Float2(
                Value.x * cos - Value.y * sin,
                Value.x * sin + Value.y * cos));
        }

        #endregion

        #region String Representation

        public override string ToString() => $"Vel2D{Value}";

        #endregion
    }

    /// <summary>
    /// 3D速度ベクトル。移動の方向と大きさを表現。
    /// </summary>
    [System.Serializable]
    public readonly struct Vel3D : IEquatable<Vel3D>
    {
        /// <summary>速度ベクトル。</summary>
        public readonly Float3 Value;

        private const float Epsilon = 1e-6f;

        /// <summary>静止状態 (0, 0, 0)</summary>
        public static Vel3D Zero => new(Float3.Zero);

        /// <summary>初期化。</summary>
        public Vel3D(Float3 velocity)
        {
            Value = velocity;
        }

        /// <summary>X, Y, Z から初期化。</summary>
        public Vel3D(float x, float y, float z) : this(new Float3(x, y, z)) { }

        /// <summary>方向と大きさから初期化。</summary>
        public Vel3D(Dir3D direction, float magnitude) : this((Float3)direction * magnitude) { }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z) = vel;
        /// </summary>
        public void Deconstruct(out float x, out float y, out float z)
        {
            x = Value.x;
            y = Value.y;
            z = Value.z;
        }

        /// <summary>Float3に暗黙変換。</summary>
        public static implicit operator Float3(Vel3D v) => v.Value;

        /// <summary>明示的な変換。</summary>
        public static explicit operator Vel3D(Float3 v) => new(v);

        /// <summary>速度の大きさ（スカラー）。</summary>
        public float Magnitude => Value.Magnitude;

        /// <summary>速度の大きさの二乗。</summary>
        public float MagnitudeSquared => Value.MagnitudeSquared;

        /// <summary>速度の方向。ゼロベクトルの場合はUp。</summary>
        public Dir3D Direction => (Dir3D)Value;

        /// <summary>速度がゼロに近いかどうか。</summary>
        public bool IsZero => Value.IsZero;

        #region Equality

        /// <summary>
        /// 厳密な等値判定。完全に同じ速度を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の速度である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Vel3D other && Equals(other);

        public bool Equals(Vel3D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Vel3D a, Vel3D b) => a.Equals(b);

        public static bool operator !=(Vel3D a, Vel3D b) => !a.Equals(b);

        /// <summary>
        /// 近似的な等値判定。速度がほぼ同じであれば等しいと判断される。HashSetやDictionaryには使用しないこと。
        /// </summary>
        public bool ApproximatelyEquals(Vel3D other) =>
            Value.ApproximatelyEquals(other.Value);

        #endregion

        #region Operations

        /// <summary>速度加算。</summary>
        public static Vel3D operator +(Vel3D a, Vel3D b) => new(a.Value + b.Value);

        /// <summary>速度減算。</summary>
        public static Vel3D operator -(Vel3D a, Vel3D b) => new(a.Value - b.Value);

        /// <summary>速度スカラー倍。</summary>
        public static Vel3D operator *(Vel3D v, float scalar) => new(v.Value * scalar);

        /// <summary>速度スカラー倍。</summary>
        public static Vel3D operator *(float scalar, Vel3D v) => v * scalar;

        /// <summary>速度スカラー除算。</summary>
        public static Vel3D operator /(Vel3D v, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Vel3D division by zero.");

            return v * (1f / scalar);
        }

        /// <summary>速度符号反転。</summary>
        public static Vel3D operator -(Vel3D v) => new(-v.Value);

        #endregion

        #region Normalization

        /// <summary>速度の大きさを制限。</summary>
        public Vel3D ClampMagnitude(float max) => new(Value.ClampMagnitude(max));

        #endregion

        #region Dot

        /// <summary>速度の内積。</summary>
        public static float Dot(Vel3D a, Vel3D b) => Float3.Dot(a.Value, b.Value);

        #endregion

        #region String Representation

        public override string ToString() => $"Vel3D{Value}";

        #endregion
    }
}