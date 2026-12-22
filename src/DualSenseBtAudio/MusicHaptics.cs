internal static class MusicHaptics
{
    // Each 10.667 ms audio packet contains 480 stereo samples at the
    // clock-corrected 45 kHz rate. The motors consume 32 stereo samples
    // in the same interval (3 kHz), encoded as signed 8-bit PCM.
    private const int FramesPerHapticSample = 15;

    public static void WriteBlock(
        ReadOnlySpan<float> audio,
        Span<byte> haptics,
        byte strength = 127)
    {
        int clampedStrength = Math.Clamp((int)strength, 0, 127);
        if (clampedStrength == 0)
        {
            haptics.Clear();
            return;
        }

        for (int output = 0; output < haptics.Length; output += 2)
        {
            int input = output * FramesPerHapticSample;
            float left = 0;
            float right = 0;

            // Average each group before decimation to attenuate high frequencies
            // and keep both motors in phase with their corresponding audio channels.
            for (int frame = 0; frame < FramesPerHapticSample; frame++)
            {
                left += audio[input + frame * 2];
                right += audio[input + frame * 2 + 1];
            }

            haptics[output] = Quantize(left / FramesPerHapticSample, clampedStrength);
            haptics[output + 1] = Quantize(right / FramesPerHapticSample, clampedStrength);
        }
    }

    private static byte Quantize(float sample, int strength)
    {
        if (!float.IsFinite(sample))
        {
            return 0;
        }

        int signed = (int)MathF.Round(Math.Clamp(sample, -1f, 1f) * strength);
        return unchecked((byte)signed);
    }
}
