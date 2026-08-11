[English](README.md) | [简体中文](README.zh-CN.md)

# Chinese Converter（Flow Launcher 简繁转换插件）

一个快速、本地运行的 [Flow Launcher](https://www.flowlauncher.com/) 中文简繁转换插件。输入关键词 `st` 即可随输入即时转换。

## 功能

| 输入类型 | 返回结果 |
| --- | --- |
| 简体中文 | 通用繁体、台湾繁体（地区用词）、香港繁体（地区用词） |
| 繁体中文 | 通用简体 |
| 简繁混合或无法判断 | 同时显示以上四种结果 |

选中结果按 Enter 会复制到剪贴板并关闭 Flow Launcher，也可以按 Ctrl+C 复制。

所有转换均在本地完成。插件使用 OpenCCNET 1.1.0 的最大匹配模式，并使用基于 OpenCC 的香港地区短语表。所有词典路径均从插件目录解析，不依赖 Flow Launcher 的工作目录。

## 安装

要求 Flow Launcher 2.1.1 或更新版本。

1. 从[最新版本](https://github.com/lennonlu/Flow.Launcher.Plugin.ChineseConverter/releases/latest)下载 `Flow.Launcher.Plugin.ChineseConverter.zip`。
2. 在 Flow Launcher 中输入：

```text
pm install <下载后的 ZIP 路径>
```

3. 重启 Flow Launcher，然后输入 `st <文本>`。

## 开发

要求 .NET 9 SDK。

```powershell
dotnet restore
dotnet test -c Release
dotnet run -c Release --project benchmarks/Flow.Launcher.Plugin.ChineseConverter.Benchmarks
dotnet build -c Release src/Flow.Launcher.Plugin.ChineseConverter
./scripts/install-local.ps1
```

首次安装使用 `./scripts/install-local.ps1`。更新已安装的开发版本时使用 `./scripts/install-local.ps1 -Replace`。如果 Flow 正在运行并锁定 DLL，请先退出 Flow；安装完成后再重新启动。

## 许可证

MIT。详情请查看 [LICENSE](LICENSE) 和 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。
