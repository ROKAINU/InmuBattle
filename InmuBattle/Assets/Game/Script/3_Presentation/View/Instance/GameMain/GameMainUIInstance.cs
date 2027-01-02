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
        [SerializeField] private DiscardListView discardListView = null!;
        [SerializeField] private ExhaustListView exhaustListView = null!;

        [Header("全体")]
        [SerializeField] private TMP_Text turnText = null!;
        [SerializeField] private TMP_Text currentPlayerText = null!;
        [SerializeField] private TMP_Text resultText = null!;

        [Header("自分（手番側）")]
        [SerializeField] private TMP_Text selfHealthText = null!;
        [SerializeField] private TMP_Text selfMaxHealthText = null!;
        [SerializeField] private TMP_Text selfEnergyText = null!;
        [SerializeField] private TMP_Text nextEnergyText = null!;
        [SerializeField] private TMP_Text incomingAttackText = null!;
        [SerializeField] private TMP_Text selfBlockText = null!;

        [Header("相手")]
        [SerializeField] private TMP_Text enemyHealthText = null!;
        [SerializeField] private TMP_Text enemyMaxHealthText = null!;
        [SerializeField] private TMP_Text enemyEnergyText = null!;
        [SerializeField] private TMP_Text outgoingAttackText = null!;
        [Header("ステータス")]
        [SerializeField] private TMP_Text selfStatusText = null!;
        [SerializeField] private TMP_Text enemyStatusText = null!;
        [Header("HPバー")]
        [SerializeField] private Image selfHealthFill = null!;
        [SerializeField] private Image enemyHealthFill = null!;
        [Header("エナジー")]
        [SerializeField] private EnergyOrbView selfEnergyOrbView = null!;
        [SerializeField] private EnergyOrbView enemyEnergyOrbView = null!;
        [SerializeField] private TMP_Text selfBaseEnergyText = null!;
        [SerializeField] private TMP_Text enemyBaseEnergyText = null!;

        public Button PauseButton => pauseButton;
        public Button ResumeButton => resumeButton;
        public GameObject PauseWindow => pauseWindow;
        public Button EndTurnButton => endTurnButton;
        public HandView HandView => handView;
        public OpponentHandView OpponentHandView => opponentHandView;
        public DeckListView DeckListView => deckListView;
        public DiscardListView DiscardListView => discardListView;
        public ExhaustListView ExhaustListView => exhaustListView;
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
        public Image SelfHealthFill => selfHealthFill;
        public Image EnemyHealthFill => enemyHealthFill;
        public TMP_Text SelfMaxHealthText => selfMaxHealthText;
        public TMP_Text EnemyMaxHealthText => enemyMaxHealthText;
        public EnergyOrbView SelfEnergyOrbView => selfEnergyOrbView;
        public EnergyOrbView EnemyEnergyOrbView => enemyEnergyOrbView;
        public TMP_Text SelfBaseEnergyText => selfBaseEnergyText;
        public TMP_Text EnemyBaseEnergyText => enemyBaseEnergyText;
    }
}