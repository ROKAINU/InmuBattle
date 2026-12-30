#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 2D方向ベクトル。常に正規化されている（長さ1）。
    /// ゼロベクトルは右(1, 0)に正規化される。
    /// </summary>
    [System.Serializable]
    public readonly struct Dir2D : IEquatable<Dir2D>
    {
        /// <summary>正規化済み方向ベクトル。</summary>
        public readonly Float2 Value;

        private const float Epsilon = 1e-6f;

        #region Directions
        /// <summary>
        /// 主要4方向（上下左右）。
        /// </summary>
        public static class Directions2D_4
        {
            public static readonly Dir2D Up = new(0, 1);
            public static readonly Dir2D Down = new(0, -1);
            public static readonly Dir2D Left = new(-1, 0);
            public static readonly Dir2D Right = new(1, 0);

            public static readonly Dir2D[] All = { Up, Down, Left, Right };
        }

        /// <summary>
        /// 主要8方向（上下左右 + 斜め）。
        /// </summary>
        public static class Directions2D_8
        {
            public static readonly Dir2D Up = new(0, 1);
            public static readonly Dir2D Down = new(0, -1);
            public static readonly Dir2D Left = new(-1, 0);
            public static readonly Dir2D Right = new(1, 0);
            /// 斜め方向は、正規化されると (±0.707, ±0.707) になる
            public static readonly Dir2D UpLeft = new(-1, 1);
            public static readonly Dir2D UpRight = new(1, 1);
            public static readonly Dir2D DownLeft = new(-1, -1);
            public static readonly Dir2D DownRight = new(1, -1);

            public static readonly Dir2D[] All = { Up, Down, Left, Right, UpLeft, UpRight, DownLeft, DownRight };
        }

        #endregion

        /// <summary>
        /// private constructor
        /// Dir2Dは常に正規化されたベクトルを保持することを前提としているため、外部からの直接的なインスタンス化は許可しない。
        /// </summary>
        private Dir2D(Float2 v)
        {
            if(v.IsZero)
                throw new ArgumentException("Direction vector cannot be zero.");

            Value = v.Normalized;
        }

        /// <summary>
        /// private constructor
        /// Dir2Dは常に正規化されたベクトルを保持することを前提としているため、外部からの直接的なインスタンス化は許可しない。
        /// </summary>
        private Dir2D(float x, float y) : this(new Float2(x, y)) { }
        
        /// <summary>
        /// 初期化。ベクトルは自動的に正規化される。
        /// </summary>
        /// <param name="v">方向を表すベクトル</param>
        public static Option<Dir2D> TryCreate(Float2 v)
        {
            if (v.IsZero) return Option<Dir2D>.None; // ダミー代入が不要
            return Option<Dir2D>.Some(new Dir2D(v));
        }
        
        /// <summary>
        /// 初期化。ベクトルは自動的に正規化される。ゼロベクトルはRightに正規化される。
        /// </summary>
        /// <param name="rad">角度（ラジアン）</param>
        /// <returns></returns>
        public static Dir2D FromAngle(float rad)
        {
            return new Dir2D(new Float2(MathF.Cos(rad), MathF.Sin(rad)));
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y) = dir;
        /// </summary>
        public void Deconstruct(out float x, out float y)
        {
            x = Value.x;
            y = Value.y;
        }

        /// <summary>Float2に暗黙変換。正規化を保証。</summary>
        public static implicit operator Float2(Dir2D d) => d.Value;

        /// <summary>
        /// 明示的な変換。ゼロベクトルはRight に正規化される。
        /// </summary>
        public static explicit operator Dir2D(Float2 v) => new(v);

        #region Equality
        /// <summary>
        /// 厳密な等値判定。完全に同じ方向を向いている場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一のベクトルである必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Dir2D other && Equals(other);

        public bool Equals(Dir2D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Dir2D a, Dir2D b) => a.Equals(b);

        public static bool operator !=(Dir2D a, Dir2D b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用
        /// </summary>
        public bool ApproximatelyEquals(Dir2D other) =>
            Value.ApproximatelyEquals(other.Value);
        
        #endregion

        #region Operations

        /// <summary>反対方向。</summary>
        public static Dir2D operator -(Dir2D d) => new(-d.Value);

        /// <summary>2つの方向の間の角度（ラジアン、0〜π）</summary>
        public static float Angle(Dir2D a, Dir2D b) => Float2.Angle(a.Value, b.Value);

        /// <summary>符号付き角度（ラジアン、-π〜π）。正→反時計回り。</summary>
        public static float SignedAngle(Dir2D a, Dir2D b) => Float2.SignedAngle(a.Value, b.Value);

        /// <summary>2つの方向の内積。</summary>
        public static float Dot(Dir2D a, Dir2D b) => Float2.Dot(a.Value, b.Value);

        /// <summary>2つの方向の外積（Z成分）。</summary>
        public static float Cross(Dir2D a, Dir2D b) => Float2.Cross(a.Value, b.Value);

        /// <summary>方向を角度だけ回転。</summary>
        public Dir2D Rotate(float angleRad)
        {
            float cos = MathF.Cos(angleRad);
            float sin = MathF.Sin(angleRad);

            return new Dir2D(new Float2(
                Value.x * cos - Value.y * sin,
                Value.x * sin + Value.y * cos));
        }

        #endregion

        #region String Representation

        public override string ToString() => $"Dir2D{Value}";

        #endregion
    }

    /// <summary>
    /// 3D方向ベクトル。常に正規化されている（長さ1）。
    /// ゼロベクトルは上(0, 1, 0)に正規化される。
    /// </summary>
    [System.Serializable]
    public readonly struct Dir3D : IEquatable<Dir3D>
    {
        /// <summary>正規化済み方向ベクトル。</summary>
        public readonly Float3 Value;

        private const float Epsilon = 1e-6f;

        #region Directions
        /// <summary>
        /// 主要6方向（上下左右前後）。
        /// </summary>
        public static class Direction3D_6
        {
            public static readonly Dir3D Up = new(0, 1, 0);
            public static readonly Dir3D Down = new(0, -1, 0);
            public static readonly Dir3D Left = new(-1, 0, 0);
            public static readonly Dir3D Right = new(1, 0, 0);
            public static readonly Dir3D Forward = new(0, 0, 1);
            public static readonly Dir3D Back = new(0, 0, -1);

            public static readonly Dir3D[] All = { Up, Down, Left, Right, Forward, Back };
        }

        #endregion

        /// <summary>
        /// private constructor
        /// Dir3Dは常に正規化されたベクトルを保持することを前提としているため、外部からの直接的なインスタンス化は許可しない。
        /// </summary>
        private Dir3D(Float3 direction)
        {
            if(direction.IsZero)
                throw new ArgumentException("Direction vector cannot be zero.");

            Value = direction.Normalized;
        }

        /// <summary>
        /// private constructor
        /// Dir3Dは常に正規化されたベクトルを保持することを前提としているため、外部からの直接的なインスタンス化は許可しない。
        /// </summary>
        private Dir3D(float x, float y, float z) : this(new Float3(x, y, z)) { }

        /// <summary>
        /// 初期化。ベクトルは自動的に正規化される。
        /// </summary>
        /// <param name="v">方向を表すベクトル</param>
        public static Option<Dir3D> TryCreate(Float3 v)
        {
            if (v.IsZero) return Option<Dir3D>.None;
            return Option<Dir3D>.Some(new Dir3D(v));
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z) = dir;
        /// </summary>
        public void Deconstruct(out float x, out float y, out float z)
        {
            x = Value.x;
            y = Value.y;
            z = Value.z;
        }

        /// <summary>Float3に暗黙変換。正規化を保証。</summary>
        public static implicit operator Float3(Dir3D d) => d.Value;

        /// <summary>
        /// 明示的な変換。ゼロベクトルはUp に正規化される。
        /// </summary>
        public static explicit operator Dir3D(Float3 v) => new(v);

        #region Equality
        /// <summary>
        /// 厳密な等値判定。完全に同じ方向を向いている場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一のベクトルである必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Dir3D other && Equals(other);

        public bool Equals(Dir3D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Dir3D a, Dir3D b) => a.Equals(b);

        public static bool operator !=(Dir3D a, Dir3D b) => !a.Equals(b);


        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用しないこと。
        /// </summary>
        public bool ApproximatelyEquals(Dir3D other) =>
            Value.ApproximatelyEquals(other.Value);

        #endregion

        #region Operations

        /// <summary>反対方向。</summary>
        public static Dir3D operator -(Dir3D d) => new(-d.Value);

        /// <summary>2つの方向の間の角度（ラジアン、0〜π）</summary>
        public static float Angle(Dir3D a, Dir3D b) => Float3.Angle(a.Value, b.Value);

        /// <summary>符号付き角度（ラジアン）。</summary>
        public static float SignedAngle(Dir3D a, Dir3D b, Dir3D axis) =>
            Float3.SignedAngle(a.Value, b.Value, axis.Value);

        /// <summary>2つの方向の内積。</summary>
        public static float Dot(Dir3D a, Dir3D b) => Float3.Dot(a.Value, b.Value);

        /// <summary>2つの方向の外積。</summary>
        public static Dir3D Cross(Dir3D a, Dir3D b) => new(Float3.Cross(a.Value, b.Value));

        #endregion

        #region String Representation

        public override string ToString() => $"Dir3D{Value}";

        #endregion
    }
}