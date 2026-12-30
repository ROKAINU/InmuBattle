#nullable enable
using System;
using UnityEngine;
using Game.Kernel;

namespace Game.Kernel.Utils.Unity
{
    /// <summary>
    /// Kernel座標体系と Unity座標体系の相互変換ユーティリティ。
    /// 
    /// 注意:
    /// - Matrix4x4 は Kernel 独自実装のため、Unity の Matrix4x4 とは異なります。
    /// - Matrix 変換は Unity API 経由（UnityEngine.Matrix4x4）で行うことを推奨。
    /// </summary>
    public static class CoordinateConverter
    {
        #region Float2 / Float3 Conversions

        /// <summary>
        /// Kernel Float2 → Unity Vector2
        /// </summary>
        public static Vector2 ToUnity(Float2 v) => new(v.x, v.y);

        /// <summary>
        /// Unity Vector2 → Kernel Float2
        /// </summary>
        public static Float2 FromUnity(Vector2 v) => new(v.x, v.y);

        /// <summary>
        /// Kernel Float3 → Unity Vector3
        /// </summary>
        public static Vector3 ToUnity(Float3 v) => new(v.x, v.y, v.z);

        /// <summary>
        /// Unity Vector3 → Kernel Float3
        /// </summary>
        public static Float3 FromUnity(Vector3 v) => new(v.x, v.y, v.z);

        #endregion

        #region Int2 / Int3 Conversions

        /// <summary>
        /// Kernel Int2 → Unity Vector2Int
        /// </summary>
        public static Vector2Int ToUnity(Int2 v) => new(v.x, v.y);

        /// <summary>
        /// Unity Vector2Int → Kernel Int2
        /// </summary>
        public static Int2 FromUnity(Vector2Int v) => new(v.x, v.y);

        /// <summary>
        /// Kernel Int3 → Unity Vector3Int
        /// </summary>
        public static Vector3Int ToUnity(Int3 v) => new(v.x, v.y, v.z);

        /// <summary>
        /// Unity Vector3Int → Kernel Int3
        /// </summary>
        public static Int3 FromUnity(Vector3Int v) => new(v.x, v.y, v.z);

        #endregion

        #region UnityEngine.Matrix4x4 Helpers
        
        /// <summary>
        /// Unity Transform: T * R * S
        /// Kernel Kernel.Matrix4x4 の TRS を使いたい場合は、
        /// 別途変換メソッドを用意してください。
        /// </summary>
        public static UnityEngine.Matrix4x4 TRS(Vector3 t, UnityEngine.Quaternion r, Vector3 s)
            => UnityEngine.Matrix4x4.TRS(t, r, s);

        /// <summary>
        /// X軸周りの回転（Unity Quaternion ベース）
        /// </summary>
        public static UnityEngine.Matrix4x4 RotationX(float rad)
            => UnityEngine.Matrix4x4.Rotate(
                UnityEngine.Quaternion.Euler(rad * Mathf.Rad2Deg, 0, 0));

        /// <summary>
        /// Y軸周りの回転（Unity Quaternion ベース）
        /// </summary>
        public static UnityEngine.Matrix4x4 RotationY(float rad)
            => UnityEngine.Matrix4x4.Rotate(
                UnityEngine.Quaternion.Euler(0, rad * Mathf.Rad2Deg, 0));

        /// <summary>
        /// Z軸周りの回転（Unity Quaternion ベース）
        /// </summary>
        public static UnityEngine.Matrix4x4 RotationZ(float rad)
            => UnityEngine.Matrix4x4.Rotate(
                UnityEngine.Quaternion.Euler(0, 0, rad * Mathf.Rad2Deg));

        /// <summary>
        /// 透視投影行列（Unity ベース）
        /// </summary>
        public static UnityEngine.Matrix4x4 Perspective(float fovRad, float aspect, float near, float far)
            => UnityEngine.Matrix4x4.Perspective(
                fovRad * Mathf.Rad2Deg,
                aspect,
                near,
                far);

        /// <summary>
        /// 正投影行列（Unity ベース）
        /// </summary>
        public static UnityEngine.Matrix4x4 Orthographic(float l, float r, float b, float t, float n, float f)
            => UnityEngine.Matrix4x4.Ortho(l, r, b, t, n, f);

        #endregion

        #region Quaternion Conversions

        /// <summary>
        /// Kernel Quaternion → Unity Quaternion
        /// </summary>
        public static UnityEngine.Quaternion ToUnity(Game.Kernel.Quaternion q) =>
            new(q.x, q.y, q.z, q.w);

