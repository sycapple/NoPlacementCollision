# No Placement Collision

用于 The Long Dark 与 MelonLoader 0.7.3 的独立模组。右键摆放物品和安全屋自定义模式摆放家具时，忽略物体、墙体和装饰物的碰撞重叠检测。

它不会绕过以下原版规则：

- 场景禁止摆放区域。
- 地板/墙面可摆放规则。
- 安全屋装饰数量上限。

## 构建

默认游戏目录为 `D:\SteamLibrary\steamapps\common\TheLongDark`。其他位置可通过属性覆盖：

```powershell
dotnet build .\NoPlacementCollision\NoPlacementCollision.csproj -c Release -p:TheLongDarkPath="E:\SteamLibrary\steamapps\common\TheLongDark"
```

将 `NoPlacementCollision\bin\Release\net6.0\NoPlacementCollision.dll` 放入游戏的 `Mods` 目录。

## 注意

允许物品互相穿插或穿入场景模型。移动或拾取其中一个物品时，游戏可能因物理系统而将其弹开；这属于预期的原版物理行为。
