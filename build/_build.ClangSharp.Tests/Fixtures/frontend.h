#if __cplusplus >= 202002L && FROM_RESPONSE && FROM_INVOCATION && !defined(REMOVED) && defined(_M_IX86) && __has_include(<frontend.h>)
extern "C" {
struct Payload {
#ifdef ALTERNATE
    float field;
#else
    int field;
#endif
};
#ifdef ALTERNATE
int __stdcall convention(void);
int callback(int (__stdcall *function)(int));
int array(int *value);
int qualifiers(int *value);
int pointee(const int *value);
#else
int __cdecl convention(void);
int callback(int (__cdecl *function)(int));
int array(int value[8]);
int qualifiers(int *const value);
int pointee(int *value);
#endif
int by_value(Payload value);
int opaque(Payload *value);
}
#endif
