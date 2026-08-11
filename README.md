[English](README.md) | [简体中文](README.zh-CN.md)

# Chinese Converter for Flow Launcher

A fast, local Simplified and Traditional Chinese converter for
[Flow Launcher](https://www.flowlauncher.com/). Use the action keyword `st` to convert text as you type.

## Features

| Input | Results |
| --- | --- |
| Simplified Chinese | General Traditional, Taiwan Traditional with regional phrases, and Hong Kong Traditional with regional phrases |
| Traditional Chinese | General Simplified |
| Mixed or ambiguous text | All four conversion variants |

Select a result and press Enter to copy it to the clipboard and close Flow Launcher. Ctrl+C also copies the selected result.

All conversion runs locally. The plugin uses OpenCCNET 1.1.0 in maximum-matching mode and an OpenCC-based Hong Kong phrase dictionary. Dictionary paths are resolved from the plugin directory, so conversion does not depend on Flow Launcher's working directory.

## Installation

Flow Launcher 2.1.1 or later is required.

1. Download `Flow.Launcher.Plugin.ChineseConverter.zip` from the
   [latest release](https://github.com/lennonlu/Flow.Launcher.Plugin.ChineseConverter/releases/latest).
2. In Flow Launcher, run:

```text
pm install <path to the downloaded ZIP>
```

3. Restart Flow Launcher, then enter `st <text>`.

## Development

.NET 9 SDK is required.

```powershell
dotnet restore
dotnet test -c Release
dotnet run -c Release --project benchmarks/Flow.Launcher.Plugin.ChineseConverter.Benchmarks
dotnet build -c Release src/Flow.Launcher.Plugin.ChineseConverter
./scripts/install-local.ps1
```

Use `./scripts/install-local.ps1 -Replace` to update an existing development installation. Exit Flow Launcher first if it is locking the plugin DLL, then restart Flow after installation.

## License

MIT. See [LICENSE](LICENSE) and [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
