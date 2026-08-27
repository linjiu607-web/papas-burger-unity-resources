项目说明（中文）：

这个仓库包含一个最小的 Unity 示例脚本（Assets/Scripts/GameManager.cs），该脚本展示了：
- 随机生成订单
- 订单计时逻辑
- 简化的上菜判定（OnServeButton）

你需要在 Unity 编辑器中自行创建 UI 元素并把它们拖到脚本的 public 字段：
- orderText: 展示订单内容的 Text
- timerFill: 一个 Image，用作进度条（Fill Amount）
- scoreText: 显示得分的 Text

如何使用：
1. 新建 Unity 场景，创建 Canvas -> Text / Image 按需布局。
2. 创建一个空的 GameObject，命名为 GameManager，并把 Assets/Scripts/GameManager.cs 作为组件附加。
3. 配置 public 字段引用（拖拽 UI 元素）。
4. 运行场景并测试 "Serve" 按钮（绑定 GameManager.OnServeButton）。

如果你需要我把完整的 Unity 项目结构（含场景与预制体）上传（会比较大），我可以把压缩包上传到仓库的 Releases 或提供下载链接。