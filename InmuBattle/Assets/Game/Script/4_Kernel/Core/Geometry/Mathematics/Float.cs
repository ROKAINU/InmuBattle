#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 浮動小数2次元ベクトル。
    /// </summary>
    [System.Serializable]
    public readonly struct Float2 : IEquatable<Float2>
    {
        public readonly float x;
        public readonly float y;
        
        private const float Epsilon = 1e-6f;

        /// <summary>原点 (0, 0)</summary>
        public static Float2 Zero => new(0f, 0f);

        /// <summary>単位ベクトル (1, 1)</summary>
        public static Float2 One => new(1f, 1f);

        /// <summary>初期化</summary>
        public Float2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y) = myFloat2;
        /// </summary>
        public void Deconstruct(out float x, out float y) { x = this.x; y = this.y; }

        #region Equality & Hashing

        /// <summary>
        /// 厳密一致。Epsilon比較はApproximatelyEqualsを使う。
        /// </summary>
        public bool Equals(Float2 other) => x == other.x && y == other.y;

        public override bool Equals(object? obj) => obj is Float2 other && Equals(other);
        
        public override int GetHashCode() => HashCode.Combine(x, y);
        
        public static bool operator ==(Float2 a, Float2 b) => a.Equals(b);
        
        public static bool operator !=(Float2 a, Float2 b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用不可。
        /// </summary>
        public bool ApproximatelyEquals(Float2 other) =>
            MathF.Abs(x - other.x) < Epsilon &&
            MathF.Abs(y - other.y) < Epsilon;

        #endregion

        #region Arithmetic

        /// <summary>ベクトル加算</summary>
        public static Float2 operator +(Float2 a, Float2 b) => new(a.x + b.x, a.y + b.y);

        /// <summary>ベクトル減算</summary>
        public static Float2 operator -(Float2 a, Float2 b) => new(a.x - b.x, a.y - b.y);

        /// <summary>スカラー倍</summary>
        public static Float2 operator *(Float2 a, float scalar) => new(a.x * scalar, a.y * scalar);

        /// <summary>スカラー倍</summary>
        public static Float2 operator *(float scalar, Float2 a) => a * scalar;

        /// <summary>スカラー除算</summary>
        public static Float2 operator /(Float2 a, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Float2 division by zero.");

            return new(a.x / scalar, a.y / scalar);
        }

        /// <summary>加法逆元（符号反転）</summary>
        public static Float2 operator -(Float2 a) => new(-a.x, -a.y);

        /// <summary>要素積 スケール変換などで使用</summary>
        public static Float2 Scale(Float2 a, Float2 b) => new(a.x * b.x, a.y * b.y);

        /// <summary>要素ごとの最小値</summary>
        public static Float2 Min(Float2 a, Float2 b) => new(MathF.Min(a.x, b.x), MathF.Min(a.y, b.y));

        /// <summary>要素ごとの最大値</summary>
        public static Float2 Max(Float2 a, Float2 b) => new(MathF.Max(a.x, b.x), MathF.Max(a.y, b.y));

        #endregion

        #region Dot & Cross

        /// <summary>内積（ドット積）</summary>
        public float Dot(Float2 other) => x * other.x + y * other.y;

        /// <summary>内積（ドット積）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float Dot(Float2 a, Float2 b)  => a.x * b.x + a.y * b.y;

        /// <summary>
        /// 外積（クロス積）のZ成分。2Dでは符号で回転方向を判定できる。
        /// 正 → other は左側, 負 → other は右側
        /// </summary>
        public float Cross(Float2 other) => x * other.y - y * other.x;

        /// <summary>外積（クロス積）。静的メソッド版。インスタンスを作らずに計算できる。右手系。</summary>
        public static float Cross(Float2 a, Float2 b) => a.x * b.y - a.y * b.x;

        #endregion

        #region Normalization

        /// <summary>
        /// ベクトルを正規化（方向を保ったまま、長さを1に）。
        /// ゼロベクトルの場合はゼロベクトルのままを返す。
        /// </summary>
        public Float2 Normalize()
        {
            float magSq = MagnitudeSquared;

            if (magSq < Epsilon) return Zero; 

            if (MathF.Abs(magSq - 1f) < Epsilon) return this;

            return this / MathF.Sqrt(magSq);
        }

        /// <summary>
        /// 正規化されたベクトルを返すプロパティ。
        /// </summary>
        public Float2 Normalized => Normalize();

        /// <summary>2D垂直ベクトル（反時計回り90度）。</summary>
        public Float2 Perpendicular => new(-y, x);

        #endregion

        #region Magnitude

        /// <summary>
        /// 原点からの距離の二乗。
        /// </summary>
        public float MagnitudeSquared => x * x + y * y;

        /// <summary>
        /// 原点からの距離。
        /// </summary>
        public float Magnitude => MathF.Sqrt(MagnitudeSquared);

        /// <summary>ベクトルがゼロベクトルかどうかを判定する。</summary>
        public bool IsZero => MagnitudeSquared < Epsilon;

        /// <summary>ベクトルの成分が有限かどうかを判定する。無限大やNaNが含まれていないことを確認するために使用。</summary>
        public bool IsFinite => float.IsFinite(x) && float.IsFinite(y);

        /// <summary>長さをmaxに制限したベクトルを返す。</summary>
        public Float2 ClampMagnitude(float max)
        {
            // maxは非負でなければならない
            if (max < 0f) throw new ArgumentOutOfRangeException(nameof(max));

            // ベクトルの長さがmax以下ならそのまま返す
            float magSq = MagnitudeSquared;

            // ゼロベクトルの場合はそのまま返す
            if (magSq < Epsilon) return this;

            // すでにmax以下ならそのまま返す
            if (magSq <= max * max) return this;

            // 長さをmaxに制限して返す
            return this / MathF.Sqrt(magSq) * max;
        }

        #endregion

        #region Distance

        /// <summary>
        /// マンハッタン距離（L1ノルム）。
        /// </summary>
        public float ManhattanDistance(Float2 other) =>
            MathF.Abs(x - other.x) + MathF.Abs(y - other.y);
        
        /// <summary>
        /// マンハッタン距離（L1ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float ManhattanDistance(Float2 a, Float2 b) =>
            MathF.Abs(a.x - b.x) + MathF.Abs(a.y - b.y);

        /// <summary>
        /// ユークリッド距離（L2ノルム）。
        /// 直線距離。
        /// </summary>
        public float Distance(Float2 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// ユークリッド距離（L2ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float Distance(Float2 a, Float2 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない快速版）。
        /// </summary>
        public float SquaredDistance(Float2 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            return dx * dx + dy * dy;
        }
        
        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない快速版）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float SquaredDistance(Float2 a, Float2 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            return dx * dx + dy * dy;
        }

        /// <summary>
        /// チェビシェフ距離（L∞ノルム）。
        /// 各軸差分の絶対値の最大値。
        /// 8方向移動グリッドなどで利用される。
        /// </summary>
        public float ChebyshevDistance(Float2 other)
        {
            float dx = MathF.Abs(x - other.x);
            float dy = MathF.Abs(y - other.y);

            return MathF.Max(dx, dy);
        }
        
        /// <summary>
        /// チェビシェフ距離（L∞ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float ChebyshevDistance(Float2 a, Float2 b)
        {
            float dx = MathF.Abs(a.x - b.x);
            float dy = MathF.Abs(a.y - b.y);

            return MathF.Max(dx, dy);
        }
        
        #endregion

        #region Interpolation

        /// <summary>線形補間。t=0でa、t=1でb。クランプなし。</summary>
        public static Float2 Lerp(Float2 a, Float2 b, float t) =>
            new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);

        /// <summary>毎フレーム一定距離ずつ移動。</summary>
        public static Float2 MoveTowards(Float2 current, Float2 target, float maxDelta)
        {
            Float2 diff = target - current;
            float dist  = diff.Magnitude;
            if (dist <= maxDelta || dist < 1e-10f) return target;
            return current + diff / dist * maxDelta;
        }

        #endregion

        #region Angle

        /// <summary>2ベクトル間の角度（ラジアン、0〜π）</summary>
        public static float Angle(Float2 a, Float2 b)
        {
            float denom = a.Magnitude * b.Magnitude;
            if (denom < 1e-10f) return 0f;
            float cos = Math.Clamp(Dot(a, b) / denom, -1f, 1f);
            return MathF.Acos(cos);
        }

        /// <summary>符号付き角度（ラジアン、−π〜π） 正→反時計回り</summary>
        public static float SignedAngle(Float2 a, Float2 b) =>
            MathF.Atan2(Cross(a, b), Dot(a, b));
        
        #endregion

        #region Reflect

        /// <summary>
        /// 反射ベクトル。inNormal は正規化済みを前提とする。
        /// 弾・レーザーの反射に使用。
        /// </summary>
        public static Float2 Reflect(Float2 inDirection, Float2 inNormal) =>
            inDirection - 2f * Dot(inDirection, inNormal) * inNormal;
        
        #endregion

        #region Conversion

        /// <summary>
        /// intベクトルに変換。
        /// </summary>
        public Int2 ToInt2() => new((int)x, (int)y);

        #endregion

        #region String Representation

        /// <summary>
        /// 文字列表現。
        /// </summary>
        /// <returns>文字列。例: "(3, 4)"</returns>
        public override string ToString() => $"({x}, {y})";

        /// <summary>
        /// 書式指定子を受け取る文字列表現。数値のフォーマットをカスタマイズできる。
        /// </summary>
        /// <param name="format">数値のフォーマット</param>
        /// <param name="fp">フォーマットプロバイダー</param>
        /// <returns>文字列</returns>
        public string ToString(string? format, IFormatProvider? fp) =>
            $"({x.ToString(format, fp)}, {y.ToString(format, fp)})";

        #endregion

        #region Directions

        /// <summary>
        /// 主要4方向（上下左右）。
        /// </summary>
        public static class Float2Directions4
        {
            public static readonly Float2 Up = new(0, 1);
            public static readonly Float2 Down = new(0, -1);
            public static readonly Float2 Left = new(-1, 0);
            public static readonly Float2 Right = new(1, 0);
            public static readonly Float2[] All = { Up, Down, Left, Right };
        }

        /// <summary>
        /// 主要8方向（上下左右 + 斜め）。
        /// </summary>
        public static class Float2Directions8
        {
            public static readonly Float2 Up = new(0, 1);
            public static readonly Float2 Down = new(0, -1);
            public static readonly Float2 Left = new(-1, 0);
            public static readonly Float2 Right = new(1, 0);
            /// 斜め方向は、正規化されると (±0.707, ±0.707) になる
            public static readonly Float2 UpLeft = new(-1, 1);
            public static readonly Float2 UpRight = new(1, 1);
            public static readonly Float2 DownLeft = new(-1, -1);
            public static readonly Float2 DownRight = new(1, -1);

            public static readonly Float2[] All = { Up, Down, Left, Right, UpLeft, UpRight, DownLeft, DownRight };
        }
        
        #endregion
    }

    /// <summary>
    /// 浮動小数3次元ベクトル。
    /// </summary>
    [System.Serializable]
    public readonly struct Float3 : IEquatable<Float3>
    {
        public readonly float x;
        public readonly float y;
        public readonly float z;
        
        private const float Epsilon = 1e-6f;

        /// <summary>原点 (0, 0, 0)</summary>
        public static Float3 Zero => new(0f, 0f, 0f);

        /// <summary>単位ベクトル (1, 1, 1)</summary>
        public static Float3 One => new(1f, 1f, 1f);
        
        /// <summary>初期化</summary>
        public Float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z) = myFloat3;
        /// </summary>
        public void Deconstruct(out float x, out float y, out float z) { x = this.x; y = this.y; z = this.z; }

        #region Equality & Hashing

        /// <summary>
        /// 厳密一致。Epsilon比較はApproximatelyEqualsを使う。
        /// </summary>
        public bool Equals(Float3 other) => x == other.x && y == other.y && z == other.z;
        
        public override bool Equals(object? obj) => obj is Float3 other && Equals(other);
        
        public override int GetHashCode() => HashCode.Combine(x, y, z);
        
        public static bool operator ==(Float3 a, Float3 b) => a.Equals(b);
        
        public static bool operator !=(Float3 a, Float3 b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用
        /// </summary>
        public bool ApproximatelyEquals(Float3 other) =>
            MathF.Abs(x - other.x) < Epsilon &&
            MathF.Abs(y - other.y) < Epsilon &&
            MathF.Abs(z - other.z) < Epsilon;

        #endregion

        #region Arithmetic

        /// <summary>ベクトル加算</summary>
        public static Float3 operator +(Float3 a, Float3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);

        /// <summary>ベクトル減算</summary>
        public static Float3 operator -(Float3 a, Float3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);

        /// <summary>スカラー倍</summary>
        public static Float3 operator *(Float3 a, float scalar) => new(a.x * scalar, a.y * scalar, a.z * scalar);
        
        /// <summary>スカラー倍</summary>
        public static Float3 operator *(float scalar, Float3 a) => a * scalar;

        /// <summary>スカラー除算</summary>
        public static Float3 operator /(Float3 a, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Float3 division by zero.");

            return new(a.x / scalar, a.y / scalar, a.z / scalar);
        }

        /// <summary>加法逆元（符号反転）</summary>
        public static Float3 operator -(Float3 a) => new(-a.x, -a.y, -a.z);
        
        /// <summary>要素積 スケール変換などで使用</summary>
        public static Float3 Scale(Float3 a, Float3 b) => new(a.x*b.x, a.y*b.y, a.z*b.z);
        
        /// <summary>要素ごとの最小値</summary>
        public static Float3 Min(Float3 a, Float3 b)   => new(MathF.Min(a.x,b.x), MathF.Min(a.y,b.y), MathF.Min(a.z,b.z));
        
        /// <summary>要素ごとの最大値</summary>
        public static Float3 Max(Float3 a, Float3 b)   => new(MathF.Max(a.x,b.x), MathF.Max(a.y,b.y), MathF.Max(a.z,b.z));
        
        #endregion

        #region Dot & Cross

        /// <summary>内積（ドット積）</summary>
        public float Dot(Float3 other) =>
            x * other.x + y * other.y + z * other.z;

        /// <summary>内積（ドット積）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float Dot(Float3 a, Float3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

        /// <summary>
        /// 外積（クロス積）。右手系。
        /// </summary>
        public Float3 Cross(Float3 other) => new(
            y * other.z - z * other.y,
            z * other.x - x * other.z,
            x * other.y - y * other.x);
        
        /// <summary>外積（クロス積）。静的メソッド版。インスタンスを作らずに計算できる。右手系。</summary>
        public static Float3 Cross(Float3 a, Float3 b) => new(
            a.y * b.z - a.z * b.y,
            a.z * b.x - a.x * b.z,
            a.x * b.y - a.y * b.x);

        #endregion

        #region Normalization

        /// <summary>
        /// ベクトルを正規化（方向を保ったまま、長さを1に）。
        /// ゼロベクトルの場合はゼロベクトルのままを返す。
        /// </summary>
        public Float3 Normalize()
        {
            float magnitudeSquared = MagnitudeSquared;

            if (magnitudeSquared < Epsilon)
                return Zero;

            if (MathF.Abs(magnitudeSquared - 1f) < Epsilon)
                return this;

            float magnitude = MathF.Sqrt(magnitudeSquared);
            
            return new Float3(x / magnitude, y / magnitude, z / magnitude);
        }

        /// <summary>
        /// 正規化されたベクトルを返すプロパティ。
        /// </summary>
        public Float3 Normalized => Normalize();
        
        #endregion

        #region Magnitude

        /// <summary>
        /// 原点からの距離の二乗。
        /// </summary>
        public float MagnitudeSquared => x * x + y * y + z * z;

        /// <summary>
        /// 原点からの距離。
        /// </summary>
        public float Magnitude => MathF.Sqrt(MagnitudeSquared);

        /// <summary>ベクトルがゼロベクトルかどうかを判定する。</summary>
        public bool IsZero => MagnitudeSquared < Epsilon;

        /// <summary>ベクトルの成分が有限かどうかを判定する。無限大やNaNが含まれていないことを確認するために使用。</summary>
        public bool IsFinite => float.IsFinite(x) && float.IsFinite(y) && float.IsFinite(z);

        /// <summary>長さをmaxに制限したベクトルを返す。</summary>
        public Float3 ClampMagnitude(float max)
        {
            // maxは非負でなければならない
            if (max < 0f) throw new ArgumentOutOfRangeException(nameof(max));

            // ベクトルの長さがmax以下ならそのまま返す
            float magSq = MagnitudeSquared;

            // ゼロベクトルの場合はそのまま返す
            if (magSq < Epsilon) return this;

            // すでにmax以下ならそのまま返す
            if (magSq <= max * max) return this;

            // 長さをmaxに制限して返す
            return this / MathF.Sqrt(magSq) * max;
        }

        #endregion

        #region Distance

        /// <summary>
        /// マンハッタン距離（L1ノルム）。
        /// </summary>
        public float ManhattanDistance(Float3 other) =>
            MathF.Abs(x - other.x) +
            MathF.Abs(y - other.y) +
            MathF.Abs(z - other.z);

        /// <summary>
        /// マンハッタン距離（L1ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float ManhattanDistance(Float3 a, Float3 b) =>
            MathF.Abs(a.x - b.x) +
            MathF.Abs(a.y - b.y) +
            MathF.Abs(a.z - b.z);

        /// <summary>
        /// ユークリッド距離（L2ノルム）。
        /// </summary>
        public float Distance(Float3 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            float dz = z - other.z;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>
        /// ユークリッド距離（L2ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float Distance(Float3 a, Float3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない高速版）。
        /// </summary>
        public float SquaredDistance(Float3 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            float dz = z - other.z;
            return dx * dx + dy * dy + dz * dz;
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない高速版）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float SquaredDistance(Float3 a, Float3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return dx * dx + dy * dy + dz * dz;
        }

        /// <summary>
        /// チェビシェフ距離（L∞ノルム）。
        /// 各軸差分の絶対値の最大値。
        /// </summary>
        public float ChebyshevDistance(Float3 other) =>
            MathF.Max(
                MathF.Max(
                    MathF.Abs(x - other.x),
                    MathF.Abs(y - other.y)),
                MathF.Abs(z - other.z));

        /// <summary>
        /// チェビシェフ距離（L∞ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float ChebyshevDistance(Float3 a, Float3 b) =>
            MathF.Max(
                MathF.Max(
                    MathF.Abs(a.x - b.x),
                    MathF.Abs(a.y - b.y)),
                MathF.Abs(a.z - b.z));

        #endregion

        #region Interpolation

        /// <summary>線形補間。t=0でa、t=1でb。クランプなし。</summary>
        public static Float3 Lerp(Float3 a, Float3 b, float t) =>
            new(a.x+(b.x-a.x)*t, a.y+(b.y-a.y)*t, a.z+(b.z-a.z)*t);

        /// <summary>毎フレーム一定距離ずつ移動。</summary>
        public static Float3 MoveTowards(Float3 current, Float3 target, float maxDelta)
        {
            Float3 diff = target - current;
            float dist  = diff.Magnitude;
            if (dist <= maxDelta || dist < 1e-10f) return target;
            return current + diff / dist * maxDelta;
        }

        /// <summary>球面線形補間。t=0でa、t=1でb。クランプなし。</summary>
        public static Float3 Slerp(Float3 a, Float3 b, float t)
        {
            float dot = Dot(a.Normalized, b.Normalized);
            dot = Math.Clamp(dot, -1f, 1f);
            float theta = MathF.Acos(dot) * t;
            Float3 relative = (b - a * dot).Normalized;
            return a * MathF.Cos(theta) + relative * MathF.Sin(theta);
        }

        #endregion

        #region Angle

        /// <summary>2ベクトル間の角度（ラジアン、0〜π）。ゼロベクトルがある場合は0を返す。</summary>
        public static float Angle(Float3 a, Float3 b)
        {
            float denom = a.Magnitude * b.Magnitude;
            if (denom < 1e-10f) return 0f;
            float cos = Math.Clamp(Dot(a, b) / denom, -1f, 1f);
            return MathF.Acos(cos);
        }

        /// <summary>符号付き角度（ラジアン）。axisは正規化済みを前提とする。</summary>
        public static float SignedAngle(Float3 a, Float3 b, Float3 axis)
        {
            float angle = Angle(a, b);
            float sign  = MathF.Sign(Dot(Cross(a, b), axis));
            return angle * (sign == 0f ? 1f : sign);
        }

        #endregion

        #region Reflect

        /// <summary>反射ベクトル。inNormalは正規化済みを前提とする。</summary>
        public static Float3 Reflect(Float3 inDirection, Float3 inNormal) =>
            inDirection - 2f * Dot(inDirection, inNormal) * inNormal;
        
        #endregion

        #region Conversion

        /// <summary>
        /// intベクトルに変換。
        /// </summary>
        public Int3 ToInt3() => new((int)x, (int)y, (int)z);

        /// <summary>
        /// XY成分のみ取り出してFloat2に変換。
        /// </summary>
        public Float2 ToFloat2XY() => new(x, y);

        /// <summary>
        /// XZ成分のみ取り出してFloat2に変換。
        /// </summary>
        public Float2 ToFloat2XZ() => new(x, z);

        #endregion

        #region String Representation

        /// <summary>
        /// 文字列表現。
        /// </summary>
        /// <returns>文字列。例: "(1.0, 2.0, 3.0)"</returns>
        public override string ToString() => $"({x}, {y}, {z})";

        /// <summary>
        /// 書式指定子を受け取る文字列表現。数値のフォーマットをカスタマイズできる。
        /// </summary>
        /// <param name="format">数値のフォーマット</param>
        /// <param name="fp">フォーマットプロバイダー</param>
        /// <returns>文字列</returns>
        public string ToString(string? format, IFormatProvider? fp) =>
            $"({x.ToString(format, fp)}, {y.ToString(format, fp)}, {z.ToString(format, fp)})";

        #endregion

        #region Directions

        //// <summary>
        /// 主要6方向（上下左右前後）。
        /// </summary>
        public static class Float3Directions6
        {
            public static readonly Float3 Up = new(0, 1, 0);
            public static readonly Float3 Down = new(0, -1, 0);
            public static readonly Float3 Left = new(-1, 0, 0);
            public static readonly Float3 Right = new(1, 0, 0);
            public static readonly Float3 Forward = new(0, 0, 1);
            public static readonly Float3 Back = new(0, 0, -1);

            public static readonly Float3[] All = { Up, Down, Left, Right, Forward, Back };
        }
        
        public static Float3 UnitX => new(1f, 0f, 0f);
        public static Float3 UnitY => new(0f, 1f, 0f);
        public static Float3 UnitZ => new(0f, 0f, 1f);
        
        #endregion
    }

    /// <summary>
    /// 浮動小数4次元ベクトル。
    /// ホモジニアス座標や色表現に使用。
    /// </summary>
    [System.Serializable]
    public readonly struct Float4 : IEquatable<Float4>
    {
        public readonly float x;
        public readonly float y;
        public readonly float z;
        public readonly float w;

        private const float Epsilon = 1e-6f;

        /// <summary>ゼロベクトル (0, 0, 0, 0)</summary>
        public static Float4 Zero => new(0f, 0f, 0f, 0f);

        /// <summary>単位ベクトル (1, 1, 1, 1)</summary>
        public static Float4 One => new(1f, 1f, 1f, 1f);

        /// <summary>初期化</summary>
        public Float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        /// <summary>Float3から作成。wはデフォルト値。</summary>
        public Float4(Float3 xyz, float w = 1f)
        {
            x = xyz.x;
            y = xyz.y;
            z = xyz.z;
            this.w = w;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z, w) = myFloat4
        /// </summary>
        public void Deconstruct(out float x, out float y, out float z, out float w)
        {
            x = this.x;
            y = this.y;
            z = this.z;
            w = this.w;
        }

        #region Equality

        /// <summary>
        /// 厳密一致。Epsilon比較はApproximatelyEqualsを使う。
        /// </summary>
        public override bool Equals(object? obj) => obj is Float4 other && Equals(other);

        public bool Equals(Float4 other) =>
            x == other.x && y == other.y && z == other.z && w == other.w;

        public override int GetHashCode() => HashCode.Combine(x, y, z, w);

        public static bool operator ==(Float4 a, Float4 b) => a.Equals(b);

        public static bool operator !=(Float4 a, Float4 b) => !a.Equals(b);

        /// <summary>
        /// Epsilon比較による近似等値判定。
        /// Equals/GetHashCode の代替として使う。HashSetやDictionaryには使用
        /// </summary>
        public bool ApproximatelyEquals(Float4 other) =>
            MathF.Abs(x - other.x) < Epsilon &&
            MathF.Abs(y - other.y) < Epsilon &&
            MathF.Abs(z - other.z) < Epsilon &&
            MathF.Abs(w - other.w) < Epsilon;

        #endregion

        #region Arithmetic

        /// <summary>ベクトル加算</summary>
        public static Float4 operator +(Float4 a, Float4 b) =>
            new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);

        /// <summary>ベクトル減算</summary>
        public static Float4 operator -(Float4 a, Float4 b) =>
            new(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);

        /// <summary>スカラー倍</summary>
        public static Float4 operator *(Float4 a, float scalar) =>
            new(a.x * scalar, a.y * scalar, a.z * scalar, a.w * scalar);

        /// <summary>スカラー倍</summary>
        public static Float4 operator *(float scalar, Float4 a) => a * scalar;

        /// <summary>スカラー除算</summary>
        public static Float4 operator /(Float4 a, float scalar)
        {
            if (MathF.Abs(scalar) < Epsilon)
                throw new DivideByZeroException("Float4 division by zero.");

            return a * (1f / scalar);
        }

        /// <summary>加法逆元（符号反転）</summary>
        public static Float4 operator -(Float4 a) =>
            new(-a.x, -a.y, -a.z, -a.w);

        /// <summary>要素積 スケール変換などで使用</summary>
        public static Float4 Scale(Float4 a, Float4 b) =>
            new(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);

        /// <summary>要素ごとの最小値</summary>
        public static Float4 Min(Float4 a, Float4 b) =>
            new(MathF.Min(a.x, b.x), MathF.Min(a.y, b.y), MathF.Min(a.z, b.z), MathF.Min(a.w, b.w));
        
        /// <summary>要素ごとの最大値</summary>
        public static Float4 Max(Float4 a, Float4 b) =>
            new(MathF.Max(a.x, b.x), MathF.Max(a.y, b.y), MathF.Max(a.z, b.z), MathF.Max(a.w, b.w));
        
        #endregion

        #region Dot & Cross

        /// <summary>内積（ドット積）</summary>
        public float Dot(Float4 other) =>
            x * other.x + y * other.y + z * other.z + w * other.w;

        /// <summary>内積（ドット積）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float Dot(Float4 a, Float4 b) =>
            a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        
        // 外積（クロス積）。4次元では定義されないため、ここでは実装しない。
        
        #endregion

        #region Normalization

        /// <summary>
        /// ベクトルを正規化（方向を保ったまま、長さを1に）。
        /// ゼロベクトルの場合はゼロベクトルのままを返す。
        /// </summary>
        public Float4 Normalize()
        {
            float magnitudeSquared = Dot(this);

            if (magnitudeSquared < Epsilon)
                return Zero;

            if (MathF.Abs(magnitudeSquared - 1f) < Epsilon)
                return this;

            float magnitude = MathF.Sqrt(magnitudeSquared);
            return this / magnitude;
        }

        /// <summary>正規化されたベクトルを返すプロパティ。</summary>
        public Float4 Normalized => Normalize();
        
        #endregion

        #region Magnitude

        /// <summary>原点からの距離の二乗。</summary>
        public float MagnitudeSquared => x * x + y * y + z * z + w * w;

        /// <summary>原点からの距離。</summary>
        public float Magnitude => MathF.Sqrt(MagnitudeSquared);

        /// <summary>ベクトルがゼロベクトルかどうかを判定する。</summary>
        public bool IsZero => MagnitudeSquared < Epsilon;

        /// <summary>ベクトルの成分が有限かどうかを判定する。無限大やNaNが含まれていないことを確認するために使用。</summary>
        public bool IsFinite =>
            float.IsFinite(x) && float.IsFinite(y) && float.IsFinite(z) && float.IsFinite(w);
        
        /// <summary>長さをmaxに制限したベクトルを返す。</summary>
        public Float4 ClampMagnitude(float max)
        {
            // maxは非負でなければならない
            if (max < 0f) throw new ArgumentOutOfRangeException(nameof(max));

            // ベクトルの長さがmax以下ならそのまま返す
            float magSq = MagnitudeSquared;

            // ゼロベクトルの場合はそのまま返す
            if (magSq < Epsilon) return this;

            // すでにmax以下ならそのまま返す
            if (magSq <= max * max) return this;

            // 長さをmaxに制限して返す
            return this / MathF.Sqrt(magSq) * max;
        }

        #endregion

        #region Distance

        /// <summary>マンハッタン距離（L1ノルム）。</summary>
        public float ManhattanDistance(Float4 other) =>
            MathF.Abs(x - other.x) +
            MathF.Abs(y - other.y) +
            MathF.Abs(z - other.z) +
            MathF.Abs(w - other.w);
        
        /// <summary>マンハッタン距離（L1ノルム）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float ManhattanDistance(Float4 a, Float4 b) =>
            MathF.Abs(a.x - b.x) +
            MathF.Abs(a.y - b.y) +
            MathF.Abs(a.z - b.z) +
            MathF.Abs(a.w - b.w);

        /// <summary>ユークリッド距離（L2ノルム）。</summary>
        public float Distance(Float4 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            float dz = z - other.z;
            float dw = w - other.w;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz + dw * dw);
        }

        /// <summary>ユークリッド距離（L2ノルム）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float Distance(Float4 a, Float4 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            float dw = a.w - b.w;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz + dw * dw);
        }

        /// <summary>二乗ユークリッド距離（√ を計算しない高速版）。</summary>
        public float SquaredDistance(Float4 other)
        {
            float dx = x - other.x;
            float dy = y - other.y;
            float dz = z - other.z;
            float dw = w - other.w;
            return dx * dx + dy * dy + dz * dz + dw * dw;
        }

        /// <summary>二乗ユークリッド距離（√ を計算しない高速版）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float SquaredDistance(Float4 a, Float4 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            float dw = a.w - b.w;
            return dx * dx + dy * dy + dz * dz + dw * dw;
        }

        /// <summary>チェビシェフ距離（L∞ノルム）。</summary>
        public float ChebyshevDistance(Float4 other) =>
            MathF.Max(
                MathF.Max(
                    MathF.Max(
                        MathF.Abs(x - other.x),
                        MathF.Abs(y - other.y)),
                    MathF.Abs(z - other.z)),
                MathF.Abs(w - other.w));
        
        /// <summary>チェビシェフ距離（L∞ノルム）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float ChebyshevDistance(Float4 a, Float4 b) =>
            MathF.Max(
                MathF.Max(
                    MathF.Max(
                        MathF.Abs(a.x - b.x),
                        MathF.Abs(a.y - b.y)),
                    MathF.Abs(a.z - b.z)),
                MathF.Abs(a.w - b.w));

        #endregion

        #region Interpolation

        /// <summary>線形補間。t=0でa、t=1でb。クランプなし。</summary>
        public static Float4 Lerp(Float4 a, Float4 b, float t) =>
            new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t);
        
        /// <summary>毎フレーム一定距離ずつ移動。</summary>
        public static Float4 MoveTowards(Float4 current, Float4 target, float maxDelta)
        {
            Float4 diff = target - current;
            float dist  = diff.Magnitude;
            if (dist <= maxDelta || dist < 1e-10f) return target;
            return current + diff / dist * maxDelta;
        }

        /// <summary>球面線形補間（Slerp）。t=0でa、t=1でb。クランプなし。aとbは正規化されていることが前提。</summary>
        public static Float4 Slerp(Float4 a, Float4 b, float t)
        {
            float dot = Dot(a, b);
            dot = Math.Clamp(dot, -1f, 1f);

            float theta = MathF.Acos(dot) * t;
            Float4 relativeVec = (b - a * dot).Normalize();
            return a * MathF.Cos(theta) + relativeVec * MathF.Sin(theta);
        }

        #endregion

        #region Angle

        /// <summary>2ベクトル間の角度（ラジアン、0〜π）。ゼロベクトルがある場合は0を返す。</summary>
        public static float Angle(Float4 a, Float4 b)
        {
            float denom = a.Magnitude * b.Magnitude;
            if (denom < 1e-10f) return 0f;
            float cos = Math.Clamp(Dot(a, b) / denom, -1f, 1f);
            return MathF.Acos(cos);
        }

        #endregion

        #region Reflect

        /// <summary>反射ベクトル。inNormalは正規化済みを前提とする。</summary>
        public static Float4 Reflect(Float4 inDirection, Float4 inNormal) =>
            inDirection - 2f * Dot(inDirection, inNormal) * inNormal;
        
        #endregion

        #region Conversion

        /// <summary>XYZ成分のみをFloat3に変換。</summary>
        public Float3 ToFloat3() => new(x, y, z);

        #endregion

        #region String Representation

        /// <summary>
        /// 文字列表現。
        /// </summary> 
        /// <returns>文字列。例: "(1.0, 2.0, 3.0, 4.0)"</returns>
        public override string ToString() => $"({x}, {y}, {z}, {w})";

        /// <summary>
        /// 書式指定子を受け取る文字列表現。数値の
        /// フォーマットをカスタマイズできる。
        /// </summary>
        /// <param name="format">数値のフォーマット</param>
        /// <param name="fp">フォーマットプロバイダー</param>
        /// <returns>文字列</returns>
        public string ToString(string? format, IFormatProvider? fp) =>
            $"({x.ToString(format, fp)}, {y.ToString(format, fp)}, {z.ToString(format, fp)}, {w.ToString(format, fp)})";

        #endregion

        #region Directions
        
        public static Float4 UnitX => new(1f, 0f, 0f, 0f);
        public static Float4 UnitY => new(0f, 1f, 0f, 0f);
        public static Float4 UnitZ => new(0f, 0f, 1f, 0f);
        public static Float4 UnitW => new(0f, 0f, 0f, 1f);
        
        #endregion
    }
}