# 阶段三：MVVM 进阶 —— 彻底干掉后置代码 (Code-behind)
	这一阶段，我们将引入现代化工具包，让你写 WPF 像写 Web 后端一样规范、清爽。
	1. 核心武器：CommunityToolkit.Mvvm
	这是微软官方目前最推荐的工具包，它利用 C# 的 Source Generators（源码生成器） 技术，能帮你自动写掉那些烦人的 INotifyPropertyChanged 模板代码。
	2. 实战任务：实现一个“用户搜索与加载”功能
	我们将模拟一个 Web 场景：点击搜索按钮 -> 显示加载中 -> 获取数据并展示。

# 操作步骤：
	## 第一步：安装 NuGet 包
		在项目中搜索并安装：CommunityToolkit.Mvvm。

	## 第二步：创建 ViewModel（使用新特性）
		新建 MainViewModel.cs。你会发现，现在定义属性只需要加个特性：

	## 第三步：在 XAML 中绑定命令
		修改你的按钮，不再使用 Click，而是使用 Command

# 练习总结：
	1、为什么点「搜索」后按钮会置灰？
		Button 的 IsEnabled 会跟 ICommand.CanExecute 联动：为 false 时按钮会禁用（看起来就是置灰）。
		你给异步方法加了 [RelayCommand]。工具包生成的 SearchCommand 在执行 SearchAsync 整段异步过程期间，一般会认为「命令正在执行」，此时 CanExecute 为 false，于是按钮暂时禁用，避免用户连点触发多次搜索。
		这是 MVVM Toolkit 对异步 RelayCommand 的默认行为（防止重入、重复请求），不是 WPF 自己随便加的魔法。
	2、为什么是 SearchCommand，又能对应到 SearchAsync？怎么匹配的？
		这不是靠「字符串猜方法名」，而是 编译期源代码生成：
		你在 MainViewModel 里写：[RelayCommand] private async Task SearchAsync() { ... }
		生成器会根据 方法名 生成一个 命令属性，命名规则大致是：
		去掉异步后缀 Async（若有）
		再加上后缀 Command
		所以 SearchAsync → 属性名 SearchCommand。
		你在 XAML 里写 Command="{Binding SearchCommand}"，绑定的是 ViewModel 上这个生成出来的属性；该属性内部再去调用 SearchAsync。
		也就是说：SearchCommand 是「命令入口」，SearchAsync 是「真正执行逻辑」，二者在生成代码里被连在一起，不是运行时按名字反射随便找的。
		（若方法叫 Foo，一般会得到 FooCommand；带 Async 会按规则剥掉再拼 Command。）
	3、IsIndeterminate 的作用？
		在 ProgressBar 上：
		IsIndeterminate="True"：不确定进度——只显示「在干活」的动画（条在动），不表示完成了百分之多少。
		False：按 Value / Minimum / Maximum 显示确定比例。
		你的场景是「等 2 秒模拟请求」，没有具体百分比，用 不确定进度 很合适。
	4、IsBusy 已经是 bool，为什么还要转换器？
		因为 ProgressBar.Visibility 的类型是 Visibility 枚举（Visible / Collapsed / Hidden），不是 bool。
		绑定写的是：
		Visibility="{Binding IsBusy, Converter={StaticResource BoolToVisConverter}}"
		这里需要 bool → Visibility 的映射；BooleanToVisibilityConverter 就是做这件事的（true→Visible，false→Collapsed 等）。
		若不用转换器，就要么改绑定的目标类型（例如用 Style + DataTrigger），要么在 VM 里再做一个 Visibility 属性——你当前示例选的是 转换器，最直接。
	5、手写代码里用 SearchKey、SearchCommand，字段/属性「还没写」编辑器怎么还能检查？XAML 又怎么认识？
		核心就一句：这些成员不是手写的，是「源代码生成」在编译/分析阶段加进同一个 partial 类型里的
		用 纯 VS 写 C# 时：持续分析主要在 devenv.exe（及少量 Service Hub 子进程）里；真正编译时更容易额外看到 MSBuild、VBCSCompiler。
		没有义务、也通常 看不到 一个叫 Roslyn 的单独进程名——Roslyn 是 VS 里用的技术栈名称，不是任务管理器里的标准进程名