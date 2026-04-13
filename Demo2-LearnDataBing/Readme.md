# 阶段二实操练习：数据驱动的名片编辑器
	练习目标：
	彻底理解 DataContext（类似 Web 中的 Model）。
	掌握 INotifyPropertyChanged（让 UI 知道后端数据变了）。
	掌握 TwoWay（双向）绑定。

# 实现步骤说明
	## 第一步：准备数据模型（The Model）
		在你的项目里新建一个类 UserInfo.cs。注意，在 CS 中，如果属性变了要通知 UI，必须实现一个接口。

	## 第二步：挂载 DataContext
		在 MainWindow.xaml.cs (后置代码) 中，初始化这个对象并赋给窗体。
		BS 思维对照： 这相当于在 Controller 里 return View(model)。

	## 第三步：在 XAML 中“连线”（Binding）
		修改你阶段一画好的 UI。删掉 Text="xxx" 这种硬编码，改用 {Binding}。

# 本次练习的三个核心感悟点：
	自动同步： 你会发现，你在 TextBox 里每输入一个字母，上面的 TextBlock 会即时更新。这在 Web 开发里通常需要复杂的 JS 逻辑（如 Vue 的 v-model），但在 WPF 中只需一行 Binding。
	没有“提交”按钮： 在 BS 开发中，你习惯了点“保存”才把数据发给后端。在 CS 的 DataContext 模式下，数据是实时驻留内存并在前后端同步的。
	弱化控件 ID： 你会发现你几乎不再给控件起名字（x:Name="txtName"），因为你操作的是对象属性，而不是控件本身。

# 任务挑战：
	尝试在 UserInfo 类中增加一个 Level (int 类型) 属性，并在界面上用一个 Slider（滑动条）来控制它。看看滑动条移动时，数字是否跟着变？

# 练习总结：
	## UpdateSourceTrigger 的作用
		在 WPF 绑定里，数据有两个方向：
		Target → Source：界面上的值写回数据源（例如把 TextBox 的文字同步到 ViewModel 的属性）。
		UpdateSourceTrigger 决定的是：在什么时机 把 Target（控件） 的当前值 更新到 Source（绑定的属性）。
		
		常用取值
		值				含义
		Default			用各属性的默认值。例如 TextBox.Text 默认一般是 LostFocus。
		PropertyChanged	值一变就更新（输入过程中持续同步），适合需要即时反映的场合。
		LostFocus		控件失去焦点时再写回 Source，减少更新次数。
		Explicit		只有你调用 BindingExpression.UpdateSource() 时才更新，用于“点保存再提交”这类场景。

	## WPF Slider 本质是「在一个连续区间里选一个数值」，核心是 Minimum / Maximum / Value，其余属性多半是在管步进、刻度、方向、是否对齐刻度等体验。
		数值范围与当前值
		属性		作用
		Minimum		滑块在最左（或最下）一端时对应的数值，默认常为 0。
		Maximum		滑块在最右（或最上）一端时对应的数值。
		Value		当前选中的数；通常用 {Binding ... Mode=TwoWay} 和模型字段同步。
		
		键盘 / 点击时的步进
		属性		作用
		SmallChange	按方向键、或点小箭头时，每次增减的幅度。
		LargeChange	点滑轨上「拇指」两侧空白区域时，一次跳动的幅度（大步进）。
		
		刻度与「对齐刻度」
		属性			作用
		TickFrequency	刻度之间的间隔（和 TickPlacement 一起用时才画出来；只设频率不一定会显示刻度，还要看 TickPlacement）。
		TickPlacement	刻度画在哪：None（默认，不画）、TopLeft、BottomRight、Both。
		Ticks			手动指定一组刻度位置（比 TickFrequency 更细）。
		IsSnapToTickEnabled	为 true 时，Value 会吸附到刻度上，拖起来一格一格跳；false 则可在 Minimum～Maximum 间连续取值。
		
		方向与是否可用
		属性		作用
		Orientation	Horizontal（默认）或 Vertical。
		IsDirectionReversed	为 true 时最小值在右、最大值在左（水平时）。
		IsEnabled	是否可操作；false 时变灰且不能拖。
		
		和绑定相关（你 demo 里用到的）
		属性 / 绑定参数	作用
		Value + TwoWay	拖动写回数据源，数据源改也会更新滑块。
		UpdateSourceTrigger=PropertyChanged	拖动过程中持续把新值推给 Source；若用默认的 LostFocus，要松手/失焦才写回，和「实时跟着变」的需求不符。
		补充：Slider.Value 的类型
		Value 在 WPF 里是 double。你绑定到 int 的 Level 时，运行时会做数值转换；若需要严格整数步进，可配合 IsSnapToTickEnabled 和合适的刻度，或在模型里对 set 做 Clamp/取整。
		如果你愿意，我可以只针对你 MainWindow.xaml 里那一段 Slider，逐行对照说明每个已写属性的效果。