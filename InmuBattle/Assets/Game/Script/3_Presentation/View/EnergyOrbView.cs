#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation.View
{
    /// <summary>エナジーの数だけオーブを横に並べて動かす</summary>
    public sealed class EnergyOrbView : MonoBehaviour
    {
        [SerializeField] private Image orbPrefab = null!;
        [SerializeField] private Vector2 startPosition = Vector2.zero;
        [SerializeField] private float spacing = 50f;

        [Header("行動中")]
        [SerializeField] private float activeHeight = 8f;
        [SerializeField] private float activeSpeed = 4f;
        [SerializeField] private float blinkSpeed = 5f;
        [SerializeField] private float minAlpha = 0.4f;

        [Header("待機中")]
        [SerializeField] private float idleHeight = 2f;
        [SerializeField] private float idleSpeed = 1.5f;

        private readonly List<Image> _orbs = new List<Image>();
        private bool _isActive;

        public void Show(int count, bool isActive)
        {
            _isActive = isActive;

            // 足りない分だけ生成する。後から作ったものほど後ろに描く
            while (_orbs.Count < count)
            {
                var orb = Instantiate(orbPrefab, transform);
                orb.transform.SetAsFirstSibling();
                _orbs.Add(orb);
            }

            for (var i = 0; i < _orbs.Count; i++)
                _orbs[i].gameObject.SetActive(i < count);

            Animate();
        }

        private void Update() => Animate();

        private void Animate()
        {
            var height = _isActive ? activeHeight : idleHeight;
            var speed = _isActive ? activeSpeed : idleSpeed;

            for (var i = 0; i < _orbs.Count; i++)
            {
                var y = Mathf.Sin(Time.time * speed + i * 0.6f) * height;
                _orbs[i].rectTransform.anchoredPosition =
                    startPosition + new Vector2(spacing * i, y);

                var color = _orbs[i].color;
                color.a = _isActive
                    ? Mathf.Lerp(minAlpha, 1f,
                        (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.5f)
                    : 1f;
                _orbs[i].color = color;
            }
        }
    }
}