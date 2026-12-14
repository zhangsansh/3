#region 使用示例
/*
// 1) 程序启动时初始化一次（Form1 / Program.Main）
string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "3.db");
FreeSQLHelper.Init("Data Source=" + dbFile, DataType.Sqlite, autoSync: false,
    logSql: sql => LogHelper.Info("[SQL] " + sql));      // logSql 可省略，省略则不打 SQL

// 2) 新增：要自增主键就用 InsertAndGetId
long recordId = FreeSQLHelper.InsertAndGetId(record);
FreeSQLHelper.InsertBatch(curveList);                     // 曲线批量插入，别在采样回调里逐条写

// 3) 修改：只改一列（推荐，不会覆盖别人刚改的其它列）
FreeSQLHelper.UpdateField<Alarm, AlarmStatus>(a => a.Id == id, a => a.Status, AlarmStatus.Confirmed);

// 4) 删除
FreeSQLHelper.Delete<WeldCurve>(curveId);                                 // 按主键值
FreeSQLHelper.Delete<WeldCurve>(c => c.RecordId == recordId);             // 按条件

// 5) 查询
var today = DateTime.Now.ToString("yyyy-MM-dd");
var list = FreeSQLHelper.GetList<WeldRecord>(r => r.StartTime.StartsWith(today), r => r.StartTime, asc: false);
var one = FreeSQLHelper.GetById<Alarm>(alarmId);

// 6) 分页（PageResult 带总页数、是否有上下页）
PageResult<VWeldRecord> page = FreeSQLHelper.Page<VWeldRecord>(1, 30, v => v.Result == WeldResult.Ng,
    v => v.StartTime, asc: false);
dgv.DataSource = page.Items;

// 7) 连接查询
var rows = FreeSQLHelper.LeftJoin<Recipe, Product, object>(
    (r, p) => r.ProductId == p.Id,
    (r, p) => r.Status == RecipeStatus.Enabled,
    (r, p) => new { r.RecipeCode, r.RecipeName, p.ProductName });

// 8) 事务：抛异常自动回滚
bool ok = FreeSQLHelper.Transaction(() =>
{
    record.Id = (int)FreeSQLHelper.InsertAndGetId(record);
    FreeSQLHelper.InsertBatch(curves);
}, ex => LogHelper.Error(ex, "保存焊接记录失败"));
*/
#endregion
using FreeSql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Helper
{
    /// <summary>
    /// FreeSql 帮助类（.NET Framework 4.7.2 + FreeSql 3.5.x）
    ///
    /// 只封装"每个界面都要写一遍"的增删改查、分页、联查、事务；
    /// 复杂查询（分组统计、子查询、IncludeMany 带条件、动态条件）直接用
    /// <see cref="Instance"/> 或 <see cref="Select{T}"/> 继续链式写，本类不挡路。
    ///
    /// IFreeSql 本身线程安全：采集线程写库、UI 线程查询共用一个实例即可，不需要自己加锁。
    /// </summary>
    public static class FreeSQLHelper
    {
        private static readonly object InitLock = new object();
        private static IFreeSql _fsql;

        #region 初始化

        /// <summary>
        /// 初始化（程序启动执行一次）。重复调用会先释放旧实例再重建，便于切换数据库。
        /// </summary>
        /// <param name="connStr">连接串，SQLite 形如 "Data Source=D:\xx\3.db"</param>
        /// <param name="dbType">数据库类型，默认 SQLite</param>
        /// <param name="autoSync">是否自动同步实体结构到库；生产环境保持 false，结构以脚本为准</param>
        /// <param name="logSql">SQL 日志回调，传 LogHelper.Info 即可把 SQL 落到日志文件；为 null 不记录</param>
        public static void Init(string connStr, DataType dbType = DataType.Sqlite,
            bool autoSync = false, Action<string> logSql = null)
        {
            if (string.IsNullOrWhiteSpace(connStr))
                throw new ArgumentException("连接字符串不能为空", "connStr");

            lock (InitLock)
            {
                if (_fsql != null)
                {
                    try { _fsql.Dispose(); }
                    catch { /* 旧实例释放失败不影响新实例创建 */ }
                    _fsql = null;
                }

                var builder = new FreeSqlBuilder()
                    .UseConnectionString(dbType, connStr)
                    .UseAutoSyncStructure(autoSync);

                if (logSql != null)
                    builder = builder.UseMonitorCommand(cmd => logSql(cmd.CommandText));

                _fsql = builder.Build();
            }
        }

        /// <summary>
        /// 用指定连接串做一次轻量连通性测试，不替换当前全局实例，
        /// 设置页「测试连接」用。测试成功后返回 null，失败返回错误描述。
        /// </summary>
        /// <param name="connStr">连接串，SQLite 形如 "Data Source=D:\xx\3.db;Default Timeout=15"</param>
        /// <param name="dbType">数据库类型，默认 SQLite</param>
        public static string TestConnection(string connStr, DataType dbType = DataType.Sqlite)
        {
            if (string.IsNullOrWhiteSpace(connStr)) return "连接字符串为空";

            IFreeSql probe = null;
            try
            {
                probe = new FreeSqlBuilder()
                    .UseConnectionString(dbType, connStr)
                    .UseAutoSyncStructure(false)
                    .Build();

                // SQLite / MySQL / SQL Server 都支持 select 1 这种最小探测
                probe.Ado.ExecuteScalar("select 1");
                return null;
            }
            catch (Exception ex)
            {
                return ex.GetType().Name + "：" + ex.Message;
            }
            finally
            {
                if (probe != null)
                {
                    try { probe.Dispose(); }
                    catch { /* 探测实例释放失败不影响结果 */ }
                }
            }
        }

        /// <summary>是否已初始化</summary>
        public static bool IsInitialized
        {
            get { return _fsql != null; }
        }

        /// <summary>全局唯一 ORM 实例，未初始化时抛异常</summary>
        public static IFreeSql Instance
        {
            get
            {
                var db = _fsql;
                if (db == null)
                    throw new InvalidOperationException("请先调用 FreeSQLHelper.Init 完成初始化！");
                return db;
            }
        }

        /// <summary>单表查询入口，等价于 Instance.Select&lt;T&gt;()，用于本类没封装的链式查询</summary>
        public static ISelect<T> Select<T>() where T : class
        {
            return Instance.Select<T>();
        }

        /// <summary>两表查询入口，配合 LeftJoin/InnerJoin 使用，可自行 OrderBy</summary>
        public static ISelect<T1, T2> Select<T1, T2>() where T1 : class where T2 : class
        {
            return Instance.Select<T1, T2>();
        }

        #endregion

        #region 表结构自检（只建缺失的表，绝不重建已有表）

        /// <summary>取实体对应的数据库表名（读 [Table(Name=...)]，没标注就用类名）</summary>
        public static string GetTableName(Type entityType)
        {
            if (entityType == null) throw new ArgumentNullException("entityType");

            var attr = entityType.GetCustomAttributes(typeof(FreeSql.DataAnnotations.TableAttribute), false)
                                 .FirstOrDefault() as FreeSql.DataAnnotations.TableAttribute;
            return attr != null && !string.IsNullOrWhiteSpace(attr.Name) ? attr.Name : entityType.Name;
        }

        /// <summary>表（或视图）是否已存在。SQLite 查 sqlite_master，其它库用 select 试一次。</summary>
        public static bool TableExists(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return false;

            var db = _fsql;
            if (db == null) return false;

            try
            {
                // SQLite / MySQL / SQL Server 通用写法；SQLite 会把 sqlite_master 当系统表查
                object n = db.Ado.ExecuteScalar(
                    "select count(1) from sqlite_master where name = @name", new { name = tableName });
                return Convert.ToInt32(n) > 0;
            }
            catch
            {
                // 非 SQLite 的库没有 sqlite_master，退回“能不能 select 出行”判断
                try
                {
                    db.Ado.ExecuteScalar("select 1 from " + tableName + " where 1 = 0");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// 只在该表不存在时才建表，返回是否真的建了。
        /// 这样既能在全新库上把表补齐，又不会去重建线上已有的表——
        /// 重建（SQLite 走“建临时表 → 拷贝 → 删旧表 → 改名”）一旦库里有视图、
        /// 触发器或外键引用这张表，删旧表就会报错中断，还会把数据留在 _FreeSqlTmp_ 里。
        /// </summary>
        public static bool EnsureTable<T>() where T : class
        {
            return EnsureTable(typeof(T));
        }

        /// <summary>同上，按 Type 版本，便于在数组里批量调用</summary>
        public static bool EnsureTable(Type entityType)
        {
            if (entityType == null) throw new ArgumentNullException("entityType");

            var db = _fsql;
            if (db == null) return false;

            string tableName = GetTableName(entityType);
            if (TableExists(tableName)) return false;

            // 上次中断留下的临时表会挡住新建（同名表已存在的判断会错乱），先清掉
            try
            {
                db.Ado.ExecuteNonQuery("drop table if exists _FreeSqlTmp_" + tableName);
            }
            catch
            {
                // 临时表清理失败不致命，继续尝试建表
            }

            db.CodeFirst.SyncStructure(entityType);
            return true;
        }

        /// <summary>批量补齐缺失的表（传实体类型；已存在的一个都不动）</summary>
        public static int EnsureTables(params Type[] entityTypes)
        {
            if (entityTypes == null || entityTypes.Length == 0) return 0;

            int created = 0;
            foreach (var type in entityTypes)
            {
                if (type == null) continue;
                try
                {
                    if (EnsureTable(type)) created++;
                }
                catch (Exception ex)
                {
                    // 单张表失败不影响其它表，调用方决定是否记日志
                    throw new InvalidOperationException("建表失败（" + GetTableName(type) + "）：" + ex.Message, ex);
                }
            }
            return created;
        }

        #endregion

        #region 新增

        /// <summary>
        /// 插入一条，返回影响行数（正常为 1）。
        /// 需要自增主键请用 <see cref="InsertAndGetId{T}"/>。
        /// </summary>
        public static int Insert<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Insert<T>(entity).ExecuteAffrows();
        }

        /// <summary>
        /// 插入一条并返回自增主键（long）。表没有自增主键时返回 0。
        /// 注意：不会回填 entity 的主键属性，需要主键请接返回值。
        /// </summary>
        public static long InsertAndGetId<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Insert<T>(entity).ExecuteIdentity();
        }

        /// <summary>
        /// 批量插入，返回影响行数。空集合返回 0（不会拼出非法 SQL）。
        /// 曲线、日志这类成批数据必须走这里，比循环单条快一个量级。
        /// </summary>
        public static int InsertBatch<T>(IEnumerable<T> list) where T : class
        {
            if (list == null) return 0;
            var items = list as ICollection<T> ?? list.ToList();
            if (items.Count == 0) return 0;
            return Instance.Insert<T>().AppendData(items).ExecuteAffrows();
        }

        public static Task<int> InsertAsync<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Insert<T>(entity).ExecuteAffrowsAsync();
        }

        public static Task<long> InsertAndGetIdAsync<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Insert<T>(entity).ExecuteIdentityAsync();
        }

        #endregion

        #region 修改

        /// <summary>
        /// 按主键整行回写（UPDATE 全部列），返回影响行数。
        /// 返回 0 说明主键没命中或没写进去，务必检查，不要当成功。
        /// 注意：不要用 Db.Update&lt;T&gt;(entity)，FreeSql 3.5.312 该重载不生成 SQL、静默返回 0。
        /// </summary>
        public static int Update<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Update<T>().SetSource(entity).ExecuteAffrows();
        }

        /// <summary>
        /// 按条件整行回写：where 命中的行全部覆盖成 entity 的值。
        /// 未赋值的列会被写成 null / 0，批量改状态建议用 <see cref="UpdateField{T,TValue}"/>。
        /// </summary>
        public static int UpdateWhere<T>(T entity, Expression<Func<T, bool>> where) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (where == null) throw new ArgumentNullException("where");
            return Instance.Update<T>().SetSource(entity).Where(where).ExecuteAffrows();
        }

        /// <summary>
        /// 定点改一列，只更新该字段，不影响别人刚改的其它列，返回影响行数。
        /// 例：UpdateField&lt;Alarm, AlarmStatus&gt;(a =&gt; a.Id == id, a =&gt; a.Status, AlarmStatus.Confirmed);
        /// </summary>
        public static int UpdateField<T, TValue>(Expression<Func<T, bool>> where,
            Expression<Func<T, TValue>> field, TValue value) where T : class
        {
            if (where == null) throw new ArgumentNullException("where");
            if (field == null) throw new ArgumentNullException("field");
            return Instance.Update<T>().Set(field, value).Where(where).ExecuteAffrows();
        }

        /// <summary>
        /// 按表达式整行更新（setExp 里写要改的列，例如 a =&gt; new Alarm { Status = ... }）。
        /// 与 UpdateWhere 的区别是只更新 setExp 里出现的列，保留原实体行为。
        /// </summary>
        public static int Update<T>(Expression<Func<T, bool>> where, Expression<Func<T, T>> setExp) where T : class
        {
            if (where == null) throw new ArgumentNullException("where");
            if (setExp == null) throw new ArgumentNullException("setExp");
            return Instance.Update<T>().Set(setExp).Where(where).ExecuteAffrows();
        }

        public static Task<int> UpdateAsync<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Update<T>().SetSource(entity).ExecuteAffrowsAsync();
        }

        #endregion

        #region 删除

        /// <summary>
        /// 按主键值删除，返回影响行数。例：Delete&lt;WeldCurve&gt;(curveId);
        /// </summary>
        public static int DeleteById<T>(object id) where T : class
        {
            if (id == null) throw new ArgumentNullException("id");
            return Instance.Delete<T>(id).ExecuteAffrows();
        }

        /// <summary>
        /// 按实体删除（用实体主键作为条件），返回影响行数。实体主键未赋值时会抛异常。
        /// </summary>
        public static int Delete<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Delete<T>(entity).ExecuteAffrows();
        }

        /// <summary>按条件删除，返回影响行数。删除前建议先 Count 确认命中条数</summary>
        public static int Delete<T>(Expression<Func<T, bool>> where) where T : class
        {
            if (where == null) throw new ArgumentNullException("where");
            return Instance.Delete<T>().Where(where).ExecuteAffrows();
        }

        public static Task<int> DeleteAsync<T>(T entity) where T : class
        {
            if (entity == null) throw new ArgumentNullException("entity");
            return Instance.Delete<T>(entity).ExecuteAffrowsAsync();
        }

        #endregion

        #region 基础查询

        /// <summary>按主键取一条，查不到返回 null。主键值类型要与实体主键一致（int 主键别传 "1"）</summary>
        public static T GetById<T>(object id) where T : class
        {
            if (id == null) throw new ArgumentNullException("id");
            return Instance.Select<T>().WhereDynamic(id).First();
        }

        public static Task<T> GetByIdAsync<T>(object id) where T : class
        {
            if (id == null) throw new ArgumentNullException("id");
            return Instance.Select<T>().WhereDynamic(id).FirstAsync();
        }

        /// <summary>按条件取第一条，查不到返回 null</summary>
        public static T First<T>(Expression<Func<T, bool>> where) where T : class
        {
            if (where == null) throw new ArgumentNullException("where");
            return Instance.Select<T>().Where(where).First();
        }

        /// <summary>按条件取列表，where 传 null 即全部</summary>
        public static List<T> GetList<T>(Expression<Func<T, bool>> where = null) where T : class
        {
            return BuildQuery(where, null, true).ToList();
        }

        /// <summary>
        /// 按条件取列表并排序。asc = false 为倒序（列表页一般都用倒序取最新）。
        /// 例：GetList&lt;WeldRecord&gt;(r =&gt; r.Result == WeldResult.Ng, r =&gt; r.StartTime, false)
        /// </summary>
        public static List<T> GetList<T>(Expression<Func<T, bool>> where,
            Expression<Func<T, object>> orderBy, bool asc = true) where T : class
        {
            return BuildQuery(where, orderBy, asc).ToList();
        }

        public static Task<List<T>> GetListAsync<T>(Expression<Func<T, bool>> where = null) where T : class
        {
            return BuildQuery(where, null, true).ToListAsync();
        }

        /// <summary>
        /// 取前 N 条（最新报警、待处理工单）。asc 默认 false，即倒序取最新。
        /// </summary>
        public static List<T> Top<T>(int count, Expression<Func<T, bool>> where = null,
            Expression<Func<T, object>> orderBy = null, bool asc = false) where T : class
        {
            if (count <= 0) return new List<T>();
            return BuildQuery(where, orderBy, asc).Limit(count).ToList();
        }

        /// <summary>条件计数，where 传 null 即全表行数</summary>
        public static long Count<T>(Expression<Func<T, bool>> where = null) where T : class
        {
            var q = Instance.Select<T>();
            if (where != null) q = q.Where(where);
            return q.Count();
        }

        public static Task<long> CountAsync<T>(Expression<Func<T, bool>> where = null) where T : class
        {
            var q = Instance.Select<T>();
            if (where != null) q = q.Where(where);
            return q.CountAsync();
        }

        /// <summary>是否存在，走 LIMIT 1，比 Count &gt; 0 省一次全表统计</summary>
        public static bool Exists<T>(Expression<Func<T, bool>> where) where T : class
        {
            if (where == null) throw new ArgumentNullException("where");
            return Instance.Select<T>().Where(where).Any();
        }

        /// <summary>组装"条件 + 排序"的单表查询，供本类内部复用</summary>
        private static ISelect<T> BuildQuery<T>(Expression<Func<T, bool>> where,
            Expression<Func<T, object>> orderBy, bool asc) where T : class
        {
            var q = Instance.Select<T>();
            if (where != null) q = q.Where(where);
            if (orderBy != null)
                q = asc ? q.OrderBy(orderBy) : q.OrderByDescending(orderBy);
            return q;
        }

        #endregion

        #region 分页

        /// <summary>
        /// 单表/视图分页，pageIndex 从 1 开始。返回 <see cref="PageResult{T}"/>，
        /// 直接拿 Items 绑表格、Total/TotalPages 显示页码。
        ///
        /// orderBy 强烈建议必填：不排序时数据库返回顺序没有保证，翻页会出现重复行或漏行。
        /// 例：Page&lt;VWeldRecord&gt;(1, 30, v =&gt; v.Result == WeldResult.Ng, v =&gt; v.StartTime, false)
        /// </summary>
        public static PageResult<T> Page<T>(int pageIndex, int pageSize,
            Expression<Func<T, bool>> where = null,
            Expression<Func<T, object>> orderBy = null,
            bool asc = true) where T : class
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 1000) pageSize = 1000;   // 防手抖传 100000 把界面拖死

            var q = BuildQuery(where, orderBy, asc);

            var total = q.Count();
            var items = total == 0 ? new List<T>() : q.Page(pageIndex, pageSize).ToList();
            return new PageResult<T>(pageIndex, pageSize, total, items);
        }

        /// <summary>
        /// 兼容旧调用：返回 Tuple&lt;总行数, 当前页数据&gt;。
        /// 新代码请用 <see cref="Page{T}"/>，还能拿到总页数、是否有上下页。
        /// </summary>
        [Obsolete("请改用 Page<T>()，可直接获得总页数、是否有上下页")]
        public static Tuple<long, List<T>> PageList<T>(
            int pageIndex, int pageSize,
            Expression<Func<T, bool>> where = null,
            Expression<Func<T, object>> orderBy = null,
            bool asc = true) where T : class
        {
            var result = Page(pageIndex, pageSize, where, orderBy, asc);
            return Tuple.Create(result.Total, result.Items);
        }

        #endregion

        #region 连接查询

        /// <summary>
        /// 取列表并顺带查回一个导航属性（多对一），一次 JOIN 查完，避免循环里逐条补查。
        /// 例：GetListInclude&lt;WeldTask, Product&gt;(t =&gt; t.Status == TaskStatus.Running, t =&gt; t.Product)
        /// </summary>
        public static List<T> GetListInclude<T, TNav>(Expression<Func<T, bool>> where,
            Expression<Func<T, TNav>> navigation) where T : class where TNav : class
        {
            if (navigation == null) throw new ArgumentNullException("navigation");
            var q = Instance.Select<T>();
            if (where != null) q = q.Where(where);
            return q.Include(navigation).ToList();
        }

        /// <summary>
        /// 取列表并加载一对多子集合（如 Recipe.Params、WeldRecord.Curves）。
        /// 例：GetListIncludeMany&lt;Recipe, RecipeParam&gt;(r =&gt; r.Status == RecipeStatus.Enabled, r =&gt; r.Params)
        /// </summary>
        public static List<T> GetListIncludeMany<T, TNav>(Expression<Func<T, bool>> where,
            Expression<Func<T, IEnumerable<TNav>>> navigation) where T : class where TNav : class
        {
            if (navigation == null) throw new ArgumentNullException("navigation");
            var q = Instance.Select<T>();
            if (where != null) q = q.Where(where);
            return q.IncludeMany(navigation).ToList();
        }

        /// <summary>
        /// INNER JOIN 两表并投影，返回 List。whereExp 传 null 表示不加过滤条件。
        /// 需要排序/分页时用 <see cref="Select{T1,T2}"/> 自行链式写。
        /// </summary>
        public static List<TResult> InnerJoin<T1, T2, TResult>(
            Expression<Func<T1, T2, bool>> on,
            Expression<Func<T1, T2, bool>> whereExp,
            Expression<Func<T1, T2, TResult>> selector)
            where T1 : class
            where T2 : class
        {
            return JoinCore(on, whereExp, selector, true);
        }

        /// <summary>
        /// LEFT JOIN 两表并投影，返回 List。投影用匿名类型时 TResult 写 object 即可。
        /// 例：LeftJoin&lt;Recipe, Product, object&gt;((r,p) =&gt; r.ProductId == p.Id, null,
        ///        (r,p) =&gt; new { r.RecipeCode, p.ProductName })
        /// </summary>
        public static List<TResult> LeftJoin<T1, T2, TResult>(
            Expression<Func<T1, T2, bool>> on,
            Expression<Func<T1, T2, bool>> whereExp,
            Expression<Func<T1, T2, TResult>> selector)
            where T1 : class
            where T2 : class
        {
            return JoinCore(on, whereExp, selector, false);
        }

        private static List<TResult> JoinCore<T1, T2, TResult>(
            Expression<Func<T1, T2, bool>> on,
            Expression<Func<T1, T2, bool>> whereExp,
            Expression<Func<T1, T2, TResult>> selector,
            bool innerJoin) where T1 : class where T2 : class
        {
            if (on == null) throw new ArgumentNullException("on");
            if (selector == null) throw new ArgumentNullException("selector");

            var q = innerJoin
                ? Instance.Select<T1, T2>().InnerJoin(on)
                : Instance.Select<T1, T2>().LeftJoin(on);

            if (whereExp != null) q = q.Where(whereExp);
            return q.ToList(selector);
        }

        #endregion

        #region 事务

        /// <summary>
        /// 同步事务：委托内的所有 FreeSql 操作自动挂到同一事务，抛异常自动回滚。
        /// 返回 true 表示已提交；false 表示已回滚（异常通过 onError 回调带出，建议在那里写日志）。
        ///
        /// 约束：不要在事务里 Task.Run 开新线程、也不要调用本类的 *Async 方法（跨线程命令不在本事务内）；
        /// 不要把串口/PLC 通讯、长耗时计算放进事务，SQLite 写事务会锁库。
        /// </summary>
        public static bool Transaction(Action action, Action<Exception> onError = null)
        {
            if (action == null) throw new ArgumentNullException("action");

            try
            {
                Instance.Ado.Transaction(action);
                return true;
            }
            catch (Exception ex)
            {
                if (onError != null) onError(ex);
                return false;
            }
        }

        /// <summary>同步事务，异常直接抛出（需要精确区分失败原因时用它，别用返回 bool 的重载）</summary>
        public static void ExecuteTransaction(Action action)
        {
            if (action == null) throw new ArgumentNullException("action");
            Instance.Ado.Transaction(action);
        }

        /// <summary>同步事务并返回值，用于"插入后返回主键"这类场景</summary>
        public static T ExecuteTransaction<T>(Func<T> func)
        {
            if (func == null) throw new ArgumentNullException("func");

            var result = default(T);
            Instance.Ado.Transaction(() => { result = func(); });
            return result;
        }

        #endregion

        #region 原生 SQL

        /// <summary>原生查询映射成实体列表（列名与属性名对应即可）</summary>
        public static List<T> QuerySql<T>(string sql, object parms = null) where T : class
        {
            if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL 不能为空", "sql");
            return Instance.Ado.Query<T>(sql, parms);
        }

        /// <summary>原生查询成 DataTable，导出 Excel / DataGridView 直接绑定最省事</summary>
        public static DataTable QueryTable(string sql, object parms = null)
        {
            if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL 不能为空", "sql");
            return Instance.Ado.ExecuteDataTable(sql, parms);
        }

        /// <summary>执行增删改 SQL，返回影响行数</summary>
        public static int ExecuteSql(string sql, object parms = null)
        {
            if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL 不能为空", "sql");
            return Instance.Ado.ExecuteNonQuery(sql, parms);
        }

        /// <summary>取单值（COUNT、EXISTS、MAX 等），返回 object，空结果返回 null</summary>
        public static object ExecuteScalar(string sql, object parms = null)
        {
            if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL 不能为空", "sql");
            return Instance.Ado.ExecuteScalar(sql, parms);
        }

        /// <summary>取单值并转成指定类型，空结果返回 default(T)</summary>
        public static T ExecuteScalar<T>(string sql, object parms = null)
        {
            var value = ExecuteScalar(sql, parms);
            if (value == null || value == DBNull.Value) return default(T);
            return (T)Convert.ChangeType(value, typeof(T));
        }

        #endregion
    }

    /// <summary>
    /// 分页结果。Items 永不为 null（无数据时是空列表），可直接绑 DataGridView。
    /// </summary>
    public class PageResult<T>
    {
        public PageResult(int pageIndex, int pageSize, long total, List<T> items)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Total = total;
            Items = items ?? new List<T>();
        }

        /// <summary>当前页码，从 1 开始</summary>
        public int PageIndex { get; private set; }

        /// <summary>每页条数</summary>
        public int PageSize { get; private set; }

        /// <summary>总行数（不是总页数）</summary>
        public long Total { get; private set; }

        /// <summary>当前页数据</summary>
        public List<T> Items { get; private set; }

        /// <summary>总页数</summary>
        public int TotalPages
        {
            get { return PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize); }
        }

        /// <summary>是否还有上一页</summary>
        public bool HasPrevious
        {
            get { return PageIndex > 1; }
        }

        /// <summary>是否还有下一页</summary>
        public bool HasNext
        {
            get { return PageIndex < TotalPages; }
        }

        /// <summary>空结果（界面首次打开、还没查询时用）</summary>
        public static PageResult<T> Empty(int pageSize = 10)
        {
            return new PageResult<T>(1, pageSize, 0, new List<T>());
        }
    }
}
