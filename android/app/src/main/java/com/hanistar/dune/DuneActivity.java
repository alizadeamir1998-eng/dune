package com.hanistar.dune;

import org.libsdl.app.SDLActivity;

/** Android entry point for the Dune SDL frontend. */
public final class DuneActivity extends SDLActivity {
    @Override
    protected String[] getArguments() {
        // The upstream runtime is headless unless explicitly asked to open its SDL window.
        return new String[] { "--window", "--audio", "on" };
    }
}
