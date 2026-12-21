#!/usr/bin/env python3
"""Apply the Android touch bridge to the ReArrakis SDL2 frontend."""
from pathlib import Path

source = Path("external/ReArrakis/genesis_recompiler/sdl_frontend.h")
text = source.read_text(encoding="utf-8")

struct_anchor = "    int paused, stopped, fast_forward, no_throttle, error;\n"
struct_insert = struct_anchor + """    int dune_renderer_accelerated;
    SDL_FingerID touch_finger;
    Uint32 touch_down_ticks;
    int touch_active, touch_x, touch_y;
"""
event_anchor = "    while (SDL_PollEvent(&event)) {\n"
event_insert = event_anchor + """        /* Dispatch a normal tap on finger-down for immediate feedback.
           A long press is converted to an order on release. */
        if (event.type==SDL_FINGERDOWN) {
            if (!h->touch_active) {
                int ww=0,wh=0;
                SDL_GetWindowSize(h->window,&ww,&wh);
                h->touch_finger=event.tfinger.fingerId;
                h->touch_down_ticks=SDL_GetTicks();
                h->touch_x=(int)(event.tfinger.x*ww+0.5f);
                h->touch_y=(int)(event.tfinger.y*wh+0.5f);
                h->touch_active=1;
                SDL_Event click={0};
                click.type=SDL_MOUSEBUTTONDOWN;
                click.button.button=SDL_BUTTON_LEFT;
                click.button.x=h->touch_x;click.button.y=h->touch_y;
#ifdef GENESIS_DUNE_MOUSE
                dune_view_event(h,c,&click);
                dune_mouse_event(h,c,&click);
#endif
            }
            continue;
        }
        if (event.type==SDL_FINGERMOTION && h->touch_active &&
            event.tfinger.fingerId==h->touch_finger) {
            int ww=0,wh=0;
            SDL_GetWindowSize(h->window,&ww,&wh);
            h->touch_x=(int)(event.tfinger.x*ww+0.5f);
            h->touch_y=(int)(event.tfinger.y*wh+0.5f);
            SDL_Event motion={0};
            motion.type=SDL_MOUSEMOTION;
            motion.motion.x=h->touch_x;motion.motion.y=h->touch_y;
#ifdef GENESIS_DUNE_MOUSE
            dune_mouse_event(h,c,&motion);
#endif
            continue;
        }
        if (event.type==SDL_FINGERUP && h->touch_active &&
            event.tfinger.fingerId==h->touch_finger) {
            int ww=0,wh=0;
            SDL_GetWindowSize(h->window,&ww,&wh);
            h->touch_x=(int)(event.tfinger.x*ww+0.5f);
            h->touch_y=(int)(event.tfinger.y*wh+0.5f);
            SDL_Event release={0};
            release.type=SDL_MOUSEBUTTONUP;
            release.button.button=SDL_BUTTON_LEFT;
            release.button.x=h->touch_x;release.button.y=h->touch_y;
            if (SDL_GetTicks()-h->touch_down_ticks>=450) {
#ifdef GENESIS_DUNE_MOUSE
                dune_mouse_reset(&h->dune_mouse);
#endif
                SDL_Event cancel={0};
                cancel.type=SDL_MOUSEBUTTONUP;
                cancel.button.button=SDL_BUTTON_LEFT;
                cancel.button.x=h->touch_x;cancel.button.y=h->touch_y;
#ifdef GENESIS_DUNE_MOUSE
                dune_view_event(h,c,&cancel);
                dune_mouse_event(h,c,&cancel);
#endif
                SDL_Event order={0};
                order.type=SDL_MOUSEBUTTONDOWN;
                order.button.button=SDL_BUTTON_RIGHT;
                order.button.x=h->touch_x;order.button.y=h->touch_y;
#ifdef GENESIS_DUNE_MOUSE
                dune_view_event(h,c,&order);
                dune_mouse_event(h,c,&order);
#endif
                order.type=SDL_MOUSEBUTTONUP;
#ifdef GENESIS_DUNE_MOUSE
                dune_view_event(h,c,&order);
                dune_mouse_event(h,c,&order);
#endif
            } else {
#ifdef GENESIS_DUNE_MOUSE
                dune_view_event(h,c,&release);
                dune_mouse_event(h,c,&release);
#endif
            }
            h->touch_active=0;
            continue;
        }
"""
if text.count(struct_anchor) != 1:
    raise SystemExit("Expected SDLHost field anchor exactly once; source may have changed.")
if text.count(event_anchor) != 1:
    raise SystemExit("Expected SDL event-loop anchor exactly once; source may have changed.")
