# 焊接机上位机系统 · 项目简介

> 版本：V1.0.0（配置版本号 1.0.0）
> 技术栈：C# / .NET Framework 4.7.2 / WinForms + FreeSql（SQLite）+ S7.Net（西门子 S7）
> 工程位置：`3\WindowsFormsApp1.slnx`（Entity / Helper / WindowsFormsApp1 三个项目）
> 配套文档：`帮助文档.md`（使用与维护）、`页面框架使用说明.md`（框架细节）、`数据库设计说明.md`（表结构）、`PLC\DB块地址对照表.md`

---

## 一、项目定位

本系统是**焊接机产线的上位机监控与管理软件**，运行在产线工控机（Windows）上，向下通过西门子 S7 协议与 PLC 交换数据，向上为操作员、工艺工程师、设备管理员提供一套完整的看板、操作、统计与追溯界面。

它解决的核心问题是：把散落在 PLC、焊机、扫码枪、MES、云判服务里的数据，收拢到一个界面里，并让"谁在什么时候、用哪套工艺、焊了什么、焊得好不好、设备哪里快坏了"这条主线可查、可控、可追溯。

系统的一条设计主线是**配置驱动 + 页面单例**：

- 通讯参数、日志分类、窗口标题、DB 块号全部来自 `SettingsConfig.json`，代码里没有硬编码的 IP / 端口 / 目录名；
- 46 个页面（8 个一级 + 31 个二级 + 7 个设置分节）统一由 `FormFactory` 创建并缓存，同一页面全程序只有一份，来回切换不丢状态、不重复 new。

---

## 二、能力总览

| 模块     | 一级页面             | 子页面 | 主要能力                                                     |
| -------- | -------------------- | ------ | ------------------------------------------------------------ |
| 首页     | `HomePageUC`         | 8      | 通讯助手、产品与生产、设备报警记录、数据监控、配件管控、参数管控、时间明细、PHM 记录 |
| 实时监控 | `MonitionPageUC`     | 2      | 输入点位 / 输出点位卡片化监控，单路开关、周期采集、事件落库  |
| 手动操作 | `OpenrationPageUC`   | 5      | 机构点动、焊接机手动、压力曲线采集、Trace 追溯、SFC 过站     |
| 数据统计 | `DataPageUC`         | 9      | 产能、抛料、时间、OEE、治具、气缸、历史、视觉 CPK、节能      |
| 报警     | `AlarmPageUC`        | 5      | 当前报警、报警历史、TOP10、操作日志、报警导航（处理说明知识库） |
| 用户     | `UserPageUC`         | 2      | 账号与角色、登录、密码重置、指纹登记                         |
| 资料中心 | `IntroductionPageUC` | —      | 项目简介页 + 本地资料浏览（文本 / 图片 / PDF）、打印、查找、导出 |
| 系统设置 | `SettingPageUC`      | 7      | 通讯、位置速度、时间、工艺参数、膜号、上传、云智判           |

支撑这些界面的底层能力：

- **PLC 通讯**：S7.Net 封装为 `S7PlcHelper`，支持 DB 位 / 字节 / Int16 / UInt16 / Int32 / Real / String 读写，带超时、连续失败计数、断线检测；
- **数据库**：FreeSql + SQLite，33 张表 + 1 个报表视图，页面按需 `EnsureTable` 自动补表；
- **上位机 TCP 服务**：`TcpSocketHelper` 提供监听、广播、客户端计数，供外部系统下发指令；
- **MQTT**：`MqttHelper` 支持订阅 / 发布 / 遗嘱 / 自动重连，设置变更后按参数签名决定是否重连；
- **HTTP 上传**：`HttpsHelper` 统一超时、请求头、Token，供上传与云智判调用；
- **日志**：`LogHelper` 按分类、按日期落盘，11 个分类与界面日志页一一对应；
- **配置**：`SettingsConfigHelper` + `RuntimeSettings` 把 JSON 读成强类型快照，缺键自动补写。

---

## 三、技术架构

### 3.1 分层

