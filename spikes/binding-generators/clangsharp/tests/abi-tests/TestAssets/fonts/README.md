# Font Test Assets

`TTC.ttc` is derived from `harfbuzz/harfbuzz` tag `13.0.1`,
`test/shape/data/in-house/fonts/TTC.ttc`, for the SDL_ttf ABI tests.

- Upstream source: <https://raw.githubusercontent.com/harfbuzz/harfbuzz/13.0.1/test/shape/data/in-house/fonts/TTC.ttc>
- Upstream size: 2,608 bytes
- Upstream SHA-256: `a8521588045ed5f1f8b07eecaac06ed3186c644655bfac00dd4507cd316fbdc5`
- Upstream content: a TrueType collection with two faces, "Test TTF Regular", version 1.000. Both
  faces share every table, so nothing observable tells them apart.
- Derivation: fontTools 4.60.1 rewrote face 1's `name` table and saved the collection with shared
  tables. Name records 1 (family), 4 (full name) and 16 (typographic family) became
  `Test TTF Face1`, and record 6 (PostScript name) became `TestTTFFace1-Regular`. Every other table
  stays shared between the two faces. Face 0 reads family `Test TTF`, face 1 reads family
  `Test TTF Face1`; both read style `Regular`.
- Committed size: 3,772 bytes
- Committed SHA-256: `17cbe920c726ae7572c4c632fece37c2c53479674cc54711331db2f8f99979dc`
- License: the font's name table reads "Copyright (c) 2015 by FontTools. No rights reserved." and
  names the fontTools license at <https://github.com/behdad/fonttools/blob/master/LICENSE.txt>.
  `fonttools-LICENSE.txt` is that MIT license, copied verbatim from `fonttools/fonttools` `LICENSE`.