text = text.replace(struct_anchor, struct_insert, 1)
text = text.replace(event_anchor, event_insert, 1)
# SDL can synthesize mouse events from finger input; disable that path so each
# physical tap is handled only once by the explicit gesture bridge.
init_anchor = "    if (SDL_Init(SDL_INIT_VIDEO|SDL_INIT_EVENTS)) return sdl_host_error(h,\"initialization failed\");\n"
init_insert = "    SDL_SetHint(SDL_HINT_TOUCH_MOUSE_EVENTS, \"0\");\n" + init_anchor
if text.count(init_anchor) != 1:
    raise SystemExit("Expected SDL initialization anchor exactly once; source may have changed.")
text = text.replace(init_anchor, init_insert, 1)

# Include the failing bus address and both CPU program counters. The
# window title is otherwise hidden by Android fullscreen mode.
fault_anchor = '        snprintf(title,sizeof title,GENESIS_WINDOW_TITLE " - stopped: %s",c->reason);'
fault_replacement = '        snprintf(title,sizeof title,GENESIS_WINDOW_TITLE " - stopped: %s @ %06" PRIx32 " (68K PC %06" PRIx32 ", Z80 PC %04x)",c->reason,c->fault_address,c->pc,c->z80_cpu.pc);'
if text.count(fault_anchor) != 1:
    raise SystemExit("Expected CPU stop diagnostic anchor exactly once; source may have changed.")
text = text.replace(fault_anchor, fault_replacement, 1)

# Android does not expose the desktop SDL window title. Show the CPU stop
# reason in a native SDL message box so a frozen final frame is diagnosable.
stop_anchor = "    SDL_SetWindowTitle(h->window,title);"
stop_insert = stop_anchor + "\n    SDL_ShowSimpleMessageBox(SDL_MESSAGEBOX_ERROR, \"Dune stopped\", title, h->window);"
if text.count(stop_anchor) != 1:
    raise SystemExit("Expected SDL stop-title anchor exactly once; source may have changed.")
text = text.replace(stop_anchor, stop_insert, 1)

renderer_anchor = '    if (!h->renderer) return sdl_host_error(h,"renderer creation failed");'
renderer_insert = renderer_anchor + """
    SDL_RendererInfo renderer_info={0};
    if (!SDL_GetRendererInfo(h->renderer,&renderer_info)) {
        h->dune_renderer_accelerated=!!(renderer_info.flags & SDL_RENDERER_ACCELERATED);
        fprintf(stderr,"DUNE_RENDERER name=%s flags=0x%x max_texture=%dx%d formats=%u\\n",
            renderer_info.name ? renderer_info.name : "unknown",
            renderer_info.flags,renderer_info.max_texture_width,
            renderer_info.max_texture_height,renderer_info.num_texture_formats);
    } else {
        fprintf(stderr,"DUNE_RENDERER_INFO_ERROR %s\\n",SDL_GetError());
        h->dune_renderer_accelerated=0;
    }
"""
if text.count(renderer_anchor) != 1:
    raise SystemExit("Expected SDL renderer diagnostic anchor exactly once.")
text = text.replace(renderer_anchor,renderer_insert,1)

# Show diagnostics automatically on Android; no external keyboard is needed.
text = text.replace("    h->frequency=SDL_GetPerformanceFrequency(); h->origin_counter=SDL_GetPerformanceCounter();", "    h->dune_cpu_overlay=1;\n    h->frequency=SDL_GetPerformanceFrequency(); h->origin_counter=SDL_GetPerformanceCounter();", 1)

source.write_text(text, encoding="utf-8")

# A Genesis cartridge occupies the full 4 MiB 68K window. Smaller power-of-two
# ROMs mirror because the cartridge leaves upper address lines unconnected.
# The Z80 bank window uses this same 68K cartridge map. Pad a non-power-of-two
# image with open-bus 0xFF bytes up to the next power of two, then mirror it.
runtime = Path("external/ReArrakis/genesis_recompiler/runtime.h")
runtime_text = runtime.read_text(encoding="utf-8")
rom_anchor = "    if (address < c->rom_size) return c->rom[address];"
rom_replacement = """    if (address < 0x400000) {
        size_t cart_size=0x10000;
        while (cart_size<c->rom_size) cart_size<<=1;
        size_t cart_offset=(size_t)address&(cart_size-1);
        return cart_offset<c->rom_size ? c->rom[cart_offset]:0xff;
    }"""
if runtime_text.count(rom_anchor) != 1:
    raise SystemExit("Expected cartridge ROM read anchor exactly once; source may have changed.")
runtime_text = runtime_text.replace(rom_anchor, rom_replacement, 1)

