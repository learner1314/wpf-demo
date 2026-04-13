# 阶段四：引入 DI 容器与服务调用
	目标： 像写 ASP.NET Core 一样，把业务逻辑解耦到 Service 层，并注入到 ViewModel。

# 操作步骤
	## 第一步：安装熟悉的 NuGet 包
		安装微软官方的 DI 包：
		Microsoft.Extensions.DependencyInjection

	## 第二步：定义服务接口（Web 程序员的日常）
		新建一个 IDataService.cs 及其实现类：

	## 第三步：在 App.xaml.cs 中配置容器
		这是 WPF 的入口。我们要在这里搭建容器并接管 MainWindow 的启动。
		(注意：需要删除 App.xaml 中的 StartupUri="MainWindow.xaml" 属性，否则会启动两次。)

	## 第四步：在 ViewModel 中构造函数注入
		现在，你可以像写 Controller 一样写 ViewModel 了：
