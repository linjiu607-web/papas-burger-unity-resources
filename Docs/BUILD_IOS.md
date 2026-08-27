# iOS 构建指南

下面是将该 Unity 项目导出并在 Xcode 中编译为 iOS App 的简要步骤（假设你已经安装好 Unity 和 Xcode）：

1. 在 Unity 中打开项目（或把本仓库的 Assets 文件夹复制到你的现有 Unity 项目中）。

2. 打开 File -> Build Settings，选择 iOS 平台，点击 "Switch Platform"（确保已安装 iOS Build Support）。

3. 设置 Player Settings：
   - 在 Player -> Other Settings 中选择合适的 Scripting Backend（推荐 IL2CPP）和 Target Architecture（ARM64）。
   - 设置 Bundle Identifier（如 com.yourname.papasburger）。
   - 设置 Minimum iOS Version（建议 iOS 12+）。

4. 点击 "Build" 并选择导出目录（Unity 会生成一个 Xcode 工程）。

5. 在 Xcode 中打开生成的 .xcodeproj 或 .xcworkspace，连接你的 Apple Developer 账户，设置签名（Signing & Capabilities）：
   - 选择合适的 Team
   - 设置 Provisioning Profile（自动管理通常可用）

6. 选择目标设备或 Generic iOS Device，点击 Run 或 Archive（用于上架）。

注意事项：
- 音频格式：建议在 iOS 下使用 .m4a（AAC）或 .wav；.ogg 在 iOS 上原生不支持。Unity 会在导出时做转换，但准备 .m4a 可以减少转换问题。
- 若使用插件或第三方 SDK，请确保它们兼容你的 Unity 版本和 iOS 平台。

如需我帮你把项目打包成 ZIP 或自动生成 Xcode 工程的示例，请告诉我。