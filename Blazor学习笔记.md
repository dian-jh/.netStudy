# Blazor托管模型

[微软官方教程](https://learn.microsoft.com/zh-cn/aspnet/core/blazor/hosting-models?view=aspnetcore-10.0)

在这个教程中，我希望可以了解到下面三个问题的答案：

1. Blazor组件在哪里运行
2. UI更新是怎么传到浏览器的
3. 浏览器和服务器如何通信



无论使用哪种托管模式，生成Razor组件的方式都是相同的，相同的Razor组件可以在任何托管模型下使用



## Blazor Server

在服务器上执行组件

UI更新、事件处理和Javascript调用通过SignalR连接使用WebSocket 协议进行处理



**优缺点忘记了可以查看官方教程，有很详细的说明，这里不细说了，以下类似**

## Blazor WebAssembly

在浏览器中使用基于WebAssembly 的 .NET 运行时来运行组件客户端

组件将在浏览器UI线程中直接执行

## Blazor Hybrid

这个有关移动、桌面和Web多端之间共享的现有组件

Blazor Hybrid 应用包括 .NET MAUI、WPF 和 Windows 窗体框架应用

这个可以在有兴趣之后再去了解