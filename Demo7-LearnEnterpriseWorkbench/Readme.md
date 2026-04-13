# Demo7-LearnEnterpriseWorkbench

## 项目定位

在 `Demo6-LearnWorkbench` 基础上升级为更贴近企业项目的工作台骨架：

- 保留原有能力：左侧导航、右侧动态挂载、DataTemplate 视图映射、DI 注入、过渡动画。
- 重点优化：从“少量页面可用”演进为“页面增多仍可维护”的导航架构。

---

## 当前实现（已落地）

1. **导航服务解耦**
   - `Services/INavigationService.cs`
   - `Services/NavigationService.cs`
   - 使用 `pageKey -> ViewModel` 注册与导航，支持缓存策略。

2. **菜单配置化**
   - `Models/NavMenuItem.cs`
   - `MainViewModel` 提供：
     - `ObservableCollection<NavMenuItem> Menus`
     - `NavMenuItem? SelectedMenu`
   - 页面切换由 `SelectedMenu` 变化自动触发，不再在 XAML 写死多条命令。

3. **页面映射与挂载**
   - `MainWindow.xaml` 中使用 `DataTemplate DataType` 把 VM 自动映射到 View。
   - 右侧使用 `hc:TransitioningContentControl` 绑定 `CurrentChildView`。

4. **可扩展验证（新增第三页）**
   - 新增 `OperationDashboardViewModel` + `OperationDashboardView`。
   - 仅新增注册和菜单项即可完成接入，无需修改导航主流程。

5. **目录规范统一（企业分层）**
   - `Models/ViewModels/*`：页面 VM
   - `Models/*`：轻量数据模型（如 `NavMenuItem`）
   - `Views/Pages/*`：页面视图（`UserControl`）
   - `Services/*`：导航/业务服务
   - `Resources/Templates/*`：全局 DataTemplate 映射

6. **工程规范统一**
   - 新增 `.editorconfig`，统一 `LF` 行尾、UTF-8 编码和缩进规则，减少跨环境格式噪音。

---

## 关键文件

- `App.xaml.cs`：DI 注册、导航键注册
- `Models/ViewModels/MainViewModel.cs`：菜单驱动导航、当前页面状态
- `Services/NavigationService.cs`：页面实例创建与缓存
- `MainWindow.xaml`：菜单布局与过渡动画挂载点
- `Resources/Templates/ViewTemplates.xaml`：ViewModel -> View 映射模板

---

## 扩展新页面步骤（企业实践）

1. 新增页面 VM：`Models/ViewModels/YourPageViewModel.cs`
2. 新增页面 View：`Views/Pages/YourPageView.xaml` + code-behind
3. 在 `App.xaml.cs` 注册：
   - `services.AddTransient<YourPageViewModel>();`
   - `navigation.Register<YourPageViewModel>("your-page-key");`
4. 在 `MainViewModel.Menus` 增加菜单项：
   - `new NavMenuItem { Title = "你的页面", PageKey = "your-page-key" }`
5. 在 `Resources/Templates/ViewTemplates.xaml` 添加 DataTemplate：
   - `DataType={x:Type vm:YourPageViewModel}` -> `<local:YourPageView />`

---

## 验收标准（Done Definition）

- [x] 能在菜单中切换至少两个页面
- [x] `MainViewModel` 不再直接持有所有子页面 VM 实例字段
- [x] 新增第三个页面时，不需要修改现有导航主流程代码（仅新增注册与菜单项）
- [x] 全项目命名空间与项目名统一为 Demo7
- [x] `dotnet build` 无错误

---

## 备注

- 当前左侧采用 `ListBox + Menus`，便于数据驱动与扩展。
- 若需要保持 `HandyControl SideMenu` 外观，可在 View 层做样式替换，导航逻辑无需变更。
