using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Application.Runner
{
    /// <summary>
    /// ShowJson コマンド処理
    /// </summary>
    public sealed class ShowJsonCommandProcessor : IGameCommandProcessor
    {
        private readonly IMasterDataRepository _repository;
        private readonly LoggerBase _logger;

        public ShowJsonCommandProcessor(
            IMasterDataRepository repository,
            LoggerBase logger)
        {
            _repository = repository;
            _logger     = logger;
        }

        public bool CanProcess(GameCommand command)
            => command is GameCommand.ShowJsonCommand;

        public UniTask<CommandResult> ProcessAsync(GameCommand command, CancellationToken token)
        {
            if (command is not GameCommand.ShowJsonCommand showJson)
                return UniTask.FromResult(CommandResult.Fail(
                    "Invalid command.",
                    CommandResultCode.InvalidArgument));

            if (showJson.Id <= 0)
            {
                _logger.LogWarning($"Invalid JSON ID: {showJson.Id}");
                return UniTask.FromResult(CommandResult.Fail(
                    "Invalid JSON ID.",
                    CommandResultCode.InvalidArgument));
            }

            var characters = _repository.Load<CharacterMasterRecord>(
                CharacterMasterRecord.FilePath);
                
            var target = characters.Find(x => x.id == showJson.Id);
            if (target == null)
            {
                _logger.LogWarning($"Character not found. id={showJson.Id}");
                return UniTask.FromResult(CommandResult.Fail(
                    $"Character not found. id={showJson.Id}",
                    CommandResultCode.NotFound));
            }

            _logger.LogInfo(
                $"Character Found : " +
                $"id={target.id}, name={target.name}, " +
                $"level={target.level}, hp={target.hp}, " +
                $"attack={target.attack}, active={target.active}");

            return UniTask.FromResult(CommandResult.Success);
        }
    }
}