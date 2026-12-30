#nullable enable
using System;

/// <summary>
/// Unity非依存。Domain/Application で安全に使用可能。
/// </summary>
namespace Game.Kernel
{
    /// <summary>
    /// 2D回転。角度（ラジアン）で表現。-π～πの範囲に正規化される。
    /// </summary>
    [System.Serializable]
    public readonly struct Rot2D : IEquatable<Rot2D>
    {
        /// <summary>回転角度（ラジアン）。-π～π の範囲。</summary>
        public readonly float Angle;

        private const float Epsilon = 1e-6f;

        /// <summary>回転なし (0)</summary>
        public static Rot2D Zero => new(0f);

        /// <summary>初期化。角度は自動的に -π～π の範囲に正規化される。</summary>
        public Rot2D(float angleRad)
        {
            Angle = NormalizeAngle(angleRad);
        }

        /// <summary>角度（度数法）から初期化。</summary>
        public static Rot2D FromDegrees(float degrees) =>
            new(degrees * MathF.PI / 180f);

        /// <summary>角度を -π～π の範囲に正規化。</summary>
        private static float NormalizeAngle(float angleRad)
        {
            // -π～π の範囲に正規化
            angleRad = angleRad % (MathF.PI * 2f);
            if (angleRad > MathF.PI)
                angleRad -= MathF.PI * 2f;
            else if (angleRad < -MathF.PI)
                angleRad += MathF.PI * 2f;

            return angleRad;
        }

        /// <summary>回転角度を度数法で取得。</summary>
        public float Degrees => Angle * 180f / MathF.PI;

        /// <summary>回転を表す方向ベクトル。</summary>
        public Dir2D Direction => (Dir2D)new Float2(MathF.Cos(Angle), MathF.Sin(Angle));

        #region Equality

        /// <summary>
        /// 厳密な等値判定。完全に同じ回転を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の回転である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Rot2D other && Equals(other);

        public bool Equals(Rot2D other) => Angle == other.Angle;

        public override int GetHashCode() => Angle.GetHashCode();

        public static bool operator ==(Rot2D a, Rot2D b) => a.Equals(b);

        public static bool operator !=(Rot2D a, Rot2D b) => !a.Equals(b);

        /// <summary>
        /// 近似的な等値判定。回転がほぼ同じであれば等しいと判断される。HashSetやDictionaryには使用しないこと。
        /// </summary>
        public bool ApproximatelyEquals(Rot2D other) =>
            MathF.Abs(Angle - other.Angle) < Epsilon;

        #endregion

        #region Operations

        /// <summary>回転加算。</summary>
        public static Rot2D operator +(Rot2D a, Rot2D b) => new(a.Angle + b.Angle);

        /// <summary>回転減算。</summary>
        public static Rot2D operator -(Rot2D a, Rot2D b) => new(a.Angle - b.Angle);

        /// <summary>回転スカラー倍。</summary>
        public static Rot2D operator *(Rot2D r, float scalar) => new(r.Angle * scalar);

        /// <summary>回転スカラー倍。</summary>
        public static Rot2D operator *(float scalar, Rot2D r) => r * scalar;

        /// <summary>反対方向に回転。</summary>
        public static Rot2D operator -(Rot2D r) => new(-r.Angle);

        /*
            許可される演算:
            Rot * Pos → Pos  (座標を回転)
            Rot * Vel → Vel  (速度を回転)
            Rot * Dir → Dir  (方向を回転)
        */
        
        /// <summary>
        /// Rot * Pos → Pos
        /// 座標を回転させる。
        /// </summary>
        public static Pos2D operator *(Rot2D r, Pos2D p)
        {
            Float2 rotated = r.Rotate((Float2)p);
            return new Pos2D(rotated);
        }

        /// <summary>
        /// Rot * Vel → Vel
        /// 速度を回転させる。
        /// </summary>
        public static Vel2D operator *(Rot2D r, Vel2D v)
        {
            Float2 rotated = r.Rotate((Float2)v);
            return new Vel2D(rotated);
        }

        /// <summary>
        /// Rot * Dir → Dir
        /// 方向を回転させる。
        /// </summary>
        public static Dir2D operator *(Rot2D r, Dir2D d)
        {
            Float2 rotated = r.Rotate((Float2)d);
            return (Dir2D)rotated; // 回転の結果がゼロベクトルになることはないため。
        }

        #endregion

        #region Rotation
        /// <summary>ベクトルをこの回転で回転させる。</summary>
        public Float2 Rotate(Float2 v)
        {
            float cos = MathF.Cos(Angle);
            float sin = MathF.Sin(Angle);

            return new Float2(
                v.x * cos - v.y * sin,
                v.x * sin + v.y * cos);
        }

        /// <summary>2つの回転間の角度差（ラジアン、0～π）</summary>
        public static float AngularDistance(Rot2D a, Rot2D b)
        {
            float diff = a.Angle - b.Angle;

            // -π～π に正規化
            if (diff > MathF.PI) diff -= MathF.PI * 2f;
            if (diff < -MathF.PI) diff += MathF.PI * 2f;

            return MathF.Abs(diff);
        }

        #endregion

        #region Interpolation

        /// <summary>線形補間。</summary>
        public static Rot2D Lerp(Rot2D a, Rot2D b, float t)
        {
            float diff = b.Angle - a.Angle;
            if (diff > MathF.PI)  diff -= MathF.PI * 2f;
            if (diff < -MathF.PI) diff += MathF.PI * 2f;
            return new(a.Angle + diff * t);
        }

        #endregion

        #region Matrix Conversion

        /// <summary>回転を表す行列。</summary>
        public Matrix3x3 ToMatrix3x3() => Matrix3x3.Rotation2D(Angle);

        /// <summary>回転を表す4x4行列。</summary>
        public Matrix4x4 ToMatrix4x4() => Matrix4x4.RotationZ(Angle);

        #endregion

        #region String Representation

        public override string ToString() => $"Rot2D({Degrees:F1}°)";

        #endregion
    }

