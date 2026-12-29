#!/bin/sh
set -eu
image=$1
shift
uname -m
getconf GNU_LIBC_VERSION

case "$image" in
    bionic)
        apt-get update -qq
        apt-get install -yqq --no-install-recommends libssl1.1=1.1.1-1ubuntu2.1~18.04.23
        ;;
    scout)
        apt-get update -qq
        apt-get install -yqq --no-install-recommends curl ca-certificates xz-utils file
        curl -fsSLO https://repo.steampowered.com/steamrt1/images/1.0.20261021.266054/steam-runtime.tar.xz
        echo 'c7b47b3bd84281c22f93ec865ca263c1a1bcb2eb74efafe6d2e722c800985904  steam-runtime.tar.xz' >scout.sha256
        sha256sum -c scout.sha256
        tar xf steam-runtime.tar.xz
        ;;
esac

for order in core satellite; do
    echo "$image, $order first"
    if [ "$image" = scout ]; then
        /steam-runtime/run.sh /game/Consumer --work --order "$order" \
            --core /steam-runtime/usr/lib/x86_64-linux-gnu/libSDL2-2.0.so.0 "$@"
        echo "$image with the game folder first, $order first"
        /steam-runtime/run.sh sh -c 'LD_LIBRARY_PATH=/game:$LD_LIBRARY_PATH exec "$@"' sh \
            /game/Consumer --work --order "$order" "$@"
    else
        /game/Consumer --work --order "$order" "$@"
    fi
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
