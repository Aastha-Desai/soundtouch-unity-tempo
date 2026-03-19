using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TempoFilter : MonoBehaviour
{
    [Range(0.5f, 2.0f)]
    public float tempo = 1.0f;

    private SoundTouchProcessor _st;
    private int _sampleRate;
    private int _channels;

    private float[] _tempReceiveBuffer;
    private Queue<float> _outputQueue = new Queue<float>();

    private float _lastTempo = -1f;
    private bool _bufferPrimed = false;

    void Start()
    {
        _sampleRate = AudioSettings.outputSampleRate;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (_st == null)
        {
            _channels = channels;
            _st = new SoundTouchProcessor(_sampleRate, _channels);
            _tempReceiveBuffer = new float[data.Length * 8];
            _st.SetTempo(tempo);
            _lastTempo = tempo;
        }

        if (!Mathf.Approximately(_lastTempo, tempo))
        {
            _st.SetTempo(tempo);
            _lastTempo = tempo;
        }

        int frames = data.Length / channels;

        // Feed Unity audio into SoundTouch
        _st.Put(data, frames);

        // Pull out all available processed audio
        while (_st.NumSamples() > 0)
        {
            int availableFrames = _st.NumSamples();
            int maxFrames = Mathf.Min(availableFrames, _tempReceiveBuffer.Length / channels);

            int gotFrames = _st.Receive(_tempReceiveBuffer, maxFrames);
            if (gotFrames <= 0) break;

            int gotSamples = gotFrames * channels;
            for (int i = 0; i < gotSamples; i++)
            {
                _outputQueue.Enqueue(_tempReceiveBuffer[i]);
            }
        }

        // Wait until enough processed audio is ready before starting playback
        if (!_bufferPrimed)
        {
            if (_outputQueue.Count < data.Length * 3)
            {
                for (int i = 0; i < data.Length; i++)
                    data[i] = 0f;
                return;
            }

            _bufferPrimed = true;
        }

        // Output processed audio only
        for (int i = 0; i < data.Length; i++)
        {
            if (_outputQueue.Count > 0)
                data[i] = _outputQueue.Dequeue();
            else
                data[i] = 0f;
        }
    }

    void OnDestroy()
    {
        _st?.Dispose();
        _st = null;
    }
}