    /// <summary>
    /// 3D回転。クォータニオンで表現。常に正規化されている。
    /// </summary>
    [System.Serializable]
    public readonly struct Rot3D : IEquatable<Rot3D>
    {
        /// <summary>回転を表すクォータニオン。常に正規化済み。</summary>
        public readonly Quaternion Value;

        private const float Epsilon = 1e-6f;

        /// <summary>回転なし。恒等クォータニオン。</summary>
        public static Rot3D Identity => new(Quaternion.Identity);

        /// <summary>初期化。自動的に正規化される。</summary>
        public Rot3D(Quaternion quaternion)
        {
            Value = quaternion;
        }

        /// <summary>軸と角度から初期化。</summary>
        public Rot3D(Dir3D axis, float angleRad) : this(Quaternion.FromAxisAngle((Float3)axis, angleRad)) { }

        /// <summary>Euler角（度数法）から初期化。</summary>
        public static Rot3D FromEuler(float x, float y, float z) =>
            new(Quaternion.FromEuler(x, y, z));

        /// <summary>Euler角（ラジアン）から初期化。</summary>
        public static Rot3D FromEulerRad(float x, float y, float z) =>
            new(Quaternion.FromEulerRad(x, y, z));

        /// <summary>回転行列から初期化。</summary>
        public static Rot3D FromMatrix3x3(Matrix3x3 matrix) =>
            new(Quaternion.FromMatrix3x3(matrix));

        /// <summary>Quaternionに暗黙変換。正規化を保証。</summary>
        public static implicit operator Quaternion(Rot3D r) => r.Value;

        /// <summary>明示的な変換。</summary>
        public static explicit operator Rot3D(Quaternion q) => new(q);

        /// <summary>回転をEuler角（度数法）で取得。</summary>
        public Float3 ToEuler() => Value.ToEuler();

        /// <summary>軸と角度で取得。</summary>
        public void ToAxisAngle(out Dir3D axis, out float angle)
        {
            Value.ToAxisAngle(out Float3 axisVec, out angle);
            axis = Dir3D.TryCreate(axisVec)
                    .Match(
                        some: dir => dir,
                        none: () => throw new InvalidOperationException(
                            "Failed to create axis direction from quaternion.")
                    );
        }

        #region Equality

        /// <summary>
        /// 厳密な等値判定。完全に同じ回転を保持している場合にのみ等しいと判断される。
        /// 浮動小数点の誤差を考慮せず、厳密に同一の回転である必要がある場合に使用する。
        /// </summary>
        public override bool Equals(object? obj) => obj is Rot3D other && Equals(other);

        public bool Equals(Rot3D other) => Value.Equals(other.Value);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(Rot3D a, Rot3D b) => a.Equals(b);

        public static bool operator !=(Rot3D a, Rot3D b) => !a.Equals(b);

        /// <summary>
        /// 近似的な等値判定。回転がほぼ同じ（Epsilon以内）であれば等しいとみなす。
        /// 浮動小数点の誤差を考慮し、ほぼ同一の回転であれば等しいと判断される場合に使用する。HashSetやDictionaryには使用しないこと。
        /// RotationEquals は q と -q を同一視するため、回転として近似等値が必要な場面ではこちらを使う。
        /// </summary>
        public bool ApproximatelyEquals(Rot3D other) =>
            Value.RotationEquals(other.Value);

        #endregion

        #region Operations

        /// <summary>回転合成。回転を適用する。</summary>
        public static Rot3D operator *(Rot3D a, Rot3D b) => new(a.Value * b.Value);

        /// <summary>反対の回転（逆回転）。</summary>
        public static Rot3D operator -(Rot3D r) => new(r.Value.Conjugate);

        /// <summary>ベクトルをこの回転で回転させる。</summary>
        public static Float3 operator *(Rot3D r, Float3 v) => r.Value * v;

        /*
            許可される演算:
            Rot * Pos → Pos  (座標を回転)
            Rot * Vel → Vel  (速度を回転)
            Rot * Dir → Dir  (方向を回転)
        */
        
        /// <summary>
        /// Rot * Pos → Pos
        /// 座標を回転させる。
        /// </summary>
        public static Pos3D operator *(Rot3D r, Pos3D p)
        {
            Float3 rotated = r.Value * (Float3)p;
            return new Pos3D(rotated);
        }

        /// <summary>
        /// Rot * Vel → Vel
        /// 速度を回転させる。
        /// </summary>
        public static Vel3D operator *(Rot3D r, Vel3D v)
        {
            Float3 rotated = r.Value * (Float3)v;
            return new Vel3D(rotated);
        }

        /// <summary>
        /// Rot * Dir → Dir
        /// 方向を回転させる。
        /// </summary>
        public static Dir3D operator *(Rot3D r, Dir3D d)
        {
            Float3 rotated = r.Value * (Float3)d;
            return (Dir3D)rotated; // 回転の結果がゼロベクトルになることはないため。
        }

        #endregion
    
        #region Rotation

        /// <summary>2つの回転間の角度（ラジアン、0～π）</summary>
        public static float Angle(Rot3D a, Rot3D b) => Quaternion.Angle(a.Value, b.Value);

        #endregion

        #region Interpolation

        /// <summary>線形補間。</summary>
        public static Rot3D Lerp(Rot3D a, Rot3D b, float t) =>
            new(Quaternion.Lerp(a.Value, b.Value, t));

        /// <summary>球面線形補間。</summary>
        public static Rot3D Slerp(Rot3D a, Rot3D b, float t) =>
            new(Quaternion.Slerp(a.Value, b.Value, t));

        #endregion

        #region Matrix Conversion

        /// <summary>回転を表す3x3行列。</summary>
        public Matrix3x3 ToMatrix3x3() => Value.ToMatrix3x3();

        /// <summary>回転を表す4x4行列。</summary>
        public Matrix4x4 ToMatrix4x4() => Value.ToMatrix4x4();

        #endregion

        #region String Representation

        public override string ToString() => $"Rot3D{Value.ToEuler()}";

        #endregion
    }
}