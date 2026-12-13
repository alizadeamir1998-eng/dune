LOCAL_PATH := $(call my-dir)
ROOT_PATH := $(LOCAL_PATH)/../../../../..
SDL_PATH := $(ROOT_PATH)/external/SDL
NDK_MODULE_PATH := $(SDL_PATH)

include $(SDL_PATH)/Android.mk

LOCAL_PATH := $(call my-dir)
include $(CLEAR_VARS)
LOCAL_MODULE := main
LOCAL_SRC_FILES := ../../../../build/dune.c
LOCAL_SRC_FILES += ../../../../external/ReArrakis/genesis_recompiler/audio_ymfm.cpp
LOCAL_SRC_FILES += $(wildcard $(ROOT_PATH)/external/ReArrakis/genesis_recompiler/ymfm/*.cpp)
LOCAL_C_INCLUDES := $(SDL_PATH)/include
LOCAL_C_INCLUDES += $(ROOT_PATH)/external/ReArrakis/genesis_recompiler
LOCAL_C_INCLUDES += $(ROOT_PATH)/external/ReArrakis/genesis_recompiler/ymfm
LOCAL_CFLAGS += -DGENESIS_SDL2 -DGENESIS_AUDIO -DGENESIS_DUNE_MOUSE
LOCAL_CPPFLAGS += -std=c++17
LOCAL_SHARED_LIBRARIES := SDL2
LOCAL_LDLIBS := -lGLESv2 -lOpenSLES -llog -landroid
include $(BUILD_SHARED_LIBRARY)
