using System;
using System.Runtime.InteropServices;

internal static class SoundTouchNative
{
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
    private const string LIB = "libSoundTouchUnity";
#else
    private const string LIB = "SoundTouchUnity";
#endif

    [DllImport(LIB)]
    internal static extern IntPtr ST_Create(int sampleRate, int channels);

    [DllImport(LIB)]
    internal static extern void ST_Destroy(IntPtr h);

    [DllImport(LIB)]
    internal static extern void ST_SetTempo(IntPtr h, float tempo);

    [DllImport(LIB)]
    internal static extern void ST_Clear(IntPtr h);

    [DllImport(LIB)]
    internal static extern void ST_PutSamples(IntPtr h, float[] inSamples, int numFrames);

    [DllImport(LIB)]
    internal static extern int ST_ReceiveSamples(IntPtr h, float[] outSamples, int maxFrames);

    [DllImport(LIB)]
    internal static extern int ST_NumSamples(IntPtr h);
}