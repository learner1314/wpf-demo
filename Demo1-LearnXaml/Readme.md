# 练习目标
	构建一个类似 Web 端侧边栏或用户信息卡的 UI，要求：
	使用 Grid 划分大区域。
	使用 StackPanel 处理局部垂直排列。
	使用 Border 实现圆角和阴影（这是 BS 开发最常用的视觉手段）。
	使用静态资源（StaticResource）统一定义颜色。

# 实现步骤说明
	## 第一步：定义全局颜色资源
		在 BS 中你会写 CSS 变量，在 WPF 中我们写在 Window.Resources 里。
		知识点： 资源字典、颜色与画刷。
		在 MainWindow.xaml 的 <Window> 标签下方加入：
			<Window.Resources>
				<!-- 定义主色调和背景色，类似 CSS Variable -->
				<SolidColorBrush x:Key="PrimaryColor" Color="#673AB7"/>
				<SolidColorBrush x:Key="SecondaryTextColor" Color="#757575"/>
				<DropShadowEffect x:Key="CommonShadow" BlurRadius="10" ShadowDepth="2" Opacity="0.2"/>
			</Window.Resources>

	## 第二步：设计基础布局 (Grid)
		WPF 的 Grid 极其强大，建议将其视为 HTML 的 Display: Grid。
		知识点： ColumnDefinitions, RowDefinitions, 星号(*)比例布局。
		在 <Grid> 中划分区域：
			<Grid Background="#F5F5F5">
				<Grid.ColumnDefinitions>
					<ColumnDefinition Width="200"/> <!-- 左侧固定宽度 -->
					<ColumnDefinition Width="*"/>   <!-- 右侧自适应 -->
				</Grid.ColumnDefinitions>
    
				<!-- 我们先在左侧放一个 Border 容器 -->
			</Grid>
			
	## 第三步：使用 Border 实现圆角卡片
		BS 程序员最习惯 border-radius，在 WPF 里这由 Border 控件负责。
		知识点： CornerRadius, Child 元素唯一性。
		在第一个 Grid 列中添加：
			<Border Grid.Column="0" 
                Background="White" 
                CornerRadius="15" 
                Margin="20" 
                Effect="{StaticResource CommonShadow}">
            <!-- 内部只能放一个子元素，所以我们嵌套一个 StackPanel -->
            <StackPanel Margin="15">
                <!-- 放置头像占位 -->
                <Ellipse Width="80" Height="80" Fill="{StaticResource PrimaryColor}" HorizontalAlignment="Center"/>
        
                <!-- 放置文字 -->
                <TextBlock Text="高级 .NET 开发" 
                           FontWeight="Bold" FontSize="16" 
                           HorizontalAlignment="Center" Margin="0,15,0,5"/>
        
                <TextBlock Text="已上线: 124 天" 
                           Foreground="{StaticResource SecondaryTextColor}" 
                           HorizontalAlignment="Center"/>
        
                <!-- 分割线 -->
                <Separator Margin="0,20"/>
        
                <!-- 按钮 -->
                <Button Content="查看详情" 
                        Background="{StaticResource PrimaryColor}" 
                        Foreground="White" 
                        Height="35">
                    <Button.Resources>
                        <!-- 局部修改 Button 的圆角需要改 Template，初期可以直接用简单的样式 -->
                        <Style TargetType="Border">
                            <Setter Property="CornerRadius" Value="5"/>
                        </Style>
                    </Button.Resources>
                </Button>
            </StackPanel>
        </Border>

# 实操后的关键理解点（对比 BS）
    Grid 的行列索引： 控件通过 Grid.Row="0" 这种附加属性来决定自己在哪个格子。如果不写，默认都是 0。
    对齐方式： HorizontalAlignment="Center" 相当于 margin: 0 auto 或 text-align: center。
    内边距与外边距： Margin 在 WPF 里有四个值（左,上,右,下），例如 Margin="10,20,10,20"。
    星号布局 (*)： Width="*" 相当于 flex: 1。如果是 2*，表示占 2 份比例。

# 课后作业建议
    尝试在右侧的 Grid.Column="1" 区域添加一个 WrapPanel（类似 Flex-wrap），
    并在里面放 4 个小的正方形颜色块。