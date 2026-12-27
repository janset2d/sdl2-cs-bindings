#pragma once
typedef struct _XDisplay Display;
typedef unsigned long long Window;
typedef struct { long pad[24]; } XEvent;
/* SDL_syswm.h names these first inside a member, and the parser would make them types of that member. */
struct wl_display;
struct wl_surface;
struct wl_egl_window;
struct xdg_surface;
struct xdg_toplevel;
struct xdg_popup;
struct xdg_positioner;
