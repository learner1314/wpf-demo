# 练习任务：构建一个“企业工作台”原型
	任务要求
		左侧菜单： 使用 ListBox 或 HandyControl 的 SideMenu。
		右侧内容： 根据菜单选择，动态切换显示“用户中心”页面和“系统设置”页面。
		技术要求：
		必须使用 ContentControl 进行页面挂载（这是 WPF 实现路由的主流方式）。
		必须通过 ViewModel 驱动切换（不要在后台写 if-else）。
		页面和 ViewModel 必须通过 DI 容器 注入。

# 实现步骤指南
	第一步：创建多个“分页面” (UserControl)
		在 WPF 中，子页面通常用 UserControl（用户控件）实现。
		新建 UserCenterView.xaml 和 SystemSettingsView.xaml。
		分别创建对应的 UserCenterViewModel 和 SystemSettingsViewModel。

	第二步：在 MainViewModel 中定义“当前页面”
		这是实现路由的关键。你需要一个属性来代表当前正在显示的 ViewModel。

	第三步：在 XAML 中配置 DataTemplate
		这相当于告诉 WPF：“如果看到某个 ViewModel，请自动用对应的 View 来渲染它”。
		在 MainWindow.xaml 的 Resources 中定义：

	第四步：使用 ContentControl 挂载
		在 MainWindow.xaml 的右侧区域放置挂载点：

	任务挑战：
		尝试在切换页面时，给 ContentControl 加上一个平滑过渡动画（HandyControl 的 TransitioningContentControl 可以一键实现）。