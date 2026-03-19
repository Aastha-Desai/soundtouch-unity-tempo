using System;
using UnityEngine;

public sealed class SoundTouchProcessor : IDisposable
{
    private IntPtr _h;
    private readonly int _channels;

    public float Tempo { get; private set; } = 1f;

    public SoundTouchProcessor(int sampleRate, int channels)
    {
        _channels = channels;
        _h = SoundTouchNative.ST_Create(sampleRate, channels);
        if (_h == IntPtr.Zero) throw new Exception("ST_Create failed");
        SetTempo(1f);
    }

    public void SetTempo(float tempo)
    {
        Tempo = Mathf.Clamp(tempo, 0.5f, 2.0f);
        SoundTouchNative.ST_SetTempo(_h, Tempo);
    }

    public void Clear() => SoundTouchNative.ST_Clear(_h);

    // data is interleaved float samples (Unity provides this)
    public void Put(float[] data, int frames)
    {
        SoundTouchNative.ST_PutSamples(_h, data, frames);
    }

    // returns frames received
    public int Receive(float[] outData, int maxFrames)
    {
        return SoundTouchNative.ST_ReceiveSamples(_h, outData, maxFrames);
    }
    
    public int NumSamples()
    {
        return SoundTouchNative.ST_NumSamples(_h);
    }

    public void Dispose()
    {
        if (_h != IntPtr.Zero)
        {
            SoundTouchNative.ST_Destroy(_h);
            _h = IntPtr.Zero;
        }
    }
}