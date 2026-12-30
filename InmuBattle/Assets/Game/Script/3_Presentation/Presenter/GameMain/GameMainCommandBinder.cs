#nullable enable
using UnityEngine;
using UnityEngine.Events;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application;
using Game.Presentation.View;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Presentation
{
    public class GameMainCommandBinder
    {
        private readonly AsyncCommandQueue<GameCommand> _commandQueue;
        private readonly GameMainUIInstance _uiInstance;

        private readonly LoggerBase _logger;
        
        private bool _isBound;
        private UnityAction? _onPauseClicked;
        private UnityAction? _onResumeClicked;

        internal GameMainCommandBinder(
            AsyncCommandQueue<GameCommand> queue, 
            GameMainUIInstance uiInstance,
            LoggerBase logger)
        {
            _commandQueue = queue;
            _uiInstance = uiInstance;
            _isBound = false;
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

            if (_uiInstance.PauseButton != null)
                _uiInstance.PauseButton.onClick.AddListener(_onPauseClicked);

            if (_uiInstance.ResumeButton != null)
                _uiInstance.ResumeButton.onClick.AddListener(_onResumeClicked);
        }

        public void Unbind()
        {
            if (!_isBound) return;
            _isBound = false;

            if (_uiInstance.PauseButton != null && _onPauseClicked != null)
                _uiInstance.PauseButton.onClick.RemoveListener(_onPauseClicked);

            if (_uiInstance.ResumeButton != null && _onResumeClicked != null)
                _uiInstance.ResumeButton.onClick.RemoveListener(_onResumeClicked);

            _onPauseClicked = null;
            _onResumeClicked = null;
        }
    }
}
