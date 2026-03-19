cmake_minimum_required(VERSION 3.15)
project(SoundTouchUnity)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_POSITION_INDEPENDENT_CODE ON)

add_library(SoundTouchUnity SHARED
  soundtouch_unity.cpp
)

target_include_directories(SoundTouchUnity PRIVATE
  ${CMAKE_CURRENT_SOURCE_DIR}
  ${CMAKE_CURRENT_SOURCE_DIR}/../soundtouch/include
  ${CMAKE_CURRENT_SOURCE_DIR}/../soundtouch/source/SoundTouch
)

file(GLOB ST_SRC
  "${CMAKE_CURRENT_SOURCE_DIR}/../soundtouch/source/SoundTouch/*.cpp"
)

target_sources(SoundTouchUnity PRIVATE ${ST_SRC})
