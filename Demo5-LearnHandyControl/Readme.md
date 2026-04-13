# 阶段五：认识 UI 框架
	在WPF开发中，选择一个合适的UI框架可以极大提升开发效率和软件外观度。目前主流的开源框架主要分为美化增强型、现代风格型和国内标杆型。

# 操作步骤
	1. 安装 NuGet 包
		在你的项目中搜索并安装：HandyControl

	2. 在 App.xaml 中引入资源
		就像在 HTML 中引入 CSS 文件一样，你需要在 App.xaml 中声明框架的样式字典

	3. 在 MainWindow.xaml 中美化界面
		你可以直接使用 HandyControl 提供的高级控件（如带 Icon 的输入框、带 Loading 状态的按钮等）。
		首先在 Window 标签添加命名空间：xmlns:hc="https://github.io"

	4. 关键技巧：如何“复制”样式
		这是进阶最快的方法：
		下载 HandyControl 源码或 Demo 运行程序。
		在 Demo 程序中看到喜欢的控件，点击 "View Code"。
		直接把它的 XAML 复制粘贴到你的项目中。

# 以下是几个最受欢迎的WPF UI框架对比：
	1.主流开源UI框架对比
		框架名称 				设计风格			主要特点																			适合场景
		HandyControl			综合现代感			社群内部标杆完善。重写了几乎所有原有风格，提供80+自定义控制项，文件且有中文支持。	追求高颜值、需要丰富的自定义控制项、国内专案。
		MaterialDesignInXaml	Google Material		全球最流行。完美实现Material Design规范，动画精美，社群极其活跃。					喜欢Android/Google风格、需要跨平台一致性视觉效果。
		MahApps.Metro			Windows Metro		经典且稳定。集中于侧边栏、背包按钮等薄层化布局，适合构建传统管理系统。				工业控制、企业内部管理系统、追求旧专案升级的稳定性。
		WPF UI					Windows 11 Fluent	目前最现代。完全遵循Win11流畅设计，包含云母（Mica）等特效，体验接近Win11应用。		开发 Windows 11 风格的现代工具软件、需要明显的感觉。
		ModernWpf				Windows 10/11		轻量化。主要目的是让WPF应用看起来像WinUI的原生UWP应用，代码入侵性小。				快速给现有的 WPF 更换一个现代皮肤，根本就不是代码。

	2.深度对比分析
		开发体验（DX）：
			HandyControl提供了一个非常精美的Demo展示方案，开发者可以直接复制XAML代码，对中文开发者产生极大的喜爱。
			MaterialDesign虽然强大，但自定义主题颜色和修改细节样式有时比较复杂。
		景观风格：
			如果你想要微软的感觉，创建WPF UI。
			如果你想要极简且专业，首选MahApps.Metro。
			如果你追求最佳灵动与活力的选择，MaterialDesign就是。
		控制项丰富度：
			HandyControl在控制项数量上占优（如：图纸条、穿梭框、步骤条等），省去了很多手写自定义控制项的时间。
	
	3.补充：收费框架（企业级）
		如果您的专案预算充足且需要最大限度的性能（如考虑大数据量表格、复杂图表），通常会会以下付费框架：
		DevExpress / Telerik：提供极其强大的数据处理能力和技术支持，但授权费用也同样。
		SciChart：专为高性能数据可视化设计，适合金融或科学仪器领

