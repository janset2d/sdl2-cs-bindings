#!/bin/sh
set -eu
image=$1
shift
uname -m
getconf GNU_LIBC_VERSION

if [ "$image" = bionic ]; then
    apt-get update -qq
    apt-get install -yqq --no-install-recommends libssl1.1=1.1.1-1ubuntu2.1~18.04.23
fi

for order in core satellite; do
    echo "$image, $order first"
    /game/Consumer --work --order "$order" "$@"
done

if [ "$image" = bionic ]; then
    # Keep the architecture's mirror. Extract Jammy's library separately so the system stays on 2.27.
    sed -i -n 's/ bionic main.*/ jammy main/p' /etc/apt/sources.list
    apt-get update -qq
    cd /tmp
    apt-get download libgcc-s1=12-20220319-1ubuntu1
    dpkg-deb -x libgcc-s1_*.deb newer
    library=$(find newer -name libgcc_s.so.1)
    if LD_PRELOAD="/tmp/$library" /game/Consumer --work --order core "$@" >negative.log 2>&1; then
        echo "Unexpected success with Jammy's libgcc_s" >&2
        exit 1
    else
        echo "Consumer with Jammy's libgcc_s exited with code $?"
    fi
    cat negative.log
    grep -Eq 'GLIBC_2\.3[45].*not found.*libgcc_s\.so\.1' negative.log
fi