        /// <summary>
        /// Unity Quaternion → Kernel Quaternion
        /// </summary>
        public static Game.Kernel.Quaternion FromUnity(UnityEngine.Quaternion q) =>
            new(q.x, q.y, q.z, q.w);

        #endregion

        #region Dir2D / Dir3D Conversions

        /// <summary>
        /// Kernel Dir2D → Unity Vector2
        /// Dir2D は常に正規化されているため、そのまま変換可能。
        /// </summary>
        public static Vector2 ToUnity(Dir2D d) => ToUnity((Float2)d);

        /// <summary>
        /// Unity Vector2 → Kernel Dir2D
        /// 自動的に正規化される。
        /// </summary>
        public static Dir2D FromUnityAsDir2D(Vector2 v)
        {
            Float2 f = FromUnity(v);
            return Dir2D.TryCreate(f)
                .Match(
                    some: dir => dir,
                    none: ()  => throw new InvalidOperationException(
                        "Failed to create direction from Unity vector.")
                );
        }

        /// <summary>
        /// Kernel Dir3D → Unity Vector3
        /// Dir3D は常に正規化されているため、そのまま変換可能。
        /// </summary>
        public static Vector3 ToUnity(Dir3D d) => ToUnity((Float3)d);

        /// <summary>
        /// Unity Vector3 → Kernel Dir3D
        /// 自動的に正規化される。
        /// </summary>
        public static Dir3D FromUnityAsDir3D(Vector3 v)
        {
            Float3 f = FromUnity(v);
            return Dir3D.TryCreate(f)
                .Match(
                    some: dir => dir,
                    none: ()  => throw new InvalidOperationException(
                        "Failed to create direction from Unity vector.")
                );
        }

        #endregion

        #region Pos2D / Pos3D Conversions

        /// <summary>
        /// Kernel Pos2D → Unity Vector2
        /// </summary>
        public static Vector2 ToUnity(Pos2D p) => ToUnity((Float2)p);

        /// <summary>
        /// Unity Vector2 → Kernel Pos2D
        /// </summary>
        public static Pos2D FromUnityAsPos2D(Vector2 v) => new(FromUnity(v));

        /// <summary>
        /// Kernel Pos3D → Unity Vector3
        /// </summary>
        public static Vector3 ToUnity(Pos3D p) => ToUnity((Float3)p);

        /// <summary>
        /// Unity Vector3 → Kernel Pos3D
        /// </summary>
        public static Pos3D FromUnityAsPos3D(Vector3 v) => new(FromUnity(v));

        #endregion

        #region Rot2D / Rot3D Conversions

        /// <summary>
        /// Kernel Rot2D → Unity Quaternion（Z軸周りの回転として表現）
        /// </summary>
        public static UnityEngine.Quaternion ToUnity(Rot2D r) =>
            UnityEngine.Quaternion.AngleAxis(r.Degrees, Vector3.forward);

        /// <summary>
        /// Unity Quaternion → Kernel Rot2D（Z軸周りの回転のみ抽出）
        /// </summary>
        public static Rot2D FromUnityAsRot2D(UnityEngine.Quaternion q)
        {
            Game.Kernel.Quaternion kq = FromUnity(q);
            Float3 euler = kq.ToEuler();
            return Rot2D.FromDegrees(euler.z);
        }

        /// <summary>
        /// Kernel Rot3D → Unity Quaternion
        /// </summary>
        public static UnityEngine.Quaternion ToUnity(Rot3D r) =>
            ToUnity((Game.Kernel.Quaternion)r);

        /// <summary>
        /// Unity Quaternion → Kernel Rot3D
        /// </summary>
        public static Rot3D FromUnityAsRot3D(UnityEngine.Quaternion q) =>
            new(FromUnity(q));

        #endregion

        #region Vel2D / Vel3D Conversions

        /// <summary>
        /// Kernel Vel2D → Unity Vector2
        /// 速度はゲーム固有の型であり、Unityは扱わないため、
        /// 基本的にFloat型として変換する。
        /// </summary>
        public static Vector2 ToUnity(Vel2D v) => ToUnity((Float2)v);

        /// <summary>
        /// Unity Vector2 → Kernel Vel2D
        /// </summary>
        public static Vel2D FromUnityAsVel2D(Vector2 v) => new(FromUnity(v));

        /// <summary>
        /// Kernel Vel3D → Unity Vector3
        /// </summary>
        public static Vector3 ToUnity(Vel3D v) => ToUnity((Float3)v);

        /// <summary>
        /// Unity Vector3 → Kernel Vel3D
        /// </summary>
        public static Vel3D FromUnityAsVel3D(Vector3 v) => new(FromUnity(v));

        #endregion
    }
}