# Security policy

## Report a vulnerability privately

Use [GitHub's private vulnerability report form](https://github.com/janset2d/sdl2-cs-bindings/security/advisories/new)
for a suspected vulnerability in the bindings or any library the packages include.
Do not post the details in a public issue or discussion.

## Which versions receive fixes?

During the preview period, only the newest preview receives security fixes.
Fixes ship in a new version. Older previews receive no separate patch.
We do not guarantee a support period.

Once a stable version is available, we provide fixes for the current stable line.

## Vulnerabilities in bundled libraries

If a library we bundle, such as libpng or libwebp, has a vulnerability, we check
whether it affects the packages we ship. If it does, we verify the fix, rebuild
the packages with it and test them again. We publish a new version when the
maintainer approves it.

If no fix is available yet, we consider temporary measures case by case.
We do not promise a deadline for a fix.
