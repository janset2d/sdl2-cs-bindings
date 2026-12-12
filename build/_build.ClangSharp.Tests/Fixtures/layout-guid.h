typedef struct SDL_GUID { unsigned char data[16]; } SDL_GUID;
typedef SDL_GUID SDL_JoystickGUID;
typedef struct Bytes { unsigned char data[16]; } Bytes;

struct Outer {
    SDL_GUID *reference;
    Bytes same_layout;
#if defined(DIRECT)
    SDL_GUID embedded;
#elif defined(ALIASED_ARRAY)
    SDL_JoystickGUID embedded[2];
#endif
};