# Preserve the first fault while adding the exact Z80 logical/bank/physical
# context. This distinguishes a bank-window cartridge read from an unmapped
# Z80 peripheral access without guessing from the 68K fault address.
z80_runtime = Path("external/ReArrakis/genesis_recompiler/z80_runtime.h")
z80_text = z80_runtime.read_text(encoding="utf-8")
bank_anchor = "    if (address>=0x8000) return (uint8_t)read_mem(c,((uint32_t)c->z80_bus.bank<<15)|(address&0x7fff),1);"
bank_replacement = """    if (address>=0x8000) {
        uint32_t physical=((uint32_t)c->z80_bus.bank<<15)|(address&0x7fff);
        uint8_t value=(uint8_t)read_mem(c,physical,1);
        if (c->fault) {
            static char detail[192];
            snprintf(detail,sizeof detail,"Z80 bank read failed: logical=%04x bank=%03x physical=%06" PRIx32 " cause=%s",address,c->z80_bus.bank,physical,c->reason);
            c->reason=detail;
            c->fault_address=physical;
        }
        return value;
    }"""
if z80_text.count(bank_anchor) != 1:
    raise SystemExit("Expected Z80 banked-read anchor exactly once; source may have changed.")
z80_text = z80_text.replace(bank_anchor, bank_replacement, 1)
peripheral_anchor = '    fail(c,"Z80 peripheral read not implemented",0xa00000+address); return 0;'
peripheral_replacement = """    {
        static char detail[160];
        snprintf(detail,sizeof detail,"Z80 unmapped read: logical=%04x bank=%03x",address,c->z80_bus.bank);
        fail(c,detail,0xa00000+address);
    }
    return 0;"""
if z80_text.count(peripheral_anchor) != 1:
    raise SystemExit("Expected Z80 peripheral-read anchor exactly once; source may have changed.")
z80_text = z80_text.replace(peripheral_anchor, peripheral_replacement, 1)
z80_runtime.write_text(z80_text, encoding="utf-8")


# The YM2612 register window exists regardless of whether synthesis is enabled.
# In silent mode audio_fm_read/write provide the register stub; do not turn
# legitimate $4000-$5fff accesses into fatal unmapped-peripheral faults.
z80_map = Path("external/ReArrakis/genesis_recompiler/z80_runtime.h")
z80_map_text = z80_map.read_text(encoding="utf-8")
for old, new in [
    ("    if (c->audio_mode && address<0x6000) return audio_fm_read(c,address&3);",
     "    if (address>=0x4000 && address<0x6000) return audio_fm_read(c,address&3);"),
    ("    if (c->audio_mode && address<0x6000) { audio_fm_write(c,address&3,value); return; }",
     "    if (address>=0x4000 && address<0x6000) { audio_fm_write(c,address&3,value); return; }"),
]:
    if z80_map_text.count(old) != 1:
        raise SystemExit("Expected Z80 YM2612 mapping anchor exactly once.")
    z80_map_text = z80_map_text.replace(old,new,1)
z80_map.write_text(z80_map_text,encoding="utf-8")

bus_map = Path("external/ReArrakis/genesis_recompiler/z80_bus.h")
bus_map_text = bus_map.read_text(encoding="utf-8")
for old, new in [
    ("    if (c->audio_mode && address<0xa06000) return audio_fm_read(c,address&3);",
     "    if (address>=0xa04000 && address<0xa06000) return audio_fm_read(c,address&3);"),
    ("    if (c->audio_mode && address<0xa06000) { audio_fm_write(c,address&3,value); return; }",
     "    if (address>=0xa04000 && address<0xa06000) { audio_fm_write(c,address&3,value); return; }"),
]:
    if bus_map_text.count(old) != 1:
        raise SystemExit("Expected 68K-to-Z80 YM2612 mapping anchor exactly once.")
    bus_map_text = bus_map_text.replace(old,new,1)
bus_map.write_text(bus_map_text,encoding="utf-8")


# The expanded Dune world-map renderer replays thousands of game instructions
# and rasterizes a large terrain surface every frame. On Android this competes
# with the emulated 68000/Z80 and starves the audio queue. Keep the original
# 320x224 VDP framebuffer on Android; retain the desktop overview renderer.
view = Path("external/ReArrakis/genesis_recompiler/dune_view_sdl.h")
view_text = view.read_text(encoding="utf-8")
view_anchor = "static int dune_view_map(const CPU *c){return !c->fault && dune_mouse_context(c)==1 && c->vdp.frame_width==320 && c->vdp.frame_height==224;}"
view_replacement = """static int dune_view_map(const CPU *c){
#ifdef __ANDROID__
    (void)c;
    return 0; /* Native framebuffer avoids the expensive expanded-map replay. */
#else
    return !c->fault && dune_mouse_context(c)==1 && c->vdp.frame_width==320 && c->vdp.frame_height==224;
#endif
}"""
if view_text.count(view_anchor) != 1:
    raise SystemExit("Expected Dune overview-renderer anchor exactly once.")
view_text = view_text.replace(view_anchor, view_replacement, 1)
view.write_text(view_text, encoding="utf-8")

print("Applied Android touch bridge, CPU-stop diagnostic, Genesis ROM mirroring, and Z80 bank/peripheral diagnostics.")

print("Applied Android touch bridge, CPU-stop diagnostic, and Genesis cartridge ROM mirroring.")
