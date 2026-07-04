# dotnet CLI 速查表

> 常用命令快速参考

---

## 项目管理

### 创建项目

```bash
# 创建控制台应用
dotnet new console -n MyApp

# 创建类库
dotnet new classlib -n MyLib

# 创建解决方案
dotnet new sln -n MySolution

# 将项目添加到解决方案
dotnet sln add MyApp/MyApp.csproj

# 查看所有可用模板
dotnet new list
```

### 项目操作

```bash
# 进入项目目录
cd MyApp

# 还原依赖包
dotnet restore

# 清理编译产物
dotnet clean

# 删除项目（手动）
rm -rf MyApp
```

---

## 编译和运行

### 编译

```bash
# 编译项目
dotnet build

# 编译为 Release 模式
dotnet build -c Release

# 编译并指定输出目录
dotnet build -o ./output

# 编译解决方案
dotnet build MySolution.sln
```

### 运行

```bash
# 编译并运行
dotnet run

# 运行指定项目
dotnet run --project MyApp

# 传递参数给程序
dotnet run -- arg1 arg2

# 运行已编译的 DLL
dotnet MyApp/bin/Debug/net8.0/MyApp.dll
```

---

## 发布

### 发布项目

```bash
# 发布（默认 Release 模式）
dotnet publish

# 发布为 Release 模式
dotnet publish -c Release

# 发布到指定目录
dotnet publish -o ./publish

# 发布为单文件可执行程序
dotnet publish -c Release -r win-x64 --self-contained
dotnet publish -c Release -r osx-x64 --self-contained
dotnet publish -c Release -r linux-x64 --self-contained

# 发布为依赖框架的应用（需要安装 .NET 运行时）
dotnet publish -c Release --self-contained false
```

### 运行时标识符 (RID)

| 平台 | RID |
|------|-----|
| Windows 64位 | win-x64 |
| Windows 32位 | win-x86 |
| Windows ARM | win-arm64 |
| macOS 64位 | osx-x64 |
| macOS ARM (M1+) | osx-arm64 |
| Linux 64位 | linux-x64 |
| Linux ARM | linux-arm64 |

---

## 包管理

### NuGet 包

```bash
# 添加包
dotnet add package Newtonsoft.Json
dotnet add package NUnit

# 添加指定版本
dotnet add package Newtonsoft.Json --version 13.0.3

# 移除包
dotnet remove package Newtonsoft.Json

# 列出所有包
dotnet list package

# 检查过期的包
dotnet list package --outdated

# 恢复包
dotnet restore
```

### 常用 NuGet 包

| 包名 | 用途 |
|------|------|
| `Newtonsoft.Json` | JSON 序列化 |
| `System.Text.Json` | JSON 序列化（内置） |
| `Dapper` | 轻量 ORM |
| `EntityFrameworkCore` | ORM 框架 |
| `xUnit` | 测试框架 |
| `NUnit` | 测试框架 |
| `Moq` | Mock 框架 |
| `Serilog` | 日志框架 |
| `AutoMapper` | 对象映射 |

---

## 测试

### 运行测试

```bash
# 运行所有测试
dotnet test

# 运行指定项目的测试
dotnet test MyApp.Tests

# 运行并显示详细输出
dotnet test -v normal

# 运行并生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"

# 运行特定测试
dotnet test --filter "FullyQualifiedName~MyTestClass"
```

---

## 工具

### 全局工具

```bash
# 安装全局工具
dotnet tool install -g dotnet-format
dotnet tool install -g dotnet-ef

# 列出已安装的工具
dotnet tool list -g

# 更新工具
dotnet tool update -g dotnet-format

# 卸载工具
dotnet tool uninstall -g dotnet-format
```

### 常用工具

| 工具 | 安装命令 | 用途 |
|------|----------|------|
| `dotnet-format` | `dotnet tool install -g dotnet-format` | 代码格式化 |
| `dotnet-ef` | `dotnet tool install -g dotnet-ef` | Entity Framework CLI |
| `dotnet-watch` | 内置 | 文件监视并重新编译 |

---

## Entity Framework Core

### 数据库迁移

```bash
# 安装 EF CLI
dotnet tool install -g dotnet-ef

# 创建迁移
dotnet ef migrations add InitialCreate

# 更新数据库
dotnet ef database update

# 回滚迁移
dotnet ef database update PreviousMigration

# 删除数据库
dotnet ef database drop

# 生成 SQL 脚本
dotnet ef migrations script
```

---

## 项目结构

### 标准目录结构

```
MyApp/
├── MyApp.sln                 # 解决方案文件
├── src/
│   ├── MyApp/               # 主项目
│   │   ├── MyApp.csproj     # 项目文件
│   │   ├── Program.cs       # 入口点
│   │   ├── Models/          # 数据模型
│   │   ├── Services/        # 服务层
│   │   └── Controllers/     # 控制器
│   └── MyApp.Core/          # 核心库
│       └── MyApp.Core.csproj
├── tests/
│   └── MyApp.Tests/         # 测试项目
│       └── MyApp.Tests.csproj
└── docs/                    # 文档
```

### .csproj 文件示例

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>MyApp</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  </ItemGroup>

</Project>
```

---

## 常用快捷键 (VS Code)

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+Shift+B` | 运行生成任务 |
| `F5` | 启动调试 |
| `Ctrl+F5` | 运行（不调试） |
| `F9` | 切换断点 |
| `F10` | 单步跳过 |
| `F11` | 单步进入 |
| `Shift+F11` | 单步跳出 |
| `Ctrl+Shift+P` | 命令面板 |
| `Ctrl+`` | 打开终端 |

---

## 环境变量

```bash
# 查看 .NET 版本
dotnet --version

# 查看已安装的 SDK
dotnet --list-sdks

# 查看已安装的运行时
dotnet --list-runtimes

# 查看 .NET 信息
dotnet --info

# 设置环境变量（Linux/macOS）
export DOTNET_CLI_TELEMETRY_OPTOUT=1  # 禁用遥测
export ASPNETCORE_ENVIRONMENT=Development  # 设置环境
```

---

## 故障排除

### 常见问题

```bash
# 清理并重新构建
dotnet clean && dotnet build

# 删除 bin/obj 目录
rm -rf bin obj

# 重新还原包
dotnet restore --force

# 清理 NuGet 缓存
dotnet nuget locals all --clear

# 检查项目文件
dotnet msbuild -t:ValidateProject
```

### 日志和诊断

```bash
# 详细编译输出
dotnet build -v detailed

# 诊断级别输出
dotnet build -v diagnostic

# 查看项目依赖
dotnet list MyApp.csproj reference

# 检查包依赖树
dotnet list package --include-transitive
```

---

## 参考资源

- [.NET CLI 官方文档](https://docs.microsoft.com/en-us/dotnet/core/tools/)
- [NuGet 包浏览器](https://www.nuget.org/)
- [.NET API 浏览器](https://docs.microsoft.com/en-us/dotnet/api/)
