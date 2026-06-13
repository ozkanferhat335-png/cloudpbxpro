using CloudPBX.AiModule.Services;
using CloudPBX.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudPBX.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class AiController : ControllerBase
{
    private readonly AiService _aiService;

    public AiController(AiService aiService) => _aiService = aiService;

    [HttpPost("transcribe")]
    public async Task<ActionResult<TranscriptionResult>> Transcribe([FromBody] TranscriptionRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _aiService.TranscribeAsync(request, ct);
            return Ok(result);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("summarize")]
    public async Task<ActionResult<SummarizationResult>> Summarize([FromBody] SummarizationRequest request, CancellationToken ct)
        => Ok(await _aiService.SummarizeAsync(request, ct));

    [HttpPost("sentiment")]
    public async Task<ActionResult<SentimentAnalysisResult>> AnalyzeSentiment([FromBody] SentimentAnalysisRequest request, CancellationToken ct)
        => Ok(await _aiService.AnalyzeSentimentAsync(request, ct));

    [HttpPost("voice-bot")]
    public async Task<ActionResult<VoiceBotResponse>> VoiceBot([FromBody] VoiceBotRequest request, CancellationToken ct)
        => Ok(await _aiService.ProcessVoiceBotAsync(request, ct));

    [HttpPost("agent-assist")]
    public async Task<ActionResult<string>> AgentAssist([FromBody] AgentAssistRequest request, CancellationToken ct)
    {
        var suggestion = await _aiService.GetAgentAssistAsync(request.CallId, request.Transcript, ct);
        return Ok(new { suggestion });
    }
}

public record AgentAssistRequest(string CallId, string Transcript);
