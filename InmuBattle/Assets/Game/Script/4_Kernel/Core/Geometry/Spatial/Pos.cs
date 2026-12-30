#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 2D座標。ワールド空間またはローカル空間の位置を表現。
    /// </summary>
    [System.Serializable]
    public readonly struct Pos2D : IEquatable<Pos2D>
    {
        /// <summary>座標値。</summary>
        public readonly Float2 Value;

        private const float Epsilon = 1e-6f;

        /// <summary>原点 (0, 0)</summary>
        public static Pos2D Origin => new(Float2.Zero);

        /// <summary>初期化。</summary>
        public Pos2D(Float2 position)
        {
            Value = position;
        }

        /// <summary>X, Y から初期化。</summary>
        public Pos2D(float x, float y) : this(new Float2(x, y)) { }

        ///<summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y) = pos;
        /// </summary>
        public void Deconstruct(out float x, out float y)
        {
            x = Value.x;
            y = Value.y;
         }

        /// <summary>Float2に暗黙変換。</summary>
        public static implicit operator Float2(Pos2D p) => p.Value;

        /// <summary>明示的な変換。</summary>
        public static explicit operator Pos2D(Float2 v) => new(v);

        #region Equality
        /// <summary>
        /// 厳密な等値判定。完全に同じ座標を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の座標である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Pos2D other && Equals(other);

        public bool Equals(Pos2D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Pos2D a, Pos2D b) => a.Equals(b);

        public static bool operator !=(Pos2D a, Pos2D b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用
        /// </summary>
        public bool ApproximatelyEquals(Float2 other, float epsilon) =>
            MathF.Abs(Value.x - other.x) < epsilon &&
            MathF.Abs(Value.y - other.y) < epsilon;

        #endregion

        #region Operations

        /*
            許可される演算:
            Pos + Float2 → Pos
            Pos - Float2 → Pos
            Pos + Vel2D → Pos
            Pos - Vel2D → Pos
            Pos - Pos → Float2  (距離ベクトル)
        */
        
        /// <summary>
        /// Pos + Vel → Pos
        /// 座標に速度（変位）を加える。時間統合で使用。
        /// </summary>
        public static Pos2D operator +(Pos2D p, Vel2D v) => new(p.Value + v.Value);

        /// <summary>
        /// Pos - Vel → Pos
        /// 座標から速度を引く。
        /// </summary>
        public static Pos2D operator -(Pos2D p, Vel2D v) => new(p.Value - v.Value);

        /// <summary>
        /// Pos + Float2 → Pos
        /// 座標にオフセットを加える。
        /// </summary>
        public static Pos2D operator +(Pos2D p, Float2 v) => new(p.Value + v);

        /// <summary>
        /// Pos - Float2 → Pos
        /// 座標からオフセットを引く。
        /// </summary>
        public static Pos2D operator -(Pos2D p, Float2 v) => new(p.Value - v);

        /// <summary>
        /// Pos - Pos → Float2
        /// 2つの座標の差分。ベクトル（方向と距離）を返す。
        /// </summary>
        public static Float2 operator -(Pos2D a, Pos2D b) => a.Value - b.Value;

        #endregion

        #region Distance

        /// <summary>2つの座標間の距離。</summary>
        public float Distance(Pos2D other) => Float2.Distance(Value, other.Value);

        /// <summary>2つの座標間の距離の二乗。</summary>
        public float SquaredDistance(Pos2D other) => Float2.SquaredDistance(Value, other.Value);

        /// <summary>2つの座標間のマンハッタン距離。</summary>
        public float ManhattanDistance(Pos2D other) => Float2.ManhattanDistance(Value, other.Value);

        /// <summary>2つの座標間のチェビシェフ距離。</summary>
        public float ChebyshevDistance(Pos2D other) => Float2.ChebyshevDistance(Value, other.Value);

        #endregion

        #region Interpolation

        /// <summary>線形補間。</summary>
        public static Pos2D Lerp(Pos2D a, Pos2D b, float t) => new(Float2.Lerp(a.Value, b.Value, t));

        /// <summary>毎フレーム一定距離ずつ移動。</summary>
        public static Pos2D MoveTowards(Pos2D current, Pos2D target, float maxDelta) =>
            new(Float2.MoveTowards(current.Value, target.Value, maxDelta));

        #endregion

        #region String Representation

        public override string ToString() => $"Pos2D{Value}";

        #endregion
    }

    /// <summary>
    /// 3D座標。ワールド空間またはローカル空間の位置を表現。
    /// </summary>
    [System.Serializable]
    public readonly struct Pos3D : IEquatable<Pos3D>
    {
        /// <summary>座標値。</summary>
        public readonly Float3 Value;

        private const float Epsilon = 1e-6f;

        /// <summary>原点 (0, 0, 0)</summary>
        public static Pos3D Origin => new(Float3.Zero);

        /// <summary>初期化。</summary>
        public Pos3D(Float3 position)
        {
            Value = position;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z) = pos;
        /// </summary>
        public void Deconstruct(out float x, out float y, out float z)
        {
            x = Value.x;
            y = Value.y;
            z = Value.z;
        }

        /// <summary>X, Y, Z から初期化。</summary>
        public Pos3D(float x, float y, float z) : this(new Float3(x, y, z)) { }

        /// <summary>Float3に暗黙変換。</summary>
        public static implicit operator Float3(Pos3D p) => p.Value;

        /// <summary>明示的な変換。</summary>
        public static explicit operator Pos3D(Float3 v) => new(v);

        #region Equality
        /// <summary>
        /// 厳密な等値判定。完全に同じ座標を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の座標である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Pos3D other && Equals(other);

        public bool Equals(Pos3D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Pos3D a, Pos3D b) => a.Equals(b);

        public static bool operator !=(Pos3D a, Pos3D b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用
        /// </summary>
        public bool ApproximatelyEquals(Pos3D other, float epsilon = Epsilon) =>
            Math.Abs(Value.x - other.Value.x) <= epsilon &&
            Math.Abs(Value.y - other.Value.y) <= epsilon &&
            Math.Abs(Value.z - other.Value.z) <= epsilon;

        #endregion

        #region Operations

        /*
            許可される演算:
            Pos + Float3 → Pos
            Pos - Float3 → Pos
            Pos + Vel3D → Pos
            Pos - Vel3D → Pos
            Pos - Pos → Float3  (距離ベクトル)
        */

        /// <summary>
        /// Pos + Float3 → Pos
        /// 座標にオフセットを加える。
        /// </summary>
        public static Pos3D operator +(Pos3D p, Float3 v) => new(p.Value + v);

        /// <summary>
        /// Pos - Float3 → Pos
        /// 座標からオフセットを引く。
        /// </summary>
        public static Pos3D operator -(Pos3D p, Float3 v) => new(p.Value - v);

        /// <summary>
        /// Pos + Vel → Pos
        /// 座標に速度（変位）を加える。時間統合で使用。
        /// </summary>
        public static Pos3D operator +(Pos3D p, Vel3D v) => new(p.Value + v.Value);

        /// <summary>
        /// Pos - Vel → Pos
        /// 座標から速度を引く。
        /// </summary>
        public static Pos3D operator -(Pos3D p, Vel3D v) => new(p.Value - v.Value);

        /// <summary>
        /// Pos - Pos → Float3
        /// 2つの座標の差分。ベクトル（方向と距離）を返す。
        /// </summary>
        public static Float3 operator -(Pos3D a, Pos3D b) => a.Value - b.Value;

        #endregion

        #region Distance
        /// <summary>2つの座標間の距離。</summary>
        public float Distance(Pos3D other) => Float3.Distance(Value, other.Value);

        /// <summary>2つの座標間の距離の二乗。</summary>
        public float SquaredDistance(Pos3D other) => Float3.SquaredDistance(Value, other.Value);

        /// <summary>2つの座標間のマンハッタン距離。</summary>
        public float ManhattanDistance(Pos3D other) => Float3.ManhattanDistance(Value, other.Value);

        /// <summary>2つの座標間のチェビシェフ距離。</summary>
        public float ChebyshevDistance(Pos3D other) => Float3.ChebyshevDistance(Value, other.Value);

        #endregion

        #region Interpolation

        /// <summary>線形補間。</summary>
        public static Pos3D Lerp(Pos3D a, Pos3D b, float t) => new(Float3.Lerp(a.Value, b.Value, t));

        /// <summary>毎フレーム一定距離ずつ移動。</summary>
        public static Pos3D MoveTowards(Pos3D current, Pos3D target, float maxDelta) =>
            new(Float3.MoveTowards(current.Value, target.Value, maxDelta));

        #endregion

        #region String Representation

        public override string ToString() => $"Pos3D{Value}";

        #endregion
    }
}