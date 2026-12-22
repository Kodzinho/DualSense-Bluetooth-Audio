internal static class SurroundDownmix
{
    private const int Channels = 8;
    private const float SurroundGain = 0.70710678f;
    private const float BassGain = 0.5f;

    // Windows 7.1 PCM order: FL, FR, FC, LFE, BL, BR, SL, SR.
    // Mix in place so the loopback callback still writes only stereo to the ring.
    public static ReadOnlySpan<float> ToStereoInPlace(Span<float> samples)
    {
        int frames = samples.Length / Channels;
        for (int frame = 0; frame < frames; frame++)
        {
            int input = frame * Channels;
            float centerAndBass = samples[input + 2] * SurroundGain + samples[input + 3] * BassGain;
            float left = samples[input] + centerAndBass
                + (samples[input + 4] + samples[input + 6]) * SurroundGain;
            float right = samples[input + 1] + centerAndBass
                + (samples[input + 5] + samples[input + 7]) * SurroundGain;

            // Preserve front-only stereo levels, reducing both channels together
            // only if the combined surround signal would otherwise clip.
            float peak = Math.Max(1f, Math.Max(Math.Abs(left), Math.Abs(right)));
            samples[frame * 2] = left / peak;
            samples[frame * 2 + 1] = right / peak;
        }

        return samples[..(frames * 2)];
    }
}
