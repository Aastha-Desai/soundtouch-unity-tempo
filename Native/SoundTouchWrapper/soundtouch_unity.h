#pragma once

#ifdef _WIN32
  #define ST_API __declspec(dllexport)
#else
  #define ST_API __attribute__((visibility("default")))
#endif

#ifdef __cplusplus
extern "C" {
#endif

typedef void* ST_Handle;

// Create/Destroy
ST_API ST_Handle ST_Create(int sampleRate, int channels);
ST_API void      ST_Destroy(ST_Handle h);

// Controls
ST_API void      ST_SetTempo(ST_Handle h, float tempo);
ST_API void      ST_Clear(ST_Handle h);

// Streaming I/O
ST_API void      ST_PutSamples(ST_Handle h, const float* inSamples, int numFrames);
ST_API int       ST_ReceiveSamples(ST_Handle h, float* outSamples, int maxFrames);
ST_API int       ST_NumSamples(ST_Handle h);

#ifdef __cplusplus
}
#endif