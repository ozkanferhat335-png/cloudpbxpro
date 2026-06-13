using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.IvrEngine.Services;

public class IvrProcessor
{
    private readonly IUnitOfWork _uow;
    private readonly ITtsService _tts;
    private readonly ILogger<IvrProcessor> _logger;

    public IvrProcessor(IUnitOfWork uow, ITtsService tts, ILogger<IvrProcessor> logger)
    {
        _uow = uow;
        _tts = tts;
        _logger = logger;
    }

    public async Task<IvrStepResult> ProcessAsync(Guid menuId, string? digit, string callId, CancellationToken ct = default)
    {
        var menu = await _uow.IvrMenus.GetWithOptionsAsync(menuId, ct);
        if (menu is null)
            return new IvrStepResult(IvrAction.Hangup, null, null, "IVR menu not found");

        // If no digit pressed yet, play welcome message
        if (string.IsNullOrEmpty(digit))
        {
            string? audioPath = menu.WelcomeAudioPath;
            if (menu.UseTts && !string.IsNullOrEmpty(menu.WelcomeText))
            {
                audioPath = await _tts.SynthesizeAsync(menu.WelcomeText, menu.TtsVoice ?? "default", ct);
            }
            return new IvrStepResult(IvrAction.PlayAndWait, audioPath, null, null);
        }

        // Find matching option
        var option = menu.Options.FirstOrDefault(o => o.Digit == digit);
        if (option is null)
        {
            _logger.LogWarning("IVR {MenuId}: invalid digit '{Digit}' for call {CallId}", menuId, digit, callId);
            return new IvrStepResult(IvrAction.PlayInvalid, menu.InvalidDestination, null, "Invalid option");
        }

        _logger.LogInformation("IVR {MenuId}: digit '{Digit}' -> {DestType}:{DestId}",
            menuId, digit, option.DestinationType, option.DestinationId);

        return option.DestinationType switch
        {
            IvrDestinationType.Extension =>
                new IvrStepResult(IvrAction.Transfer, option.DestinationNumber, option.DestinationId, null),
            IvrDestinationType.IvrMenu =>
                new IvrStepResult(IvrAction.SubMenu, null, option.DestinationId, null),
            IvrDestinationType.Queue =>
                new IvrStepResult(IvrAction.Queue, null, option.DestinationId, null),
            IvrDestinationType.RingGroup =>
                new IvrStepResult(IvrAction.RingGroup, null, option.DestinationId, null),
            IvrDestinationType.Voicemail =>
                new IvrStepResult(IvrAction.Voicemail, null, option.DestinationId, null),
            IvrDestinationType.ExternalNumber =>
                new IvrStepResult(IvrAction.Transfer, option.DestinationNumber, null, null),
            IvrDestinationType.Hangup =>
                new IvrStepResult(IvrAction.Hangup, null, null, null),
            _ =>
                new IvrStepResult(IvrAction.Hangup, null, null, "Unknown destination")
        };
    }
}

public record IvrStepResult(
    IvrAction Action,
    string? TargetNumber,
    string? TargetId,
    string? Message
);

public enum IvrAction
{
    PlayAndWait,
    PlayInvalid,
    Transfer,
    SubMenu,
    Queue,
    RingGroup,
    Voicemail,
    Hangup
}
