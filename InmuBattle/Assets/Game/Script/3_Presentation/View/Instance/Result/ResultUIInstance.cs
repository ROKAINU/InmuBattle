using UnityEngine;
using TMPro;

namespace Game.Presentation.View
{
    [System.Serializable]
    public class ResultUIInstance
    // UIのインスタンスを管理する
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        public TextMeshProUGUI ScoreText => scoreText;
        [SerializeField] private TextMeshProUGUI highScoreText;
        public TextMeshProUGUI HighScoreText => highScoreText;
    }
}