```
┌──────────────────────────────────────────────────────────────┐
│  界面层  WindowsFormsApp1                                     │
│  MainForm（装配 + 调度 + 状态栏 + 生产状态机 + 权限落地）        │
│  8 个一级页 / 31 个二级页 / 7 个设置分节（全部 UserControl）    │
│  页面框架：FormFactory · SubPageBase · AppSession · MessageBus │
└───────────────┬──────────────────────────────────────────────┘
                │ 只调 Helper 的静态方法，不直接 new 通讯对象
┌───────────────▼──────────────────────────────────────────────┐
│  基础设施层  Helper                                           │
│  S7PlcHelper · TcpSocketHelper · MqttHelper · HttpsHelper     │
│  FreeSQLHelper · LogHelper · SettingsConfigHelper             │
│  RuntimeSettings · 文档/打印（Document / Print）              │
└───────────────┬──────────────────────────────────────────────┘
                │ 实体 + FreeSql 注解
┌───────────────▼──────────────────────────────────────────────┐
│  数据层  Entity                                               │
│  33 张表实体 + 1 个视图 + Enums（状态常量 / 角色等级）         │
└──────────────────────────────────────────────────────────────┘
```

### 3.2 技术栈

| 组件                              | 版本 / 说明                          |
| --------------------------------- | ------------------------------------ |
| .NET Framework                    | 4.7.2，WinForms                      |
| FreeSql / FreeSql.Provider.Sqlite | 3.5.312                              |
| System.Data.SQLite.Core           | 1.0.119                              |
| S7.Net（S7netplus）               | 0.20.0                               |
| MQTTnet                           | 4.3.7.1207                           |
| Newtonsoft.Json                   | 13.0.4                               |
| 图表                              | 全部 GDI+ 手绘，不依赖第三方图表控件 |

> `数据库设计说明.md` 里出现的 SqlSugar 示例属于早期方案；**当前代码实际使用 FreeSql**，实体用 `[Table(Name = "tb_xxx")]` 等 FreeSql 注解，请以本文件和代码为准。

### 3.3 启动主链路

`Program.Main` → `new MainForm()` → `OnLoad`：

1. `LoadSettingsSafe()` + `ApplyBaseSettings()`：读配置，落到窗口标题与 10 个日志分类；
2. `InitializePages()`：按 `TopPageTypes` / `SubPageTypes` 遍历创建 46 个页面单例；
3. `ApplyPermissions()`：按当前权限等级摆好导航按钮与三键；
4. `InitProtocols()`：**日志 → 数据库 → 设备台账 → 配置 → S7 → 上位机 TCP → TCP 事件 → HTTP → MQTT**（顺序不可调换，先有日志后面出错才有地方写，先有库才能读设备台账）；
5. `ShowPage(HomePage)`：显示首页；
6. `FitToWorkingArea()` + 状态定时器启动。

### 3.4 生产状态机

```
已停止 ──【开始】──► 连接中 ──成功──► 运行中 ──【中断】──► 已中断
   ▲                   │                  │                 │
   │                   └─失败/取消─┐      │◄──【继续】───────┘
   └────────【停止】───────────────┴──────┘
运行中 / 已中断 时 PLC 掉线 → 状态定时器发现 → 自动停机并弹窗
```

- 「中断」保持 PLC 连接，采集、报警、曲线继续，只停生产动作；
- 「停止」断开 PLC，设备状态回写"离线"；
- 连接中按「停止」＝取消本次连接，不弹错误框。

---

## 四、数据与通讯约定

### 4.1 PLC DB 块（与 `SettingsConfig.json`、`AlarmMap.json` 三方一致）

| DB    | 方向         | 用途                                                         |
| ----- | ------------ | ------------------------------------------------------------ |
| DB100 | 上位机 → PLC | 启动 / 停止 / 急停复位 / 参数下发请求 / 清报警；目标程序号、设定电流电压送丝焊速气流节拍 |
| DB101 | PLC → 上位机 | 12 个位报警 ALM001~ALM012、运行 / 待机 / 故障 / 下发完成、实测电流、水温、电压、送丝、焊速、气流、热输入、当班 OK/NG/打弧、程序号、报警代码 |
| DB102 | 上位机 → PLC | 工艺参数（配方下发目标）：配方号、版本、电流电压送丝焊速气流节拍 |
| DB103 | PLC → 上位机 | 12 个部件寿命计数（P01~P12），PHM 页健康度来源               |
| DB107 | 双向         | Trace 追溯联动                                               |
| DB109 | 双向         | 焊接机模组手动操作与状态互锁                                 |

