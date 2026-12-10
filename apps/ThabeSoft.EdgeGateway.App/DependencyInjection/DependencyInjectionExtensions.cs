using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using SukiUI.Dialogs;
using SukiUI.Toasts;
using ThabeSoft.EdgeGateway.App.Common;
using ThabeSoft.EdgeGateway.App.Features;
using ThabeSoft.EdgeGateway.App.Features.Dashboard;
using ThabeSoft.EdgeGateway.App.Features.Gateway;
using ThabeSoft.EdgeGateway.App.Features.Topology;
using ThabeSoft.EdgeGateway.App.Services;

namespace ThabeSoft.EdgeGateway.App.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加视图模块
        /// </summary>
        public IServiceCollection AddEdgeGatewayApp()
        {
            // Services
            descriptors.AddSingleton<NavigationService>();
            descriptors.AddSingleton<ISukiToastManager, SukiToastManager>();
            descriptors.AddSingleton<ISukiDialogManager, SukiDialogManager>();


            // Views
            descriptors.AddSingleton<Common.ViewLocator>();
            descriptors.AddSingleton<ViewFactory>();


            /*---- ViewModes ----*/
            // Gateway
            descriptors.AddSingleton<GatewayViewModel>();

            // Shell
            descriptors.AddViewMapping<MainWindow, MainWindowViewModel>(ServiceLifetime.Singleton);
            descriptors.AddSingleton<INavigationHost>(sp => sp.GetRequiredService<MainWindowViewModel>());
            // Dashboard
            descriptors.AddViewMapping<DashboardView, DashboardViewModel>(ServiceLifetime.Singleton);
            // Topology
            descriptors.AddSingleton<TopologyMenuViewModel>();
            descriptors.AddViewMapping<TopologyView, TopologyViewModel>(ServiceLifetime.Singleton);
            descriptors.AddViewMapping<AddPortView, AddPortViewModel>(ServiceLifetime.Transient);


            return descriptors;
        }

        internal IServiceCollection AddViewMapping<TView, TViewModel>(ServiceLifetime lifetime)
            where TView : IDataContextProvider, new()
            where TViewModel : ObservableObject
        {
            var viewModelType = typeof(TViewModel);

            // 视图模型
            descriptors.Add(ServiceDescriptor.Describe(viewModelType, viewModelType, lifetime));

            // 页面视图模型
            if (viewModelType.IsAssignableTo(typeof(PageViewModel)))
            {
                descriptors.Add(ServiceDescriptor.Describe(typeof(PageViewModel), sp => sp.GetRequiredService(viewModelType), lifetime));
            }

            // 视图-模型映射
            return descriptors.AddSingleton(ViewMapping.Create<TView, TViewModel>());
        }
    }
}