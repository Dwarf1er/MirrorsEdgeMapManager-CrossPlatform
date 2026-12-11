# Third-Party Notices

Mirror's Edge Map Manager is licensed under the **MIT License** (see [LICENSE](LICENSE)).
This cross-platform build incorporates and/or redistributes the third-party components listed below.
Each component remains the property of its respective authors and is subject to its own license terms.

---

## Bundled / linked libraries

### CommunityToolkit.Mvvm
- Author: .NET Foundation and Contributors
- Source: https://github.com/CommunityToolkit/dotnet
- License: MIT
- Copyright: Copyright (c) .NET Foundation and Contributors
- Usage: MVVM framework (observable objects and commands).

### Avalonia
- Author: AvaloniaUI OÜ and Contributors
- Source: https://github.com/AvaloniaUI/Avalonia
- License: MIT
- Copyright: Copyright (c) AvaloniaUI OÜ
- Usage: Cross-platform UI framework (the Avalonia, Avalonia.Desktop, Avalonia.Skia, Avalonia.HarfBuzz,
  Avalonia.Win32, Avalonia.X11, Avalonia.FreeDesktop, Avalonia.FreeDesktop.AtSpi, Avalonia.Native
  and Avalonia.Remote.Protocol packages).

### ANGLE (Avalonia.Angle.Windows.Natives)
- Author: The ANGLE Project Authors
- Source: https://chromium.googlesource.com/angle/angle
- License: BSD-3-Clause
- Copyright: Copyright 2018 The ANGLE Project Authors
- Usage: OpenGL ES on Direct3D, used by Avalonia's Windows backend. Only the Windows build includes it.

### Material.Avalonia
- Author: CreateLab, SKProCH, appleneko2001 and Contributors
- Source: https://github.com/AvaloniaCommunity/Material.Avalonia
- License: MIT
- Copyright: Copyright (c) CreateLab, SKProCH, appleneko2001 and Contributors
- Usage: Material Design theme and controls.

### Material.Icons and Material.Icons.Avalonia
- Author: SKProCH
- Source: https://github.com/SKProCH/Material.Icons, https://github.com/AvaloniaUtils/Material.Icons.Avalonia
- License: MIT
- Copyright: Copyright (c) 2021 SKProCH
- Usage: Material Design icons. The icon shapes come from the Material Design Icons set by
  Pictogrammers (https://pictogrammers.com/library/mdi/), which are distributed under the
  Apache-2.0 license (see the Pictogrammers Free License, https://github.com/Templarian/MaterialDesign/blob/master/LICENSE).

### DialogHost.Avalonia
- Author: SKProCH
- Source: https://github.com/AvaloniaUtils/DialogHost.Avalonia
- License: MIT
- Copyright: Copyright (c) 2021 SKProCH
- Usage: In-window dialogs.

### SkiaSharp and HarfBuzzSharp
- Author: Microsoft Corporation
- Source: https://github.com/mono/SkiaSharp
- License: MIT
- Copyright: Copyright (c) Microsoft Corporation
- Usage: Graphics, image decoding and text shaping for Avalonia. Their native libraries, bundled in the executable,
  include Skia (BSD-3-Clause, Google), HarfBuzz ("Old MIT") and the other components listed with their
  full license texts in [THIRD-PARTY-NOTICES-SkiaSharp.txt](THIRD-PARTY-NOTICES-SkiaSharp.txt),
  which is SkiaSharp's own notice file, included unchanged.

### MicroCom.Runtime
- Author: Nikita Tsukanov
- Source: https://github.com/MicroCom/MicroCom
- License: MIT
- Copyright: Copyright (c) 2021 Nikita Tsukanov
- Usage: COM interop used by Avalonia's Windows and macOS backends.

### Tmds.DBus.Protocol
- Author: Tom Deseyn and Contributors
- Source: https://github.com/tmds/Tmds.DBus
- License: MIT
- Copyright: Copyright 2006 Alp Toker, Copyright 2010 Other Contributors
- Usage: D-Bus communication used by Avalonia on Linux, such as for the folder picker.

### .NET Runtime (Linux and macOS builds)
- Author: Microsoft / .NET Foundation
- Source: https://github.com/dotnet/runtime
- License: MIT
- Copyright: Copyright (c) .NET Foundation and Contributors
- Usage: The Linux and macOS builds include the .NET runtime, so it need not be installed.
  Its own third-party components are listed in https://github.com/dotnet/runtime/blob/main/THIRD-PARTY-NOTICES.TXT.
  The Windows build uses the installed .NET runtime instead.

---

## Content downloaded at runtime

The app downloads these when the player asks for them. They are not part of this repository's releases.

- **Custom Map Menu mod** by Keku, from upstream's repository: adds custom maps and time trials to the game's menus.
- **Custom maps, time trials, story experiences, common assets and shader cache**, by their respective authors,
  from the [Mirror's Edge Archive](https://archive.mirrorsedgearchive.org/).
- **Speedrun leaderboards** from the [speedrun.com API](https://github.com/speedruncomorg/api).

---

## MIT License (full text)

The following license text applies to each of the MIT-licensed components listed
above, under their respective copyright notices (the "above copyright notice"
referenced below).

```
Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## BSD-3-Clause License (ANGLE)

```
Copyright 2018 The ANGLE Project Authors.
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions
are met:

    Redistributions of source code must retain the above copyright
    notice, this list of conditions and the following disclaimer.

    Redistributions in binary form must reproduce the above
    copyright notice, this list of conditions and the following
    disclaimer in the documentation and/or other materials provided
    with the distribution.

    Neither the name of TransGaming Inc., Google Inc., 3DLabs Inc.
    Ltd., nor the names of their contributors may be used to endorse
    or promote products derived from this software without specific
    prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS
FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE
COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT,
INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING,
BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT
LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN
ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE
POSSIBILITY OF SUCH DAMAGE.
```

## License texts

- `Apache-2.0`: https://www.apache.org/licenses/LICENSE-2.0
