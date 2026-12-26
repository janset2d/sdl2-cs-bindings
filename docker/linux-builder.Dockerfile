# syntax=docker/dockerfile:1.7
#
# Janset SDL bindings: Linux builder image, for x64 and arm64.
#
# Base: AlmaLinux 8 with glibc 2.28, a free rebuild of RHEL 8 with security updates until 2029.
# Libraries that are built here load on glibc 2.27, the oldest that .NET itself supports: nothing in
# them uses a symbol that 2.28 brought. On an older Ubuntu, exp, log and pow would bind to 2.29.
#
# The distribution brings the old C library. The tools that must be new come on top: GCC 14 from the
# GCC Toolset, which keeps the old libstdc++, Python 3.12 and our own autoconf.
#
# `.github/workflows/build-linux-container.yml` builds the image and pushes it to
# `ghcr.io/janset2d/sdl-bindings-linux-builder`.
#
# The .NET SDK is not in the image: `actions/setup-dotnet` installs the pinned version in each job,
# as it does on Windows and macOS.

FROM almalinux:8

LABEL org.opencontainers.image.source="https://github.com/janset2d/sdl2-cs-bindings"
LABEL org.opencontainers.image.description="Janset SDL bindings Linux builder (AlmaLinux 8, glibc 2.28, GCC 14)"
LABEL org.opencontainers.image.licenses="MIT"
LABEL org.opencontainers.image.vendor="Janset2D"

ENV LANG=C.UTF-8

# PowerTools holds the development packages of ibus and nasm, EPEL the jinja2 of Python 3.12.
RUN dnf install -y dnf-plugins-core epel-release \
 && dnf config-manager --set-enabled powertools \
 && dnf upgrade -y \
 && dnf install -y --setopt=install_weak_deps=False \
      git wget curl tar unzip zip xz zstd which file diffutils patch findutils ca-certificates \
      gcc-toolset-14-gcc gcc-toolset-14-gcc-c++ make cmake ninja-build pkgconf-pkg-config \
      python3.12 python3.12-pip python3.12-jinja2 bison flex automake libtool autoconf-archive nasm \
      perl-interpreter perl-open perl-Data-Dumper perl-IPC-Cmd perl-Thread-Queue \
 && dnf install -y --setopt=install_weak_deps=False \
      libX11-devel libXext-devel libXrandr-devel libXinerama-devel libXcursor-devel libXi-devel \
      libXScrnSaver-devel libXrender-devel libXfixes-devel libXtst-devel \
      wayland-devel wayland-protocols-devel libxkbcommon-devel mesa-libEGL-devel mesa-libGL-devel \
      mesa-libgbm-devel libdrm-devel vulkan-headers vulkan-loader-devel \
      alsa-lib-devel pulseaudio-libs-devel dbus-devel ibus-devel systemd-devel \
      libicu openssl-libs krb5-libs \
 && alternatives --set python3 /usr/bin/python3.12 \
 && dnf clean all

# What `source /opt/rh/gcc-toolset-14/enable` sets and a job needs. CMake and autotools read CC and CXX.
ENV PATH=/opt/rh/gcc-toolset-14/root/usr/bin:$PATH \
    CC=/opt/rh/gcc-toolset-14/root/usr/bin/gcc \
    CXX=/opt/rh/gcc-toolset-14/root/usr/bin/g++

# gperf, which harfbuzz needs, asks for autoconf 2.70 or newer. The distribution has 2.69.
RUN curl -fsSL -o /tmp/autoconf.tar.gz https://ftp.gnu.org/gnu/autoconf/autoconf-2.72.tar.gz \
 && echo "afb181a76e1ee72832f6581c0eddf8df032b83e2e0239ef79ebedc4467d92d6e  /tmp/autoconf.tar.gz" | sha256sum -c - \
 && tar xz -C /tmp -f /tmp/autoconf.tar.gz \
 && cd /tmp/autoconf-2.72 && ./configure --prefix=/usr && make -j"$(nproc)" && make install \
 && rm -rf /tmp/autoconf*

# Instruments for the MIDI test of SDL_mixer. The distribution has no package with them.
RUN curl -fsSL -o /tmp/freepats.deb https://deb.debian.org/debian/pool/main/f/freepats/freepats_20060219-4_all.deb \
 && echo "1282628c7ec015f0d39a8b1ee58a2d942220bbad38173d005bbfbaaf36e1d6f1  /tmp/freepats.deb" | sha256sum -c - \
 && cd /tmp && ar x freepats.deb data.tar.xz && tar xJ -C / -f data.tar.xz ./etc ./usr/share/midi \
 && rm -f /tmp/freepats.deb /tmp/data.tar.xz

# A job runs as another user than the one who owns the checkout.
RUN git config --system --add safe.directory '*'

# The versions stand in the build log, and a missing tool fails here instead of in a release run.
RUN grep PRETTY_NAME /etc/os-release && ldd --version | head -1 \
 && gcc --version | head -1 && g++ --version | head -1 && cmake --version | head -1 && ninja --version \
 && autoconf --version | head -1 && automake --version | head -1 && libtoolize --version | head -1 \
 && pkg-config --version && python3 --version && python3 -c "import jinja2, venv" && nasm --version && git --version

WORKDIR /workspace
