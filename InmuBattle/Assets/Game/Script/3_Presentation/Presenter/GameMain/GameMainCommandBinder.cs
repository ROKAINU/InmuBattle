#nullable enable
using UnityEngine.Events;
using Game.Domain;
using Game.Infrastructure;
using Game.Presentation.View;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Presentation
{
    public class GameMainCommandBinder
    {
        private readonly AsyncCommandQueue<GameCommand> _commandQueue;
        private readonly IStore<GameMainState> _gameMainStore;
        private readonly GameMainUIInstance _uiInstance;
        private readonly DebugSettingsSO _settings;
        private readonly LoggerBase _logger;

        private bool _isBound;
        private UnityAction? _onPauseClicked;
        private UnityAction? _onResumeClicked;
        private UnityAction? _onEndTurnClicked;

        internal GameMainCommandBinder(
            AsyncCommandQueue<GameCommand> queue,
            IStore<GameMainState> gameMainStore,
            GameMainUIInstance uiInstance,
            DebugSettingsSO settings,
            LoggerBase logger)
        {
            _settings = settings;
            _commandQueue = queue;
            _gameMainStore = gameMainStore;
            _uiInstance = uiInstance;
            _logger = logger;
        }

        public void Bind()
        {
            if (_isBound)
            {
                _logger.LogWarning("[GameMainCommandBinder] Bind() called more than once. Ignoring.");
                return;
            }
            _isBound = true;

            _onPauseClicked = () => _commandQueue.Enqueue(new GameCommand.PauseCommand());
            _onResumeClicked = () => _commandQueue.Enqueue(new GameCommand.ResumeCommand());
            _onEndTurnClicked = () => _commandQueue.Enqueue(
                new GameCommand.EndTurnCommand(_settings.ViewerOf(_gameMainStore.CurrentState)));

            if (_uiInstance.PauseButton != null)
                _uiInstance.PauseButton.onClick.AddListener(_onPauseClicked);
            if (_uiInstance.ResumeButton != null)
                _uiInstance.ResumeButton.onClick.AddListener(_onResumeClicked);
            if (_uiInstance.EndTurnButton != null)
                _uiInstance.EndTurnButton.onClick.AddListener(_onEndTurnClicked);
            if (_uiInstance.HandView != null)
                _uiInstance.HandView.CardClicked += OnCardClicked;
        }

        public void Unbind()
        {
            if (!_isBound) return;
            _isBound = false;

            if (_uiInstance.PauseButton != null && _onPauseClicked != null)
                _uiInstance.PauseButton.onClick.RemoveListener(_onPauseClicked);
            if (_uiInstance.ResumeButton != null && _onResumeClicked != null)
                _uiInstance.ResumeButton.onClick.RemoveListener(_onResumeClicked);
            if (_uiInstance.EndTurnButton != null && _onEndTurnClicked != null)
                _uiInstance.EndTurnButton.onClick.RemoveListener(_onEndTurnClicked);
            if (_uiInstance.HandView != null)
                _uiInstance.HandView.CardClicked -= OnCardClicked;

            _onPauseClicked = null;
            _onResumeClicked = null;
            _onEndTurnClicked = null;
        }

        private void OnCardClicked(int handIndex)
        {
            var state = _gameMainStore.CurrentState;
            var owner = _settings.ViewerOf(state);
            var hand = owner == TurnOwner.Player ? state.Player.Hand : state.Enemy.Hand;

            if (handIndex < 0 || handIndex >= hand.Length) return;

            _commandQueue.Enqueue(new GameCommand.PlayCardCommand(
                owner, hand[handIndex].InstanceId));
        }
    }
}