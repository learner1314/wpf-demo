# Demo8-LearnPrism

本仓库是 **Prism.Unity + WPF** 演示项目，业务界面基于 [Demo7-LearnEnterpriseWorkbench]项目 改造

## 技术点总结
	Xaml引入命令空间：xmlns:prism="http://prismlibrary.com/"
	IOC: unity + Prism 内置容器抽象（IContainerRegistry）
	VM: 继承 Prism.Mvvm 的 BindableBase，支持属性变更通知
	属性：手动定义属性，并实现 SetProperty(ref field, value) 来触发通知；也可用 [ObservableProperty] 等特性（需要额外 NuGet 包支持）。
	属性校验：实现 INotifyDataErrorInfo 接口，或使用 Prism 的 ValidationBase 来支持数据验证和错误通知。
	命令：手动定义命令 DelegateCommand（同步）/ DelegateCommand<T>（带参数）
			监听某属性控制CanExecute, SearchCommand = new DelegateCommand(Execute, CanExecute).ObservesProperty(() => IsBusy); // 自动联动
			组合命令 CompositeCommand，支持多个子命令注册，执行时会依次调用所有子命令的 Execute。
				例如：CompositeCommand SaveAllCommand = new CompositeCommand(); 
					  SaveAllCommand.RegisterCommand(SaveCustomerCommand); 
					  SaveAllCommand.RegisterCommand(SaveOrderCommand);
					  执行 SaveAllCommand.Execute(null) 时，会按注册顺序执行
			自定义一个异步命令 AsyncDelegateCommand / AsyncDelegateCommand<T> ，内部执行异步方法并在执行期间禁用命令（防止重入）,对标CommunityToolkit.Mvvm的 [RelayCommand] async 方法生成的命令行为
	视图模型绑定： 
		Xmal配置：prism:ViewModelLocator.AutoWireViewModel="True"
		VM绑定方式：
			约定绑定（ViewModelLocator）
			手动绑定 ViewModelLocationProvider.Register<TView, TViewModel>()
	模块化：IModule + IModuleCatalog
		定义模块（IModule 实现类）
		注册模块（ModuleCatalog.AddModule<ModuleType>()）
			protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
			{
				moduleCatalog.AddModule<WorkbenchModule>();
			}
	区域导航： RegionManager + RequestNavigate
		Xaml定义区域描点 <ContentControl prism:RegionManager.RegionName="MainRegion" />
		注册导航（RegisterForNavigation<TView, TViewModel>()），内部会自动完成视图与视图模型的关联
		请求导航 regionManager.RequestNavigate("MainRegion", "ViewName") ,需业务类构造注入 IRegionManager regionManager
	事件聚合器：IEventAggregator + PubSubEvent<T>
		定义事件 PubSubEvent<T>（如 ThemeChangedEvent : PubSubEvent<string>）
		发布事件 eventAggregator.GetEvent<ThemeChangedEvent>().Publish("Dark") ，需业务类构造注入 IEventAggregator eventAggregator
		订阅事件 eventAggregator.GetEvent<ThemeChangedEvent>().Subscribe(OnThemeChanged)，需业务类构造注入 IEventAggregator eventAggregator
		取消订阅 eventAggregator.GetEvent<ThemeChangedEvent>().Unsubscribe(OnThemeChanged)，通常在 ViewModel 离开时取消订阅以避免内存泄漏
	对话框服务：IDialogService + RegisterDialog + ShowDialog
		本质也是 UserControl,可以手动注册 RegisterDialog<TView, TViewModel>()
		执行打开弹窗 _dialogService.ShowDialog(nameof(AboutDialog), parameters: null, _ => { });，需业务类构造注入 IDialogService _dialogService
		Show 和 ShowDialog 的区别：ShowDialog 是模态弹窗，会阻塞调用线程直到弹窗关闭；Show 是非模态弹窗，调用后立即返回，弹窗独立存在。

## Prism 核心功能

### 1. 应用程序引导与依赖注入

- 通过 `PrismApplication` 等入口统一完成启动、容器注册与模块加载。
- 与 **依赖注入容器**（如 DryIoc、Unity、Microsoft.Extensions.DependencyInjection）集成，由容器解析视图、ViewModel 与服务，便于单元测试与替换实现。

### 2. 模块化（Modularity）

- **模块（IModule）**：将功能拆成独立程序集或逻辑单元，按需加载。
- **模块目录（ModuleCatalog）**：声明模块依赖与加载顺序，支持代码配置、配置文件或目录扫描等方式。

### 3. 区域（Regions）

- **RegionManager**：在 Shell 或父视图中定义具名 **区域**，在运行时向区域注入/切换 **视图**，实现 UI 组合与布局复用。
- 支持区域导航、区域上下文等，适合主从布局、选项卡、内容区等场景。

### 4. 导航（Navigation）

- 基于 URI 或类型的 **区域导航**，可在导航时传递参数，并支持确认、Journal（前进/后退）等能力（具体行为依平台与版本而定）。
- 将导航逻辑从视图代码中抽离，便于测试与复用。

### 5. 命令（Commands）

- **DelegateCommand** / **CompositeCommand**：在 ViewModel 中声明式绑定命令，支持 `CanExecute`、组合多个子命令等，替代大量 `RelayCommand` 自写样板代码。

### 6. 事件聚合器（Event Aggregator）

- **IEventAggregator** 提供 **发布-订阅** 通信，降低 ViewModel、模块之间的直接引用，适合跨模块消息、松耦合协作。

### 7. 对话框服务（Dialog Service）

- 统一的 **对话框/弹窗** 抽象（如注册对话框视图与 ViewModel），便于模态/非模态展示与结果回传，减少窗口代码重复。

### 8. ViewModel 与视图关联

- **ViewModelLocator** 等约定或显式注册方式，将 **View 与 ViewModel** 绑定，支持设计时数据与运行时解析策略。

---

以上能力共同支撑：**模块化拆分、可测试的 MVVM、可组合 UI、松耦合通信与导航**，适合中大型 WPF 客户端架构。

---