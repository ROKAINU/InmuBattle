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
        [SerializeField] private TMP_Text timeText = null!;
        
        [Header("勝敗表示")]
        [SerializeField] private Image resultImage = null!;
        [SerializeField] private Sprite winSprite = null!;
        [SerializeField] private Sprite loseSprite = null!;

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
        [Header("キャラ")]
        [SerializeField] private Image backgroundImage = null!;
        [SerializeField] private Image selfPortraitImage = null!;
        
        [Header("被攻撃の色（残りダメージ0で変化）")]
        [SerializeField] private Image incomingAttackBackground = null!;
        [SerializeField] private ColorPair incomingAttackTextColor = new ColorPair();
        [SerializeField] private ColorPair selfBlockTextColor = new ColorPair();
        [SerializeField] private ColorPair incomingAttackBackgroundColor = new ColorPair();

        //[SerializeField] private Image enemyPortraitImage = null!;
        [Header("待機画面")]
        [SerializeField] private GameObject waitingPanel = null!;

        [Header("降参")]
        [SerializeField] private Button surrenderButton = null!;
        [SerializeField] private GameObject surrenderWindow = null!;
        [SerializeField] private Button surrenderYesButton = null!;
        [SerializeField] private Button surrenderNoButton = null!;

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
        public TMP_Text TimeText => timeText;
        public Image ResultImage => resultImage;
        public Sprite WinSprite => winSprite;
        public Sprite LoseSprite => loseSprite;        public TMP_Text SelfHealthText => selfHealthText;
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
        public Image BackgroundImage => backgroundImage;
        public Image SelfPortraitImage => selfPortraitImage;
        //public Image EnemyPortraitImage => enemyPortraitImage;
        public GameObject WaitingPanel => waitingPanel;
        public Button SurrenderButton => surrenderButton;
        public GameObject SurrenderWindow => surrenderWindow;
        public Button SurrenderYesButton => surrenderYesButton;
        public Button SurrenderNoButton => surrenderNoButton;
        public Image IncomingAttackBackground => incomingAttackBackground;
        public ColorPair IncomingAttackTextColor => incomingAttackTextColor;
        public ColorPair SelfBlockTextColor => selfBlockTextColor;
        public ColorPair IncomingAttackBackgroundColor => incomingAttackBackgroundColor;
    }

    /// <summary>元の色と変化する色の組</summary>
    [System.Serializable]
    public sealed class ColorPair
    {
        [SerializeField] private Color normal = Color.white;
        [SerializeField] private Color changed = Color.gray;

        public Color Get(bool isChanged) => isChanged ? changed : normal;
        public Color Lerp(float t) => Color.Lerp(normal, changed, t);
    }
}