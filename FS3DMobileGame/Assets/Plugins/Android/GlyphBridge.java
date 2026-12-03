//Ai code starts

package com.bcu.glyph;

import android.content.ComponentName;
import android.content.Context;
import android.util.Log;

import com.nothing.ketchum.Glyph;
import com.nothing.ketchum.GlyphMatrixManager;

/**
 * Thin wrapper around Nothing's GlyphMatrix SDK so Unity (C#) only has to
 * call a few simple static methods.
 *
 * Requires the GlyphMatrix SDK .aar to be in Assets/Plugins/Android/ as well.
 *
 * NOTE: check the class names, package names and method signatures used here
 * against the README and example project in the official repo:
 * https://github.com/Nothing-Developer-Programme/GlyphMatrix-Developer-Kit
 */
public class GlyphBridge {

    private static final String TAG = "GlyphBridge";

    private static GlyphMatrixManager manager;
    private static volatile boolean ready = false;

    /** Call once at start-up, passing the Unity activity (or any Context). */
    public static void init(Context context) {
        if (manager != null) return;

        try {
            manager = GlyphMatrixManager.getInstance(context.getApplicationContext());
            manager.init(new GlyphMatrixManager.Callback() {
                @Override
                public void onServiceConnected(ComponentName name) {
                    manager.register(Glyph.DEVICE_23112); // Nothing Phone (3)
                    ready = true;
                    Log.i(TAG, "Glyph Matrix service connected");
                }

                @Override
                public void onServiceDisconnected(ComponentName name) {
                    ready = false;
                    Log.w(TAG, "Glyph Matrix service disconnected");
                }
            });
        } catch (Throwable t) {
            // Not a Nothing phone, SDK missing, or permission not granted.
            Log.e(TAG, "Glyph Matrix init failed: " + t);
            manager = null;
        }
    }

    /** True once the service is connected and registered. */
    public static boolean isReady() {
        return ready;
    }

    /**
     * Send one frame to the matrix.
     * @param pixels 25 x 25 = 625 brightness values (0-255), row by row from the top-left.
     */
    public static void setFrame(int[] pixels) {
        if (!ready || manager == null || pixels == null) return;

        try {
            // App-driven display. Needs Nothing OS system version 20250801 or later.
            manager.setAppMatrixFrame(pixels);
        } catch (Throwable t) {
            Log.e(TAG, "setAppMatrixFrame failed: " + t);
        }
    }

    /** Stop showing app content on the matrix (call when pausing/quitting). */
    public static void closeAppMatrix() {
        if (manager == null) return;
        try {
            manager.closeAppMatrix();
        } catch (Throwable t) {
            Log.e(TAG, "closeAppMatrix failed: " + t);
        }
    }

    /** Release the service completely (call when the game quits). */
    public static void shutdown() {
        if (manager == null) return;
        closeAppMatrix();
        try {
            manager.unInit();
        } catch (Throwable t) {
            Log.e(TAG, "unInit failed: " + t);
        }
        manager = null;
        ready = false;
    }
}

//ai code ends