改布局的固定顺序：**先改 `AlarmMap.json` → 再改 `05_plc_points.sql` → 最后改页面里的"生成预设"**，三处必须同时改。

### 4.2 数据库

- 文件：默认 exe 目录下 `3.db`（SQLite，路径可在设置页改为相对 / 绝对路径）；
- 表：33 张实体表 + 1 个视图 `v_weld_record`，覆盖权限、资产、工艺、生产、运行五组（气缸统计另有 `tb_cylinder_record`（采集端建）与 `tb_cylinder_maint`（页面自建）两张动态表）；
- 关键表：`tb_weld_record`（单次焊接结果）、`tb_alarm`（报警，PHM 预警也写这里）、`tb_plc_point`（点位配置）、`tb_part`（部件台账）、`tb_operate_log`（操作留痕）；
- 统计类表按小时一行：`tb_oee_hour_record`、`tb_time_stat_record`、`tb_material_scrap_record`、`tb_fixture_hour_record`、`tb_cylinder_*`、`tb_vision_cpk_record`、`tb_energy_saving_record`、`tb_stat_hour_record`。

### 4.3 配置与日志

- `SettingsConfig.json`：通讯、位置速度、时间、工艺参数、膜号、上传、云智判、系统设置；缺键自动按默认值补写；
- `AlarmMap.json`：PLC 报警点定义（位报警 / 数值越限 + 防抖秒数），报警页与"生成预设"共用；
- 日志：`Logs\<分类>\yyyyMMdd.log`，分类为 数据库 / PLC / TCP / MQTT / HTTP / 通讯 / 设置 / 设备 / 页面 / 生产（另有 System 兜底）。

---

## 五、权限模型

未登录时按**操作员（普通员工）**运行——能看数据、能启停、能确认报警，但进不了手动操作、系统设置与用户管理。

| 角色       | 等级 | 典型权限                       |
| ---------- | ---- | ------------------------------ |
| 操作员     | 1    | 查看数据、生产启停、报警确认   |
| 工艺工程师 | 2    | ＋手动操作、工艺参数编辑与下发 |
| 设备管理员 | 3    | ＋设备台账、通讯与系统设置     |
| 超级管理员 | 4    | ＋用户管理、指纹录入、系统维护 |

判定只在 `PermissionManager` 一处做，页面显示由 `FormFactory` 统一拦截，页面代码里不出现等级数字比较。

---

## 六、完成度与边界（V1.0.0）

| 状态                   | 内容                                                         |
| ---------------------- | ------------------------------------------------------------ |
| 已实现并落库           | 页面框架、权限、生产启停与状态栏、PLC 读写、SQLite 全表、报警闭环、统计 9 页、参数 / 配件 / PHM / 时间明细、用户与登录、资料中心、TCP / MQTT / HTTP 通道、配置热更新 |
| 已实现但数据为演示口径 | 数据统计 9 页支持"生成演示数据"写库，真实采集链路尚未全部接入；时间明细按焊接记录推算运行段，开动率取决于记录密度 |
| 半实现                 | VK 工单"完工"按计划数量回写（未逐件采集）；焊机 Modbus RTU、扫码枪仅落配置与属性，通讯驱动待接；MES 默认停用 |
| 未实现                 | 云智判结果回写的完整业务闭环、上传离线补传队列的界面化配置、指纹硬件驱动 |

这些边界在 `帮助文档.md` 的"常见问题"与各页面说明里都有对应提示，避免现场把演示数据当真实产量。

---

## 七、目录结构

