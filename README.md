# 简繁转换（Flow Launcher 插件）

输入 `st <文本>`，插件会根据文本类型即时返回转换结果：

- 简体文本：通用繁体、台湾繁体（地区用词）、香港繁体（地区用词）。
- 繁体文本：通用简体。
- 简繁混合或无法判断：以上四种结果全部显示。

选中结果按 Enter 会复制到剪贴板并关闭 Flow Launcher，也可以按 Ctrl+C 复制。

## 安装

要求 Flow Launcher 2.1.1 或更新版本。

从 [Releases](https://github.com/lennonlu/Flow.Launcher.Plugin.ChineseConverter/releases/latest)
下载 `Flow.Launcher.Plugin.ChineseConverter.zip`，然后在 Flow Launcher 中输入：

```text
pm install <下载后的 ZIP 路径>
```

## 开发

要求：.NET 9 SDK。

```powershell
dotnet restore
dotnet test -c Release
dotnet run -c Release --project benchmarks/Flow.Launcher.Plugin.ChineseConverter.Benchmarks
dotnet build -c Release src/Flow.Launcher.Plugin.ChineseConverter
./scripts/install-local.ps1
```

首次安装使用 `./scripts/install-local.ps1`。更新已安装的开发版本时使用
`./scripts/install-local.ps1 -Replace`；如果 Flow 正在运行并锁定 DLL，请先退出 Flow。
安装完成后请重启 Flow Launcher。

转换核心使用 OpenCCNET 1.1.0 的最大匹配模式；香港地区短语在 OpenCC 词表基础上使用最长匹配，
所有字典均从插件自身目录加载，不依赖 Flow Launcher 的当前工作目录。

## License

MIT
