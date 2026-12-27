/** Another file has this one. */
#include <frontend-order.h>
extern "C" {
/** A tagged union. */
typedef union Tagged {
    int first; /**< behind a field */
    struct {
        /** above a field of a type without a name */
        int nested;
    } inner;
    int bare; /* not for a reader */
} Tagged;
/** Only a typedef names it. */
typedef enum {
    MEMBER /**< behind a value */
} Untagged;
/** An opaque type. */
typedef struct Handle Handle;
/** Above the tag. */
struct Opaque_;
typedef struct Opaque_ Opaque;
/** A callback. */
typedef int (*Callback)(void *data);
/** A function. */
int comment_function(int count, Callback param);
int comment_nothing(void);
#ifdef VIEW
/** Of one platform. */
int comment_view(void);
#endif
}
