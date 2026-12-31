#!/usr/bin/env bash
#
# Runs `tools.cs ci-sim` for one commit and hands over its Linux libraries. `tools.cs harvest-linux` starts it in the builder
# image with:
#   /source.git   the Git folder of the checkout, read-only
#   /vcpkg.git    the Git folder of its vcpkg submodule, read-only
#   /out          its artifacts folder
#   /cache        a volume that keeps the .NET SDK, NuGet packages and vcpkg builds between runs
#
# The sources are checked out in the container: a compiler that works on a folder of the host is slow, and a checkout on
# Windows has no file modes.
set -euo pipefail

commit=$1
rid=$2
image=$3
# A detached snapshot alone cannot establish that the caller's checkout was clean.
export JANSET_ORIGINAL_SOURCE_CHANGED=${JANSET_ORIGINAL_SOURCE_CHANGED:-1}

# The new repository reads the objects of the host's one, so nothing is copied, and the commit can be a snapshot of
# uncommitted changes, which no branch points to.
check_out() {
  git init --quiet "$1"
  echo "$2/objects" > "$1/.git/objects/info/alternates"
  if [ -f "$2/shallow" ]; then cp "$2/shallow" "$1/.git/shallow"; fi
  git -C "$1" checkout --quiet --detach "$3"
}

check_out /work /source.git "$commit"
cd /work
git remote add origin "$(git --git-dir=/source.git remote get-url origin)" # Source Link asks for it.
check_out external/vcpkg /vcpkg.git "$(git rev-parse HEAD:external/vcpkg)"

export DOTNET_ROOT=/cache/dotnet DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 NUGET_PACKAGES=/cache/nuget
export PATH="$DOTNET_ROOT:$PATH"
# vcpkg does not see the system headers that a library was built against, so every image has its own builds.
export VCPKG_DEFAULT_BINARY_CACHE="/cache/vcpkg/archives/$image" VCPKG_DOWNLOADS=/cache/vcpkg/downloads
mkdir -p "$VCPKG_DEFAULT_BINARY_CACHE" "$VCPKG_DOWNLOADS"

curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --jsonfile global.json --install-dir "$DOTNET_ROOT"
bash /tmp/dotnet-install.sh --channel 10.0 --runtime dotnet --install-dir "$DOTNET_ROOT"

# The logs of the steps stay in the container, so the steps print. ci-sim leaves the glibc check out, because a developer's own
# Linux is newer than the oldest one we support.
dotnet run --file tools.cs -- ci-sim --verbose
dotnet run --file tools.cs -- build --target VerifyGlibcFloor --rid "$rid"

# The checkout gets the libraries only now, after every check, and from a finished copy: a run that stops here leaves no
# half file where Package looks. Consolidation has to run again, because its result did not have these libraries.
output=/out/harvest_output
incoming=/out/harvest-linux-incoming-$rid
rm -rf "$incoming"
cp -r artifacts/harvest_output "$incoming"
rm -rf "$output"/*/{licenses,runtimes}/"$rid" "$output"/*/rid-status/"$rid.json" "$output"/*/licenses/_consolidated* "$output"/*/harvest-*.json

# The container runs as root, and on a Linux host the files would belong to root as well.
owner=$(stat -c %u:%g "$output")
chown -R "$owner" "$incoming"
cd "$incoming"
for path in */licenses/"$rid" */rid-status/"$rid.json" */runtimes/"$rid"; do
  folder=$output/$(dirname "$path")
  mkdir -p "$folder"
  chown "$owner" "$(dirname "$folder")" "$folder"
  mv "$path" "$output/$path"
done
rm -r "$incoming"
