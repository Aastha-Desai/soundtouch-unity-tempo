#include "soundtouch_unity.h"
#include "SoundTouch.h"

using soundtouch::SoundTouch;

struct ST_State {
    SoundTouch st;
    int channels;
};

ST_Handle ST_Create(int sampleRate, int channels) {
    auto* s = new ST_State();
    s->channels = channels;

    s->st.setSampleRate(sampleRate);
    s->st.setChannels(channels);

    // tempo change without changing pitch (SoundTouch time-stretch mode)
    s->st.setTempo(1.0f);

    return (ST_Handle)s;
}

void ST_Destroy(ST_Handle h) {
    auto* s = (ST_State*)h;
    delete s;
}

void ST_SetTempo(ST_Handle h, float tempo) {
    auto* s = (ST_State*)h;
    s->st.setTempo(tempo);
}

void ST_Clear(ST_Handle h) {
    auto* s = (ST_State*)h;
    s->st.clear();
}

void ST_PutSamples(ST_Handle h, const float* inSamples, int numFrames) {
    auto* s = (ST_State*)h;
    s->st.putSamples(inSamples, (uint)numFrames);
}

int ST_ReceiveSamples(ST_Handle h, float* outSamples, int maxFrames) {
    auto* s = (ST_State*)h;
    return (int)s->st.receiveSamples(outSamples, (uint)maxFrames);
}
int ST_NumSamples(ST_Handle h) {
    auto* s = (ST_State*)h;
    return (int)s->st.numSamples();
}