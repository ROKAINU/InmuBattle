#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 整数2次元ベクトル。
    /// </summary>
    [System.Serializable]
    public readonly struct Int2 : IEquatable<Int2>
    {
        public readonly int x;
        public readonly int y;

        /// <summary>原点 (0, 0)</summary>
        public static Int2 Zero => new(0, 0);

        /// <summary>単位ベクトル (1, 1)</summary>
        public static Int2 One => new(1, 1);

        /// <summary>初期化</summary>
        public Int2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y) = myInt2;
        /// </summary>
        public void Deconstruct(out int x, out int y) { x = this.x; y = this.y; }

        #region Equality & Hashing

        public override bool Equals(object? obj) => obj is Int2 other && Equals(other);

        public bool Equals(Int2 other) => x == other.x && y == other.y;

        public override int GetHashCode() => HashCode.Combine(x, y);

        public static bool operator ==(Int2 left, Int2 right) => left.Equals(right);

        public static bool operator !=(Int2 left, Int2 right) => !left.Equals(right);

        #endregion

        #region Arithmetic

        /// <summary>ベクトル加算</summary>
        public static Int2 operator +(Int2 a, Int2 b) => new(a.x + b.x, a.y + b.y);

        /// <summary>ベクトル減算</summary>
        public static Int2 operator -(Int2 a, Int2 b) => new(a.x - b.x, a.y - b.y);

        /// <summary>スカラー倍</summary>
        public static Int2 operator *(Int2 a, int scalar) => new(a.x * scalar, a.y * scalar);

        /// <summary>スカラー倍</summary>
        public static Int2 operator *(int scalar, Int2 a) => a * scalar;

        /// <summary>スカラー除算</summary>
        public static Int2 operator /(Int2 a, int scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Int2 division by zero.");

            return new(a.x / scalar, a.y / scalar);
        }

        /// <summary>加法逆元（符号反転）</summary>
        public static Int2 operator -(Int2 a) => new(-a.x, -a.y);

        /// <summary>要素積 スケール変換などで使用</summary>
        public static Int2 Scale(Int2 a, Int2 b) => new(a.x * b.x, a.y * b.y);

        /// <summary>要素ごとの最小値</summary>
        public static Int2 Min(Int2 a, Int2 b) => new(Math.Min(a.x, b.x), Math.Min(a.y, b.y));

        /// <summary>要素ごとの最大値</summary>
        public static Int2 Max(Int2 a, Int2 b) => new(Math.Max(a.x, b.x), Math.Max(a.y, b.y));

        #endregion

        #region Dot & Cross

        /// <summary>内積（ドット積）</summary>
        public long Dot(Int2 other) => (long)x * other.x + (long)y * other.y;

        /// <summary>内積（ドット積）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static long Dot(Int2 a, Int2 b) => (long)a.x * b.x + (long)a.y * b.y;

        /// <summary>
        /// 外積（クロス積）のZ成分。2Dでは符号で回転方向を判定できる。
        /// 正 → other は左側, 負 → other は右側
        /// </summary>
        public long Cross(Int2 other) => (long)x * other.y - (long)y * other.x;
        
        /// <summary>外積（クロス積）。静的メソッド版。インスタンスを作らずに計算できる。右手系。</summary>
        public static long Cross(Int2 a, Int2 b)  => (long)a.x * b.y - (long)a.y * b.x;

        #endregion

        #region Normalization

        /// <summary>
        /// ベクトルを正規化（方向を保ったまま、長さを1に）。
        /// ゼロベクトルの場合はゼロベクトルのままを返す。
        /// </summary>
        public Float2 Normalize()
        {
            long magnitudeSquared = MagnitudeSquared;

            if (magnitudeSquared == 0) return Float2.Zero;

            float magnitude = MathF.Sqrt(magnitudeSquared);

            return new Float2(x / magnitude, y / magnitude);
        }

        /// <summary>
        /// 正規化されたベクトルを返すプロパティ。
        /// </summary>
        public Float2 Normalized => Normalize();

        /// <summary>2D垂直ベクトル（反時計回り90度）。</summary>
        public Int2 Perpendicular => new(-y, x);
        
        #endregion

        #region Magnitude

        /// <summary>
        /// 原点からの距離の二乗。
        /// </summary>
        public long MagnitudeSquared => (long)x * x + (long)y * y;

        /// <summary>
        /// 原点からの距離。
        /// </summary>
        public float Magnitude => MathF.Sqrt(MagnitudeSquared);

        /// <summary>ゼロベクトル判定</summary>
        public bool IsZero => x == 0 && y == 0;

        /// <summary>ベクトルの成分が有限かどうかを判定する。無限大やNaNが含まれていないことを確認するために使用。</summary>
        public bool IsFinite => true; // 整数ベクトルは常に有限
        
        /// <summary>長さをmaxに制限したベクトルを返す。</summary>
        public Float2 ClampMagnitude(float max)
        {
            // maxは非負でなければならない
            if (max < 0) throw new ArgumentOutOfRangeException(nameof(max), "max must be non-negative.");

            // ベクトルの長さの二乗を計算
            float magSq = MagnitudeSquared;

            // ゼロベクトルの場合はそのまま返す
            if (magSq == 0) return Float2.Zero;

            // すでにmax以下ならそのまま返す
            if (magSq <= max * max) return ToFloat2();

            // 長さがMax以上の場合は、長さがmaxになるようにスケーリングして返す
            return ToFloat2() / MathF.Sqrt(magSq) * max;
        }

        #endregion

        #region Distance

        /// <summary>
        /// マンハッタン距離（L1ノルム）。
        /// 直線移動のみの距離。
        /// </summary>
        public int ManhattanDistance(Int2 other)
        {
            return Math.Abs(x - other.x) + Math.Abs(y - other.y);
        }
        
        /// <summary>
        /// マンハッタン距離（L1ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static int ManhattanDistance(Int2 a, Int2 b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }

        /// <summary>
        /// ユークリッド距離（L2ノルム）。
        /// 直線距離。
        /// </summary>
        public float Distance(Int2 other)
        {
            long dx = x - other.x;
            long dy = y - other.y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// ユークリッド距離（L2ノルム）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static float Distance(Int2 a, Int2 b)
        {
            long dx = a.x - b.x;
            long dy = a.y - b.y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない快速版）。
        /// </summary>
        public long SquaredEuclideanDistance(Int2 other)
        {
            long dx = x - other.x;
            long dy = y - other.y;
            return dx * dx + dy * dy;
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない快速版）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static long SquaredEuclideanDistance(Int2 a, Int2 b)
        {
            long dx = a.x - b.x;
            long dy = a.y - b.y;
            return dx * dx + dy * dy;
        }

        /// <summary>
        /// チェビシェフ距離（L∞ノルム、チェス盤距離）。
        /// 斜め移動を含めた最小移動数。
        /// </summary>
        public int ChebyshevDistance(Int2 other)
        {
            return Math.Max(Math.Abs(x - other.x), Math.Abs(y - other.y));
        }

        /// <summary>
        /// チェビシェフ距離（L∞ノルム、チェス盤距離）。静的メソッド版。インスタンスを作らずに計算できる。
        /// </summary>
        public static int ChebyshevDistance(Int2 a, Int2 b)
        {
            return Math.Max(Math.Abs(a.x - b.x), Math.Abs(a.y - b.y));
        }

        #endregion

        #region Interpolation

        /// <summary>
        /// 線形補間。t=0でa、t=1でb。クランプなし。
        /// 整数間の補間は小数になるためFloat2を返す。
        /// </summary>
        public static Float2 Lerp(Int2 a, Int2 b, float t) =>
            new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);

        /// <summary>
        /// 毎フレーム一定距離ずつ移動。
        /// 整数グリッド上の移動はFloat2経由で行い、必要に応じてToInt2()で戻す。
        /// </summary>
        public static Float2 MoveTowards(Int2 current, Int2 target, float maxDelta)
        {
            Float2 diff = target.ToFloat2() - current.ToFloat2();
            float dist  = diff.Magnitude;
            if (dist <= maxDelta || dist < 1e-10f) return target.ToFloat2();
            return current.ToFloat2() + diff / dist * maxDelta;
        }

        #endregion

        #region Angle

        /// <summary>2ベクトル間の角度（ラジアン、0〜π）</summary>
        public static float Angle(Int2 a, Int2 b)
        {
            float denom = a.Magnitude * b.Magnitude;
            if (denom < 1e-10f) return 0f;
            float cos = Math.Clamp((float)Dot(a, b) / denom, -1f, 1f);
            return MathF.Acos(cos);
        }

        /// <summary>符号付き角度（ラジアン、−π〜π）。正→反時計回り。</summary>
        public static float SignedAngle(Int2 a, Int2 b) =>
            MathF.Atan2((float)Cross(a, b), (float)Dot(a, b));

        #endregion

        #region Reflect

        /// <summary>
        /// 反射ベクトル。inNormalは正規化済みFloat2を前提とする。
        /// 整数ベクトルを反射した結果は小数になるためFloat2を返す。
        /// 弾・レーザーの反射に使用。
        /// </summary>
        public static Float2 Reflect(Int2 inDirection, Float2 inNormal) =>
            inDirection.ToFloat2() - 2f * Float2.Dot(inDirection.ToFloat2(), inNormal) * inNormal;

        #endregion

        #region Conversion

        /// <summary>
        /// floatベクトルに変換。
        /// </summary>
        public Float2 ToFloat2() => new(x, y);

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
        /// <param name="formatProvider">フォーマットプロバイダー</param>
        /// <returns>文字列</returns>
        public string ToString(string format, IFormatProvider? formatProvider = null) =>
            $"({x.ToString(format, formatProvider)}, {y.ToString(format, formatProvider)})"; 
        
        #endregion

        #region Directions

        /// <summary>
        /// 主要4方向（上下左右）。
        /// </summary>
        public static class Int2Directions4
        {
            public static readonly Int2 Up = new(0, 1);
            public static readonly Int2 Down = new(0, -1);
            public static readonly Int2 Left = new(-1, 0);
            public static readonly Int2 Right = new(1, 0);

            public static readonly Int2[] All = { Up, Down, Left, Right };
        }
        
        /// <summary>
        /// 主要8方向（上下左右 + 斜め）。
        /// </summary>
        public static class Int2Directions8
        {
            public static readonly Int2 Up = new(0, 1);
            public static readonly Int2 Down = new(0, -1);
            public static readonly Int2 Left = new(-1, 0);
            public static readonly Int2 Right = new(1, 0);
            /// 斜め方向は、正規化されると (±0.707, ±0.707) になる
            public static readonly Int2 UpLeft = new(-1, 1);
            public static readonly Int2 UpRight = new(1, 1);
            public static readonly Int2 DownLeft = new(-1, -1);
            public static readonly Int2 DownRight = new(1, -1);

            public static readonly Int2[] All = { Up, Down, Left, Right, UpLeft, UpRight, DownLeft, DownRight };
        }

        #endregion
    }

    /// <summary>
    /// 整数3次元ベクトル。
    /// </summary>
    [System.Serializable]
    public readonly struct Int3 : IEquatable<Int3>
    {
        public readonly int x;
        public readonly int y;
        public readonly int z;
        
        /// <summary>原点 (0, 0, 0)</summary>
        public static Int3 Zero => new(0, 0, 0);

        /// <summary>単位ベクトル (1, 1, 1)</summary>
        public static Int3 One => new(1, 1, 1);

        /// <summary>初期化</summary>
        public Int3(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        /// <summary>
        /// 分解。タプルのように、個々の成分を直接取得できる。
        /// 例: var (x, y, z) = myInt3;
        /// </summary>
        public void Deconstruct(out int x, out int y, out int z) { x = this.x; y = this.y; z = this.z; }

        #region Equality & Hashing

        public override bool Equals(object? obj) => obj is Int3 other && Equals(other);
        
        public bool Equals(Int3 other) => x == other.x && y == other.y && z == other.z;
        
        public override int GetHashCode() => HashCode.Combine(x, y, z);
        
        public static bool operator ==(Int3 a, Int3 b) => a.Equals(b);
        
        public static bool operator !=(Int3 a, Int3 b) => !a.Equals(b);

        #endregion

        #region Arithmetic

        /// <summary>ベクトル加算</summary>
        public static Int3 operator +(Int3 a, Int3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);

        /// <summary>ベクトル減算</summary>
        public static Int3 operator -(Int3 a, Int3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);

        /// <summary>スカラー倍</summary>
        public static Int3 operator *(Int3 a, int scalar) => new(a.x * scalar, a.y * scalar, a.z * scalar);

        /// <summary>スカラー倍</summary>
        public static Int3 operator *(int scalar, Int3 a) => a * scalar;

        /// <summary>スカラー除算</summary>
        public static Int3 operator /(Int3 a, int scalar)
        {
            if (scalar == 0) 
                throw new DivideByZeroException("Int3 division by zero.");
            
            return new(a.x / scalar, a.y / scalar, a.z / scalar);
        }

        /// <summary>符号反転</summary>
        public static Int3 operator -(Int3 a) => new(-a.x, -a.y, -a.z);

        /// <summary>要素積 スケール変換などで使用</summary>
        public static Int3 Scale(Int3 a, Int3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

        /// <summary>要素ごとの最小値</summary>
        public static Int3 Min(Int3 a, Int3 b) => new(Math.Min(a.x, b.x), Math.Min(a.y, b.y), Math.Min(a.z, b.z));

        /// <summary>要素ごとの最大値</summary>
        public static Int3 Max(Int3 a, Int3 b) => new(Math.Max(a.x, b.x), Math.Max(a.y, b.y), Math.Max(a.z, b.z));

        #endregion

        #region Dot & Cross

        /// <summary>内積（ドット積）</summary>
        public long Dot(Int3 other) =>
            (long)x * other.x + (long)y * other.y + (long)z * other.z;

        /// <summary>内積（ドット積）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static long Dot(Int3 a, Int3 b) =>
            (long)a.x * b.x + (long)a.y * b.y + (long)a.z * b.z;

        /// <summary>
        /// 外積（クロス積）。右手系。
        /// </summary>
        public Int3 Cross(Int3 other) => new(
            y * other.z - z * other.y,
            z * other.x - x * other.z,
            x * other.y - y * other.x);
        
        /// <summary>外積（クロス積）。静的メソッド版。インスタンスを作らずに計算できる。右手系。</summary>
        public static Int3 Cross(Int3 a, Int3 b) => a.Cross(b);

        #endregion

        #region Normalization

        /// <summary>
        /// ベクトルを正規化（方向を保ったまま、長さを1に）。
        /// ゼロベクトルの場合はゼロベクトルのままを返す。
        /// </summary>
        public Float3 Normalize()
        {
            if (x == 0 && y == 0 && z == 0) return Float3.Zero;
            float mag = Magnitude;
            return new Float3(x / mag, y / mag, z / mag);
        }

        /// <summary>
        /// 正規化されたベクトルを返すプロパティ。
        /// </summary>
        /// <returns></returns>
        public Float3 Normalized => Normalize();

        #endregion

        #region Magnitude

        /// <summary>
        /// 原点からの距離の二乗。
        /// </summary>
        public long MagnitudeSquared => (long)x * x + (long)y * y + (long)z * z;

        /// <summary>
        /// 原点からの距離。
        /// </summary>
        public float Magnitude => MathF.Sqrt(MagnitudeSquared);

        /// <summary>ゼロベクトル判定</summary>
        public bool IsZero => x == 0 && y == 0 && z == 0;

        /// <summary>ベクトルの成分が有限かどうかを判定する。無限大やNaNが含まれていないことを確認するために使用。</summary>
        public bool IsFinite => true; // 整数ベクトルは常に有限

        /// <summary>長さをmaxに制限したベクトルを返す。</summary>
        public Float3 ClampMagnitude(float max)
        {
            // maxは非負でなければならない
            if (max < 0) throw new ArgumentOutOfRangeException(nameof(max), "max must be non-negative.");
            
            // ベクトルの長さの二乗を計算
            float magSq = MagnitudeSquared;

            // ゼロベクトルの場合はそのまま返す
            if (magSq == 0) return Float3.Zero;

            // すでにmax以下ならそのまま返す
            if (magSq <= max * max) return ToFloat3();

            // 長さがMax以上の場合は、長さがmaxになるようにスケーリングして返す
            return ToFloat3() / MathF.Sqrt(magSq) * max;
        }

        #endregion

        #region Distance

        /// <summary>
        /// マンハッタン距離（L1ノルム）。
        /// 軸方向移動のみの距離。
        /// </summary>
        public int ManhattanDistance(Int3 other)
        {
            return
                Math.Abs(x - other.x) +
                Math.Abs(y - other.y) +
                Math.Abs(z - other.z);
        }

        /// <summary>マンハッタン距離（L1ノルム）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static int ManhattanDistance(Int3 a, Int3 b) 
        {
            return
                Math.Abs(a.x - b.x) +
                Math.Abs(a.y - b.y) +
                Math.Abs(a.z - b.z);
        }

        /// <summary>
        /// ユークリッド距離（L2ノルム）。
        /// 直線距離。
        /// </summary>
        public float Distance(Int3 other)
        {
            long dx = x - other.x;
            long dy = y - other.y;
            long dz = z - other.z;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>ユークリッド距離（L2ノルム）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static float Distance(Int3 a, Int3 b) 
        {
            long dx = a.x - b.x;
            long dy = a.y - b.y;
            long dz = a.z - b.z;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>
        /// 二乗ユークリッド距離（√ を計算しない高速版）。
        /// </summary>
        public long SquaredEuclideanDistance(Int3 other)
        {
            long dx = x - other.x;
            long dy = y - other.y;
            long dz = z - other.z;

            return dx * dx + dy * dy + dz * dz;
        }

        /// <summary>二乗ユークリッド距離（√ を計算しない高速版）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static long SquaredEuclideanDistance(Int3 a, Int3 b)
        {
            long dx = a.x - b.x;
            long dy = a.y - b.y;
            long dz = a.z - b.z;

            return dx * dx + dy * dy + dz * dz;
        }

        /// <summary>
        /// チェビシェフ距離（L∞ノルム、チェス盤距離）。
        /// 斜め移動を含めた最小移動数。
        /// </summary>
        public int ChebyshevDistance(Int3 other)
        {
            return Math.Max(
                Math.Max(
                    Math.Abs(x - other.x),
                    Math.Abs(y - other.y)),
                Math.Abs(z - other.z));
        }

        /// <summary>チェビシェフ距離（L∞ノルム、チェス盤距離）。静的メソッド版。インスタンスを作らずに計算できる。</summary>
        public static int ChebyshevDistance(Int3 a, Int3 b)
        {
            return Math.Max(
                Math.Max(
                    Math.Abs(a.x - b.x),
                    Math.Abs(a.y - b.y)),
                Math.Abs(a.z - b.z));
        }

        #endregion

        #region Interpolation

        /// <summary>線形補間。戻り値はFloat3。</summary>
        public static Float3 Lerp(Int3 a, Int3 b, float t) =>
            new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);

        /// <summary>毎フレーム一定距離ずつ移動。戻り値はFloat3。</summary>
        public static Float3 MoveTowards(Int3 current, Int3 target, float maxDelta)
        {
            Float3 diff = target.ToFloat3() - current.ToFloat3();
            float dist  = diff.Magnitude;
            if (dist <= maxDelta || dist < 1e-10f) return target.ToFloat3();
            return current.ToFloat3() + diff / dist * maxDelta;
        }

        #endregion

        #region Angle

        /// <summary>2ベクトル間の角度（ラジアン、0〜π）</summary>
        public static float Angle(Int3 a, Int3 b)
        {
            float denom = a.Magnitude * b.Magnitude;
            if (denom < 1e-10f) return 0f;
            float cos = Math.Clamp((float)Dot(a, b) / denom, -1f, 1f);
            return MathF.Acos(cos);
        }

        /// <summary>符号付き角度（ラジアン）。axisは正規化済みFloat3を前提とする。</summary>
        public static float SignedAngle(Int3 a, Int3 b, Float3 axis)
        {
            float angle = Angle(a, b);
            Float3 crossed = Cross(a, b).ToFloat3();
            float sign = MathF.Sign(Float3.Dot(crossed, axis));
            return angle * (sign == 0f ? 1f : sign);
        }

        #endregion

        #region Reflect

        /// <summary>
        /// 反射ベクトル。inNormalは正規化済みFloat3を前提とする。
        /// 戻り値はFloat3。
        /// </summary>
        public static Float3 Reflect(Int3 inDirection, Float3 inNormal) =>
            inDirection.ToFloat3() - 2f * Float3.Dot(inDirection.ToFloat3(), inNormal) * inNormal;

        #endregion

        #region Conversion

        /// <summary>
        /// floatベクトルに変換。
        /// </summary>
        public Float3 ToFloat3() => new(x, y, z);

        #endregion

        #region String Representation
        
        /// <summary>
        /// 文字列表現。
        /// </summary> 
        /// <returns>文字列。例: "(3, 4, 5)"</returns>
        public override string ToString() => $"({x}, {y}, {z})";

        /// <summary>
        /// 書式指定子を受け取る文字列表現。数値のフォーマットをカスタマイズできる。
        /// </summary>
        /// <param name="format">数値のフォーマット</param>
        /// <param name="formatProvider">フォーマットプロバイダー</param>
        /// <returns>文字列</returns>
        public string ToString(string format, IFormatProvider? formatProvider = null) =>
            $"({x.ToString(format, formatProvider)}, {y.ToString(format, formatProvider)}, {z.ToString(format, formatProvider)})";
        
        #endregion

        #region Directions

        /// <summary>
        /// 主要6方向（上下左右前後）。
        /// </summary>
        public static class Int3Directions6
        {
            public static readonly Int3 Up = new(0, 1, 0);
            public static readonly Int3 Down = new(0, -1, 0);
            public static readonly Int3 Left = new(-1, 0, 0);
            public static readonly Int3 Right = new(1, 0, 0);
            public static readonly Int3 Forward = new(0, 0, 1);
            public static readonly Int3 Back = new(0, 0, -1);

            public static readonly Int3[] All = { Up, Down, Left, Right, Forward, Back };
        }

        #endregion
    }
}