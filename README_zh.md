[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# 工业生产监控与质量管理系统

Industrial Monitor & QMS 是一个面向工业制造场景的桌面端管理系统，采用 **C# WPF + Golang echo + PostgreSQL** 架构。

---

## 功能概览
### 客户端

- 首页导航
- 用户登录
- 用户工作台
- 生产计划与工单管理界面
- 设备状态、运行时间及故障记录展示
- 实时设备监控
  - 温度
  - 压力
  - 电流
  - 电压
  - 功率
  - 负载
  - 转速
  - 流量
  - 模拟告警
- 质量检验数据与缺陷统计
- 物料库存、入库、领料和追溯展示
- 生产数据、OEE、成本及能源分析
- 生产趋势与质量控制 CSV 报表导出

### 服务端

- PostgreSQL 数据库连接
- GORM 自动迁移
- 用户注册
- 用户登录
- 密码 BCrypt 加密
- 用户启停状态验证
- API 健康检查
- 演示数据初始化


## 技术栈
### 客户端

- Windows
- .NET 9
- WPF
- ReactiveUI
- ReactiveUI.WPF
- WPF-UI
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Http
- System.Reactive

### 服务端

- Go 1.25.4
- Echo v5
- GORM
- PostgreSQL Driver
- godotenv
- BCrypt

### 数据库

- PostgreSQL 17.11或更高

---

## 项目结构

```text
industrial-monitor-and-qms/
├── industrial-monitor-and-qms.sln
├── LICENSE
├── myclient/                        # WPF 桌面客户端
│   ├── App.xaml
│   ├── App.xaml.cs                  # 依赖注入、路由与视图注册
│   ├── ViewModels/                  # ReactiveUI ViewModel
│   ├── Views/
│   │   ├── Components/              # 顶栏、侧边栏等公共组件
│   │   └── Modules/                 # 各业务功能页面
│   └── myclient.csproj
└── myserver/                        # Go 后端服务
    ├── config/                      # 环境变量配置
    ├── controllers/                 # HTTP 控制器
    ├── db/                          # 数据库连接与迁移
    ├── models/                      # GORM 数据模型
    ├── routes/                      # API 路由
    ├── scripts/                     # 数据库初始化脚本
    ├── main.go
    ├── go.mod
    └── .env
```

项目部署
1. 克隆项目
```shell
git clone <repository-url>
cd industrial-monitor-and-qms
```
2. 创建 PostgreSQL 数据库
```shell
CREATE DATABASE industrial_monitor_and_qms_data;
```
3. 配置服务端环境变量
在 myserver 目录中创建或修改 .env：
```shell
DB_HOST=localhost
DB_PORT=5432
DB_USER=your_username
DB_PASSWORD=your_password
DB_NAME=industrial_monitor_and_qms_data
DB_SSLMODE=disable

DB_MAX_IDLE_CONNS=10
DB_MAX_OPEN_CONNS=100
DB_CONN_MAX_LIFETIME=3600
```
4. 初始化数据库
```shell
cd myserver
go run .\scripts\init_data.go
```

5. 启动 Golang 服务端
在 myserver 目录运行：
```shell
go run .
```

6. 启动 WPF 客户端
```shell
cd my .\myclient
dotnet restore
dotnet build
dotnet run
```

## 许可协议

本项目为开源项目，遵循 **Apache 2.0** 许可协议。

## 作者与致谢

Author: Junliang Li    
Email: 940747544@qq.com