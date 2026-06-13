namespace CloudPBX.IvrEngine.Services;

public interface ITtsService
{
    Task<string> SynthesizeAsync(string text, string voice, CancellationToken ct = default);
    IEnumerable<string> GetAvailableVoices();
}

public class TtsService : ITtsService
{
    private readonly string _outputPath;

    public TtsService(string outputPath = "/var/tts")
    {
        _outputPath = outputPath;
        Directory.CreateDirectory(_outputPath);
    }

    public async Task<string> SynthesizeAsync(string text, string voice, CancellationToken ct = default)
    {
        // In production: integrate with Azure Cognitive Services, Google TTS, or AWS Polly
        // For now, generate a placeholder audio file path
        var hash = text.GetHashCode().ToString("X8");
        var fileName = $"tts_{voice}_{hash}.wav";
        var filePath = Path.Combine(_outputPath, fileName);

        if (!File.Exists(filePath))
        {
            // Placeholder: write empty WAV header
            await File.WriteAllBytesAsync(filePath, GenerateEmptyWav(), ct);
        }

        return filePath;
    }

    public IEnumerable<string> GetAvailableVoices()
        => new[] { "tr-TR-EmelNeural", "tr-TR-AhmetNeural", "en-US-JennyNeural", "en-US-GuyNeural" };

    private static byte[] GenerateEmptyWav()
    {
        // Minimal valid WAV file (44-byte header, no audio data)
        var header = new byte[44];
        // RIFF header
        header[0] = 0x52; header[1] = 0x49; header[2] = 0x46; header[3] = 0x46; // "RIFF"
        header[4] = 0x24; header[5] = 0x00; header[6] = 0x00; header[7] = 0x00; // ChunkSize
        header[8] = 0x57; header[9] = 0x41; header[10] = 0x56; header[11] = 0x45; // "WAVE"
        header[12] = 0x66; header[13] = 0x6D; header[14] = 0x74; header[15] = 0x20; // "fmt "
        header[16] = 0x10; // Subchunk1Size = 16
        header[20] = 0x01; // AudioFormat = PCM
        header[22] = 0x01; // NumChannels = 1
        header[24] = 0x40; header[25] = 0x1F; // SampleRate = 8000
        header[28] = 0x80; header[29] = 0x3E; // ByteRate = 16000
        header[32] = 0x02; // BlockAlign = 2
        header[34] = 0x10; // BitsPerSample = 16
        header[36] = 0x64; header[37] = 0x61; header[38] = 0x74; header[39] = 0x61; // "data"
        return header;
    }
}
