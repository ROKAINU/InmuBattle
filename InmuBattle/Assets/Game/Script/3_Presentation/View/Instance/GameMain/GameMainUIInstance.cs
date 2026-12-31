using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation.View
{
    /// <summary>UIの参照を管理する。インスペクターで割り当てる</summary>
    [System.Serializable]
    public sealed class GameMainUIInstance
    {
        [Header("ポーズ")]
        [SerializeField] private Button pauseButton = null!;
        [SerializeField] private Button resumeButton = null!;
        [SerializeField] private GameObject pauseWindow = null!;

        [Header("操作")]
        [SerializeField] private Button endTurnButton = null!;

        [SerializeField] private HandView handView = null!;
        [SerializeField] private OpponentHandView opponentHandView = null!;

        [SerializeField] private DeckListView deckListView = null!;

        [Header("全体")]
        [SerializeField] private TMP_Text turnText = null!;
        [SerializeField] private TMP_Text currentPlayerText = null!;
        [SerializeField] private TMP_Text resultText = null!;

        [Header("自分（手番側）")]
        [SerializeField] private TMP_Text selfHealthText = null!;
        [SerializeField] private TMP_Text selfEnergyText = null!;
        [SerializeField] private TMP_Text nextEnergyText = null!;
        [SerializeField] private TMP_Text incomingAttackText = null!;
        [SerializeField] private TMP_Text selfBlockText = null!;

        [Header("相手")]
        [SerializeField] private TMP_Text enemyHealthText = null!;
        [SerializeField] private TMP_Text enemyEnergyText = null!;
        [SerializeField] private TMP_Text outgoingAttackText = null!;
        [Header("ステータス")]
        [SerializeField] private TMP_Text selfStatusText = null!;
        [SerializeField] private TMP_Text enemyStatusText = null!;

        public Button PauseButton => pauseButton;
        public Button ResumeButton => resumeButton;
        public GameObject PauseWindow => pauseWindow;
        public Button EndTurnButton => endTurnButton;
        public HandView HandView => handView;
        public OpponentHandView OpponentHandView => opponentHandView;
        public DeckListView DeckListView => deckListView;
        public TMP_Text TurnText => turnText;
        public TMP_Text CurrentPlayerText => currentPlayerText;
        public TMP_Text ResultText => resultText;
        public TMP_Text SelfHealthText => selfHealthText;
        public TMP_Text SelfEnergyText => selfEnergyText;
        public TMP_Text NextEnergyText => nextEnergyText;
        public TMP_Text IncomingAttackText => incomingAttackText;
        public TMP_Text SelfBlockText => selfBlockText;
        public TMP_Text EnemyHealthText => enemyHealthText;
        public TMP_Text EnemyEnergyText => enemyEnergyText;
        public TMP_Text OutgoingAttackText => outgoingAttackText;
        public TMP_Text SelfStatusText => selfStatusText;
        public TMP_Text EnemyStatusText => enemyStatusText;
    }
}