# Papa's Burger — Unity Resource Pack

这是一个 Unity-ready 的资源包示例仓库，包含占位美术说明、音效说明、以及用于 iOS 导出的最小示例脚本。目的是帮助你快速搭建一个类似“老爹汉堡”（Papa's Burger）玩法的原型并导出到 iOS。

仓库结构（简要）：

- Assets/
  - Art/ (占位图说明与建议文件名)
  - SFX/ (音效说明)
  - Scripts/ (示例 C# 脚本)
- Docs/
  - BUILD_IOS.md (如何用 Unity 导出到 iOS 的步骤)
- README.md
- LICENSE (CC0-1.0)

Unity 兼容：推荐 Unity 2021.3 LTS。若你使用其他版本可能需要调整 UI API 或导出流程。

许可：CC0-1.0（公有域）— 你可以随意使用、修改并商用此资源。

快速开始：
1. 在本仓库中打开 Assets/Scripts 下的脚本，或直接在 Unity 项目中将它们添加为组件。
2. 在 Unity 中创建一个空 GameObject，添加脚本 `GameManager.cs`。
3. 准备 UI：使用 Unity UI 创建订单面板、计时条和按钮，并把对应引用拖到脚本的 public 字段。
4. 在 Docs/BUILD_IOS.md 按步骤导出到 Xcode 并在你的 Mac 上构建为 iOS。