```
C#\3
├─ 3\WindowsFormsApp1.slnx          解决方案（Entity / Helper / WindowsFormsApp1）
├─ 3\WindowsFormsApp1\              主程序
│  ├─ MainForm.cs                   装配层 + 调度层（2864 行，按 region 分区）
│  ├─ FormFactory.cs                页面单例工厂（创建 / 缓存 / 权限拦截）
│  ├─ Framework\                    IPage / PageBase / SubPageBase / AppSession / MessageBus / PermissionManager
│  ├─ HomePages\  MonitoringPages\  OperationPages\  DataPages\  AlarmPages\  UserPages\
│  ├─ SettingPages\  IntroductionPages\
│  ├─ SettingsConfig.json           运行参数（复制到输出目录）
│  └─ AlarmMap.json                 报警点映射（复制到输出目录）
├─ 3\Helper\                        通讯 / 数据库 / 日志 / 配置 / 文档打印
├─ 3\Entity\                        FreeSql 实体与枚举
├─ FreeSql\Database\                01_schema / 02_seed / 03_migrate / 04_preset_data / 05_plc_points
├─ PLC\                             DB 块 SCL 与地址对照表
├─ FreeSql\Communication\           S7 轮询 / 配方下发 / 焊接会话参考实现
└─ *.png                            各页面运行截图
```

---

## 八、文档索引

| 文档                               | 用途                                                       |
| ---------------------------------- | ---------------------------------------------------------- |
| `项目简介.md`                      | 本文件：定位、架构、能力、边界                             |
| `帮助文档.md`                      | 现场使用与维护手册：部署、界面、操作、配置、排障、二次开发 |
| `页面框架使用说明.md`              | 页面单例、生命周期、窗口尺寸与设计器坑位                   |
| `数据库设计说明.md`                | 表结构、字段取舍、SQL 脚本执行顺序                         |
| `PLC\DB块地址对照表.md`            | DB100~DB103 偏移与含义                                     |
| `FreeSql\FreeSQLHelper使用说明.md` | 数据访问层 API                                             |

---

**一句话总结**：这是一套"配置驱动、页面单例、协议分层"的焊接机上位机，界面覆盖从产品建档、配方下发、工单执行，到产量统计、报警闭环、部件健康管理的完整链路；当前版本以 PLC 实时数据 + SQLite 全量落库为骨架，统计类页面的真实采集接入是下一阶段的主要工作。




<img width="446" height="307" alt="CylinderStatisticsUC-保养设置" src="https://github.com/user-attachments/assets/447bcba0-cfe2-4ab0-a045-3e9ac63d92fa" />
<img width="1200" height="700" alt="CylinderStatisticsUC-界面预览" src="https://github.com/user-attachments/assets/09d34021-26f3-4d19-99df-815ff55204ed" />
<img width="446" height="307" alt="CylinderStatisticsUC-保养设置" src="https://github.com/user-attachments/assets/2f2457f3-187c-4e3d-b0f1-05740f976ab5" />
<img width="1200" height="700" alt="OEEChartUC-界面预览" src="https://github.com/user-attachments/assets/b9a46c3d-7155-4d7a-a19c-6ca92284c2be" />
<img width="1080" height="759" alt="OEE记录页-布局校验" src="https://github.com/user-attachments/assets/dbe5bd8b-1b4b-4a2d-a8b0-b5a28dfcadc1" />
<img width="1293" height="777" alt="通讯助手-最大化" src="https://github.com/user-attachments/assets/838f39ec-5f36-4187-a986-2ac3bea40c9b" />
<img width="1200" height="700" alt="示例-用户信息页" src="https://github.com/user-attachments/assets/c0461796-1d60-48bb-8a19-5cfccaca2046" />
<img width="1080" height="759" alt="首页-通讯助手" src="https://github.com/user-attachments/assets/a7b7ba53-aa06-4dd4-8ef0-4fab6adceda5" />
<img width="1080" height="759" alt="VK主页面-产品与生产" src="https://github.com/user-attachments/assets/0cbf7320-36bc-42e5-8723-d531ee3f40f2" />
<img width="1220" height="1048" alt="TimeDetailUC-界面预览" src="https://github.com/user-attachments/assets/f1cae79e-401f-4fa8-b8e3-8310e2c634e3" />
<img width="1200" height="700" alt="TimeStatisticsUC-故障排序" src="https://github.com/user-attachments/assets/91b07d49-1684-4987-a022-f9e0a3697663" />
<img width="1200" height="700" alt="MaterialScrapStatisticsUC-界面预览" src="https://github.com/user-attachments/assets/4bcefd46-3b76-4c57-bfcd-84dfbe209a16" />










