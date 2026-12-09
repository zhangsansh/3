using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Helper.Config
{
    /// <summary>
    /// 表格列定义：Header 是显示名，Key 对应 JSON 数组里对象的键名，
    /// ValueType 决定单元格编辑器（string/int/double/bool）与回写类型。
    /// </summary>
    public sealed class GridColumn
    {
        public string Header { get; private set; }
        public string Key { get; private set; }
        public Type ValueType { get; private set; }
        public object DefaultValue { get; private set; }
        public int Width { get; private set; }

        public GridColumn(string header, string key, Type valueType, object defaultValue, int width)
        {
            Header = header;
            Key = key;
            ValueType = valueType;
            DefaultValue = defaultValue;
            Width = width <= 0 ? 110 : width;
        }

        public GridColumn(string header, string key, Type valueType, object defaultValue)
            : this(header, key, valueType, defaultValue, 110)
        {
        }
    }

    /// <summary>
    /// 表格句柄：绑定后用来对 DataGridView 增删行，改动会自动标记为“已修改”。
    /// </summary>
    public sealed class GridHandle
    {
        internal SettingsConfigHelper Owner;
        internal string Path;
        internal DataGridView Grid;
        internal GridColumn[] Columns;

        /// <summary>表格背后的 DataTable，需要批量校验或导出时可直接读取。</summary>
        public DataTable Table { get; internal set; }

        /// <summary>新增一行（按列默认值填充）并进入编辑状态。</summary>
        public void AddRow()
        {
            DataRow row = Table.NewRow();
            foreach (GridColumn c in Columns)
            {
                row[c.Key] = c.DefaultValue != null ? c.DefaultValue : Table.Columns[c.Key].DefaultValue;
            }

            Table.Rows.Add(row);
            Owner.MarkDirty();

            // 用 Table 的行号定位，避免 AllowUserToAddRows 的空白占位行干扰
            int target = Table.Rows.Count - 1;
            if (target >= 0 && target < Grid.Rows.Count)
            {
                // 页面还没显示（无窗口句柄）时定位/进入编辑可能失败，不影响数据本身
                try
                {
                    Grid.CurrentCell = Grid.Rows[target].Cells[0];
                    Grid.BeginEdit(true);
                }
                catch
                {
                }
            }
        }

        /// <summary>删除当前选中行。</summary>
        public void RemoveCurrentRow()
        {
            if (Grid.CurrentRow == null) return;

            int index = Grid.CurrentRow.Index;
            if (index < 0 || index >= Table.Rows.Count) return;

            Table.Rows.RemoveAt(index);
            Owner.MarkDirty();
        }
    }

    /// <summary>
    /// 设置分节统一契约：容器页只依赖这个接口做保存、重置与脏检查。
    /// </summary>
    public interface ISettingsSection
    {
        bool IsDirty { get; }

        void LoadFromConfig();

        bool SaveToConfig();
    }

    /// <summary>
    /// SettingsConfig.json 读写帮助类。
    ///
    /// 静态部分负责“文件”：全进程只持有一份 JObject 根节点，按 "分节.子项.字段" 路径读写；
    /// 实例部分负责“控件”：把 Designer 里摆好的基础控件按页绑定到某一分节，Load() 灌值、
    /// Save() 回写。界面完全由 *.Designer.cs 描述，本类不创建任何界面元素。
    ///
    /// 典型用法：
    ///   var cfg = new SettingsConfigHelper("位置速度");
    ///   cfg.BindText(txtUnit, "单位");
    ///   cfg.BindNumber(numTolerance, "到位允差");
    ///   cfg.BindGrid(dgvAxes, "轴配置", new GridColumn("轴号", "轴号", typeof(string), ""));
    ///   cfg.Load();               // 读 json → 控件
    ///   bool ok = cfg.Save();     // 控件 → json → 落盘
    /// </summary>
    public sealed class SettingsConfigHelper
    {
        private const string FileName = "SettingsConfig.json";

        private sealed class FieldBinding
        {
            public string Path;
            public Func<object> Get;
            public Action<object> Set;
        }

        private static readonly object _lock = new object();
        private static JObject _root;
        private static string _filePath;

        /// <summary>批量保存嵌套层数：大于 0 时 SaveFile 只记内存不落盘。</summary>
        private static int _batchDepth;

        private readonly string _sectionName;
        private readonly List<FieldBinding> _fields = new List<FieldBinding>();
        private readonly List<GridHandle> _grids = new List<GridHandle>();

        private bool _loading;
        private bool _dirty;

        public SettingsConfigHelper(string sectionName)
        {
            if (string.IsNullOrEmpty(sectionName)) throw new ArgumentException("分节名不能为空", "sectionName");
            _sectionName = sectionName;
        }

        // ==================== 文件级（静态） ====================

        /// <summary>最近一次保存失败的原因，便于界面提示或写日志。</summary>
        public static string LastError { get; private set; }

        /// <summary>保存成功后触发，便于主窗体刷新状态栏或通知 PLC 重新下发参数。</summary>
        public static event EventHandler Saved;

        /// <summary>当前使用的配置文件完整路径。</summary>
        public static string FilePath
        {
            get
            {
                lock (_lock)
                {
                    if (_filePath == null) _filePath = ResolvePath();
                    return _filePath;
                }
            }
        }

        /// <summary>内存中的配置根节点（首次访问时自动加载）。</summary>
        public static JObject Root
        {
            get
            {
                lock (_lock)
                {
                    if (_root == null) LoadCore();
                    return _root;
                }
            }
        }

        /// <summary>取一个分节对象；不存在时返回空 JObject，避免调用处到处判空。</summary>
        public static JObject GetSection(string sectionName)
        {
            if (string.IsNullOrEmpty(sectionName)) return new JObject();

            lock (_lock)
            {
                if (_root == null) LoadCore();
                JObject section = _root[sectionName] as JObject;
                return section ?? new JObject();
            }
        }

        /// <summary>按 "分节.子项.字段" 路径取值，数字段按数组下标处理；路径不存在返回 null。</summary>
        public static JToken GetValue(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            lock (_lock)
            {
                if (_root == null) LoadCore();

                // 含 "[0]" 这类 JSONPath 写法时交给 Newtonsoft 自己解析
                if (path.IndexOf('[') >= 0) return _root.SelectToken(path);

                JToken current = _root;
                string[] parts = path.Split('.');

                foreach (string part in parts)
                {
                    if (string.IsNullOrEmpty(part)) continue;

                    JObject obj = current as JObject;
                    if (obj != null)
                    {
                        current = obj[part];
                    }
                    else
                    {
                        JArray arr = current as JArray;
                        int index;
                        if (arr == null || !int.TryParse(part, out index) || index < 0 || index >= arr.Count) return null;
                        current = arr[index];
                    }

                    if (current == null) return null;
                }

                return current;
            }
        }

        /// <summary>按路径写值；中间节点不存在时自动补建，数字段按数组下标处理（如 "轴配置.0.启用"）。</summary>
        public static void SetValue(string path, JToken value)
        {
            if (string.IsNullOrEmpty(path)) return;

            lock (_lock)
            {
                if (_root == null) LoadCore();

                string[] parts = path.Split('.');
                JToken root = _root;
                SetToken(ref root, parts, 0, value);
            }
        }

        private static bool IsIndex(string part)
        {
            if (string.IsNullOrEmpty(part)) return false;

            for (int i = 0; i < part.Length; i++)
            {
                if (!char.IsDigit(part[i])) return false;
            }

            return true;
        }

        private static void SetToken(ref JToken container, string[] parts, int index, JToken value)
        {
            if (container == null || index >= parts.Length) return;

            string name = parts[index];
            if (string.IsNullOrEmpty(name))
            {
                SetToken(ref container, parts, index + 1, value);
                return;
            }

            bool last = index == parts.Length - 1;
            bool nextIsIndex = !last && IsIndex(parts[index + 1]);

            JObject obj = container as JObject;
            if (obj != null)
            {
                if (last)
                {
                    obj[name] = value;
                    return;
                }

                JToken child = obj[name];
                if (child == null || child is JValue)
                {
                    // 中间节点缺失或类型不符时按下一段是否为下标补建容器，
                    // 已有数组/对象原样保留，避免把手上的数组清空。
                    child = nextIsIndex ? (JToken)new JArray() : new JObject();
                    obj[name] = child;
                }

                SetToken(ref child, parts, index + 1, value);
                return;
            }

            JArray arr = container as JArray;
            if (arr == null) return;

            int slot;
            if (!int.TryParse(name, out slot) || slot < 0) return;

            while (arr.Count <= slot) arr.Add(JValue.CreateNull());

            if (last)
            {
                arr[slot] = value;
                return;
            }

            JToken item = arr[slot];
            if (item == null || item is JValue)
            {
                item = nextIsIndex ? (JToken)new JArray() : new JObject();
                arr[slot] = item;
            }

            SetToken(ref item, parts, index + 1, value);
        }

        /// <summary>整体替换某个分节（例如整张表格数组）。</summary>
        public static void SetSection(string sectionName, JToken section)
        {
            if (string.IsNullOrEmpty(sectionName)) return;

            lock (_lock)
            {
                if (_root == null) LoadCore();
                _root[sectionName] = section;
            }
        }

        /// <summary>从磁盘重新加载，丢弃内存中尚未保存的修改。</summary>
        public static void Reload()
        {
            lock (_lock)
            {
                _filePath = ResolvePath();
                LoadCore();
            }
        }

        /// <summary>
        /// 批量保存开始：其间各分节的 Save 只改内存不落盘、也不触发 Saved，
        /// 由 EndBatch 统一写一次文件、触发一次 Saved。设置页一次保存 7 个分节时用。
        /// </summary>
        public static void BeginBatch()
        {
            lock (_lock)
            {
                _batchDepth++;
            }
        }

        /// <summary>批量保存结束：计数归零时统一落盘并触发 Saved。</summary>
        public static bool EndBatch()
        {
            lock (_lock)
            {
                if (_batchDepth > 0) _batchDepth--;
                if (_batchDepth > 0) return true;
            }

            return SaveFile();
        }

        /// <summary>把内存中的配置落盘（会顺带刷新「最后修改时间」）。</summary>
        public static bool SaveFile()
        {
            return SaveFile(true);
        }

        /// <summary>
        /// 把内存中的配置落盘。notify=false 时不触发 Saved，供程序自己补默认值用，
        /// 避免「补键 → 保存事件 → 再读配置」的回环。
        /// </summary>
        public static bool SaveFile(bool notify)
        {
            string path;

            lock (_lock)
            {
                if (_root == null) LoadCore();

                // 批量保存进行中：先不写，交给 EndBatch 统一落盘
                if (_batchDepth > 0) return true;

                _root["最后修改时间"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                path = FilePath;

                string json = _root.ToString(Formatting.Indented);
                File.WriteAllText(path, json, new UTF8Encoding(false));
            }

            if (!notify) return true;

            EventHandler handler = Saved;
            if (handler != null) handler(null, EventArgs.Empty);
            return true;
        }

        // ==================== 缺省键补齐 ====================

        /// <summary>本次运行中由 EnsureValue 补建的路径，供 FlushMissing 一次性落盘。</summary>
        private static readonly List<string> _addedPaths = new List<string>();

        /// <summary>是否有补建的缺省键尚未落盘。</summary>
        public static bool HasMissingValues
        {
            get
            {
                lock (_lock) return _addedPaths.Count > 0;
            }
        }

        /// <summary>本次运行中补建过的路径（只读副本，便于写日志）。</summary>
        public static string[] GetMissingValues()
        {
            lock (_lock) return _addedPaths.ToArray();
        }

        /// <summary>
        /// 按路径取值；键不存在（或为 null）时把 defaultValue 写进内存并登记，返回默认值。
        /// 这样“配置文件里没有的参数”会自动补上，而不是只存在于代码里的兜底。
        /// </summary>
        public static JToken EnsureValue(string path, object defaultValue)
        {
            if (string.IsNullOrEmpty(path)) return null;

            JToken current = GetValue(path);
            if (current != null && current.Type != JTokenType.Null) return current;

            JToken token = defaultValue == null ? JValue.CreateNull() : JToken.FromObject(defaultValue);
            SetValue(path, token);

            lock (_lock)
            {
                if (!_addedPaths.Contains(path)) _addedPaths.Add(path);
            }

            return token;
        }

        /// <summary>把 EnsureValue 补建的键写回文件；没有缺失项时直接返回，不碰文件。</summary>
        public static bool FlushMissing()
        {
            lock (_lock)
            {
                if (_addedPaths.Count == 0) return true;
            }

            if (!SaveFile(false)) return false;

            lock (_lock) _addedPaths.Clear();
            return true;
        }

        // ==================== 控件级（实例） ====================

        /// <summary>本实例负责的分节名。</summary>
        public string SectionName { get { return _sectionName; } }

        /// <summary>是否存在尚未保存的修改。</summary>
        public bool IsDirty { get { return _dirty; } }

        /// <summary>单行文本 ↔ 字符串。</summary>
        public void BindText(TextBox box, string property)
        {
            if (box == null) return;

            box.TextChanged += delegate { MarkDirty(); };
            Register(property, delegate { return box.Text; }, delegate(object v) { box.Text = ToText(v); });
        }

        /// <summary>多行文本 ↔ 字符串数组（一行一个元素）。</summary>
        public void BindTextList(TextBox box, string property)
        {
            if (box == null) return;

            box.TextChanged += delegate { MarkDirty(); };
            Register(property,
                delegate
                {
                    JArray arr = new JArray();
                    foreach (string line in box.Lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line)) arr.Add(line.Trim());
                    }
                    return arr;
                },
                delegate(object v)
                {
                    JArray arr = v as JArray;
                    if (arr == null)
                    {
                        box.Text = ToText(v);
                        return;
                    }

                    List<string> lines = new List<string>();
                    foreach (JToken item in arr) lines.Add(item.ToString());
                    box.Text = string.Join(Environment.NewLine, lines.ToArray());
                });
        }

        /// <summary>数字框 ↔ 数值（超过上下限时按控件限位截断）。</summary>
        public void BindNumber(NumericUpDown num, string property)
        {
            if (num == null) return;

            num.ValueChanged += delegate { MarkDirty(); };
            Register(property,
                delegate { return num.Value; },
                delegate(object v)
                {
                    decimal d = ToDecimal(v, num.Minimum);
                    if (d < num.Minimum) d = num.Minimum;
                    if (d > num.Maximum) d = num.Maximum;
                    num.Value = d;
                });
        }

        /// <summary>复选框 ↔ 布尔。</summary>
        public void BindCheck(CheckBox chk, string property)
        {
            if (chk == null) return;

            chk.CheckedChanged += delegate { MarkDirty(); };
            Register(property, delegate { return chk.Checked; }, delegate(object v) { chk.Checked = ToBool(v); });
        }

        /// <summary>下拉框 ↔ 字符串（配置里的值不在列表时会自动补进列表）。</summary>
        public void BindCombo(ComboBox combo, string property)
        {
            if (combo == null) return;

            combo.SelectedIndexChanged += delegate { MarkDirty(); };
            Register(property,
                delegate { return combo.SelectedItem == null ? string.Empty : combo.SelectedItem.ToString(); },
                delegate(object v)
                {
                    string text = ToText(v);
                    if (string.IsNullOrEmpty(text)) return;
                    if (!combo.Items.Contains(text)) combo.Items.Add(text);
                    combo.SelectedItem = text;
                });
        }

        /// <summary>对象数组 ↔ DataGridView。表格本身在设计器里，列按 columns 生成。</summary>
        public GridHandle BindGrid(DataGridView grid, string property, params GridColumn[] columns)
        {
            if (grid == null || columns == null || columns.Length == 0) return null;

            DataTable table = new DataTable();
            foreach (GridColumn c in columns)
            {
                DataColumn column = new DataColumn(c.Key, c.ValueType);
                column.AllowDBNull = false;
                column.DefaultValue = c.DefaultValue != null
                    ? c.DefaultValue
                    : (c.ValueType == typeof(string) ? (object)string.Empty : Activator.CreateInstance(c.ValueType));
                table.Columns.Add(column);
            }

            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            foreach (GridColumn c in columns)
            {
                if (c.ValueType == typeof(bool))
                {
                    DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                    chk.Name = c.Key;
                    chk.DataPropertyName = c.Key;
                    chk.HeaderText = c.Header;
                    chk.TrueValue = true;
                    chk.FalseValue = false;
                    chk.FillWeight = c.Width;
                    chk.SortMode = DataGridViewColumnSortMode.NotSortable;
                    grid.Columns.Add(chk);
                }
                else
                {
                    DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                    col.Name = c.Key;
                    col.DataPropertyName = c.Key;
                    col.HeaderText = c.Header;
                    col.FillWeight = c.Width;
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    grid.Columns.Add(col);
                }
            }

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DataSource = table;

            grid.CellValueChanged += delegate { MarkDirty(); };
            grid.CurrentCellDirtyStateChanged += delegate
            {
                if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            GridHandle handle = new GridHandle();
            handle.Owner = this;
            handle.Path = property;
            handle.Table = table;
            handle.Grid = grid;
            handle.Columns = columns;
            _grids.Add(handle);

            return handle;
        }

        /// <summary>把配置文件里的值灌进控件（不产生修改标记）。</summary>
        public void Load()
        {
            _loading = true;
            try
            {
                foreach (FieldBinding field in _fields)
                {
                    field.Set(FromToken(GetValue(BuildPath(field.Path))));
                }

                foreach (GridHandle handle in _grids)
                {
                    LoadGrid(handle);
                }

                _dirty = false;
            }
            finally
            {
                _loading = false;
            }
        }

        /// <summary>把控件内容写回配置并落盘，成功后清除修改标记。</summary>
        public bool Save()
        {
            try
            {
                foreach (GridHandle handle in _grids)
                {
                    // 控件尚未创建句柄（页面没显示过）时 EndEdit 可能抛 NRE，直接忽略即可
                    try
                    {
                        if (handle.Grid.IsCurrentCellInEditMode) handle.Grid.EndEdit();
                        handle.Grid.EndEdit();
                    }
                    catch
                    {
                    }
                }

                foreach (FieldBinding field in _fields)
                {
                    string path = BuildPath(field.Path);
                    SetValue(path, MakeToken(GetValue(path), field.Get()));
                }

                foreach (GridHandle handle in _grids)
                {
                    SetValue(BuildPath(handle.Path), BuildArray(handle));
                }

                SaveFile();

                _dirty = false;
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.GetType().Name + ": " + ex.Message;
                MessageBox.Show("保存配置失败：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        /// <summary>放弃未保存修改：重新读盘后再灌进控件。</summary>
        public void Reset()
        {
            Reload();
            Load();
        }

        internal void MarkDirty()
        {
            if (_loading) return;
            _dirty = true;
        }

        // ==================== 内部实现 ====================

        private string BuildPath(string property)
        {
            return _sectionName + "." + property;
        }

        private void Register(string property, Func<object> getter, Action<object> setter)
        {
            FieldBinding binding = new FieldBinding();
            binding.Path = property;
            binding.Get = getter;
            binding.Set = setter;
            _fields.Add(binding);
        }

        private void LoadGrid(GridHandle handle)
        {
            handle.Table.Rows.Clear();

            JArray array = GetValue(BuildPath(handle.Path)) as JArray;
            if (array == null) return;

            foreach (JToken item in array)
            {
                JObject obj = item as JObject;
                if (obj == null) continue;

                DataRow row = handle.Table.NewRow();
                foreach (GridColumn c in handle.Columns)
                {
                    row[c.Key] = GridValue(obj[c.Key], c.ValueType);
                }
                handle.Table.Rows.Add(row);
            }
        }

        private static JArray BuildArray(GridHandle handle)
        {
            JArray array = new JArray();

            foreach (DataRow row in handle.Table.Rows)
            {
                if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached) continue;

                string firstKey = handle.Columns[0].Key;
                if (handle.Columns[0].ValueType == typeof(string)
                    && string.IsNullOrWhiteSpace(Convert.ToString(row[firstKey])))
                {
                    continue;
                }

                JObject obj = new JObject();
                foreach (GridColumn c in handle.Columns)
                {
                    object value = row[c.Key];
                    if (value == null || value == DBNull.Value) continue;

                    if (c.ValueType == typeof(bool)) obj[c.Key] = new JValue(Convert.ToBoolean(value));
                    else if (c.ValueType == typeof(int)) obj[c.Key] = new JValue(Convert.ToInt32(value));
                    else if (c.ValueType == typeof(double)) obj[c.Key] = new JValue(Convert.ToDouble(value));
                    else obj[c.Key] = new JValue(Convert.ToString(value));
                }
                array.Add(obj);
            }

            return array;
        }

        private static object GridValue(JToken token, Type type)
        {
            if (token == null || token.Type == JTokenType.Null)
            {
                if (type == typeof(string)) return string.Empty;
                if (type == typeof(bool)) return false;
                return type == typeof(int) ? (object)0 : 0d;
            }

            string text = token.ToString();

            if (type == typeof(bool))
            {
                bool b;
                if (bool.TryParse(text, out b)) return b;
                return text == "1";
            }

            if (type == typeof(int))
            {
                int i;
                if (int.TryParse(text, out i)) return i;
                double d;
                if (double.TryParse(text, out d)) return (int)Math.Round(d);
                return 0;
            }

            if (type == typeof(double))
            {
                double d;
                return double.TryParse(text, out d) ? d : 0d;
            }

            return text;
        }

        private static object FromToken(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return null;

            switch (token.Type)
            {
                case JTokenType.Integer: return token.ToObject<long>();
                case JTokenType.Float: return token.ToObject<double>();
                case JTokenType.Boolean: return token.Value<bool>();
                case JTokenType.Array: return token;
                default: return token.ToString();
            }
        }

        /// <summary>保持原有 JSON 类型：整数键仍写整数、浮点键仍写浮点，避免配置文件被“洗”成字符串。</summary>
        private static JToken MakeToken(JToken old, object value)
        {
            if (value == null) return JValue.CreateNull();
            if (value is JToken) return (JToken)value;

            JTokenType oldType = old != null ? old.Type : JTokenType.Undefined;
            bool numeric = value is decimal || value is int || value is long || value is double || value is float;

            if (oldType == JTokenType.Integer && numeric) return new JValue(Convert.ToInt64(value));
            if (oldType == JTokenType.Float && numeric) return new JValue(Convert.ToDouble(value));
            if (oldType == JTokenType.Boolean && value is bool) return new JValue((bool)value);

            string text = value as string;
            if (!string.IsNullOrEmpty(text))
            {
                long l;
                double d0;
                if (oldType == JTokenType.Integer && long.TryParse(text, out l)) return new JValue(l);
                if (oldType == JTokenType.Float && double.TryParse(text, out d0)) return new JValue(d0);
            }

            if (value is bool) return new JValue((bool)value);
            if (value is int) return new JValue((int)value);
            if (value is long) return new JValue((long)value);
            if (value is double) return new JValue((double)value);
            if (value is decimal)
            {
                decimal d = (decimal)value;
                if (d == decimal.Truncate(d) && oldType != JTokenType.Float) return new JValue((long)d);
                return new JValue((double)d);
            }

            return new JValue(Convert.ToString(value));
        }

        private static string ToText(object value)
        {
            return value == null ? string.Empty : Convert.ToString(value);
        }

        private static decimal ToDecimal(object value, decimal fallback)
        {
            if (value == null) return fallback;
            if (value is decimal) return (decimal)value;

            decimal d;
            return decimal.TryParse(Convert.ToString(value), out d) ? d : fallback;
        }

        private static bool ToBool(object value)
        {
            if (value == null) return false;
            if (value is bool) return (bool)value;

            bool b;
            if (bool.TryParse(Convert.ToString(value), out b)) return b;
            return Convert.ToString(value) == "1";
        }

        private static void LoadCore()
        {
            _filePath = ResolvePath();

            if (File.Exists(_filePath))
            {
                string text = File.ReadAllText(_filePath, new UTF8Encoding(false));
                if (!string.IsNullOrWhiteSpace(text))
                {
                    try
                    {
                        _root = JObject.Parse(text);
                        return;
                    }
                    catch (JsonException)
                    {
                        // 文件被改坏时保留一份备份，避免现场数据直接丢失
                        try { File.Copy(_filePath, _filePath + ".bak", true); }
                        catch { }
                    }
                }
            }

            _root = new JObject();
        }

        private static string ResolvePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string candidate = Path.Combine(baseDir, FileName);
            if (File.Exists(candidate)) return candidate;

            // 输出目录里没有就逐级往上找（开发机直接运行 exe 的场景）
            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
            {
                string direct = Path.Combine(dir.FullName, FileName);
                if (File.Exists(direct)) return direct;

                string inProject = Path.Combine(Path.Combine(dir.FullName, "WindowsFormsApp1"), FileName);
                if (File.Exists(inProject)) return inProject;
            }

            return candidate;
        }
    }
}