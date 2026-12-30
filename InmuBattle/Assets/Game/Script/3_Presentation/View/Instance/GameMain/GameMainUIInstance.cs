using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation.View
{
    [System.Serializable]
    public sealed class GameMainUIInstance
    //UIのインスタンスを管理する
    {
        [SerializeField] private Button pauseButton = null!;
        public Button PauseButton => pauseButton;
        [SerializeField] private Button resumeButton = null!;
        public Button ResumeButton => resumeButton;
        [SerializeField] private GameObject pauseWindow = null!;
        public GameObject PauseWindow => pauseWindow;
    }
}
