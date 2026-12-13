using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Entity;
using Helper;

namespace WindowsFormsApp1.HomePages
{
    /// <summary>
    /// 产品档案编辑窗（新增 / 修改共用）。
    ///
    /// 代码分成两个文件：
    ///   - ProductEditForm.Designer.cs：控件声明与布局；
    ///   - 本文件：赋值、校验、自动编号、保存结果的组装。
    ///
    /// 用法（VKMainUC 里就是这样调的）：
    /// <code>
    /// // 新增：传 null，保存后拿到新对象
    /// Product created = ProductEditForm.ShowEdit(this, null);
    /// if (created != null) { FreeSQLHelper.InsertAndGetId(created); }
    ///
    /// // 修改：传现有对象（内部会复制一份，取消不影响原对象）
    /// Product edited = ProductEditForm.ShowEdit(this, existing);
    /// if (edited != null) { FreeSQLHelper.Update(edited); }
    /// </code>
    /// </summary>
    public partial class ProductEditForm : Form
    {
        /// <summary>正在编辑的产品原始 Id：0 表示新增（用于编码查重时排除自身）</summary>
        private int _editingId;

        /// <summary>保存后交给调用方的产品对象；取消时为 null</summary>
        public Product Result { get; private set; }

        public ProductEditForm()
        {
            InitializeComponent();
        }

        /// <summary>新增 / 修改的统一入口，返回保存后的产品；用户取消返回 null</summary>
        /// <param name="owner">父窗口，用于居中显示</param>
        /// <param name="source">null = 新增；非 null = 修改（内部复制，不改原对象）</param>
        public static Product ShowEdit(IWin32Window owner, Product source)
        {
            using (ProductEditForm form = new ProductEditForm())
            {
                form.Bind(source);

                return form.ShowDialog(owner) == DialogResult.OK ? form.Result : null;
            }
        }

        /// <summary>把传进来的对象值铺到界面上；新增时给一个建议编码</summary>
        private void Bind(Product source)
        {
            if (source == null)
            {
                Text = "新增产品";
                _editingId = 0;

                txtUnit.Text = "件";
                numThickness.Value = 0;
                numWeldLength.Value = 0;
                txtCode.Text = BuildNextCode();     // 先给个不重复的编号，可手改
            }
            else
            {
                Text = "修改产品：" + source.ProductCode;
                _editingId = source.Id;

                txtCode.Text = source.ProductCode;
                txtName.Text = source.ProductName;
                txtSpec.Text = source.Spec;
                txtMaterial.Text = source.Material;
                numThickness.Value = Clamp(source.Thickness, numThickness.Minimum, numThickness.Maximum);
                numWeldLength.Value = Clamp(source.WeldLength, numWeldLength.Minimum, numWeldLength.Maximum);
                txtDrawing.Text = source.DrawingNo;
                txtUnit.Text = string.IsNullOrWhiteSpace(source.Unit) ? "件" : source.Unit;
                txtRemark.Text = source.Remark;
            }
        }

        /// <summary>decimal 只能落在 NumericUpDown 的区间内，越界会抛异常</summary>
        private static decimal Clamp(double value, decimal min, decimal max)
        {
            decimal d = (decimal)value;
            if (d < min) return min;
            if (d > max) return max;
            return d;
        }

        /// <summary>
        /// 自动编号：取库里 P-xxxx 的最大数字 +1（P-1001 → P-1002）。
        /// 数据库没就绪或没有历史数据时从 P-1001 起。
        /// </summary>
        private static string BuildNextCode()
        {
            const string prefix = "P-";
            int next = 1001;

            try
            {
                if (FreeSQLHelper.IsInitialized)
                {
                    List<Product> all = FreeSQLHelper.GetList<Product>(null);

                    foreach (Product p in all)
                    {
                        if (p == null || string.IsNullOrWhiteSpace(p.ProductCode)) continue;
                        if (!p.ProductCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;

                        int number;
                        if (int.TryParse(p.ProductCode.Substring(prefix.Length).Trim(), out number) && number >= next)
                            next = number + 1;
                    }
                }
            }
            catch
            {
                // 取不到历史编号就用默认起点，不影响录入
            }

            return prefix + next.ToString();
        }

        private void btnAutoCode_Click(object sender, EventArgs e)
        {
            txtCode.Text = BuildNextCode();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string code = (txtCode.Text ?? string.Empty).Trim();
            string name = (txtName.Text ?? string.Empty).Trim();

            if (code.Length == 0)
            {
                Warn("请填写产品编码。", txtCode);
                return;
            }

            if (name.Length == 0)
            {
                Warn("请填写产品名称。", txtName);
                return;
            }

            // 编码只允许字母、数字、短横线、下划线，避免后面做条码/文件名时出问题
            if (!Regex.IsMatch(code, @"^[A-Za-z0-9\-_]+$"))
            {
                Warn("产品编码只能包含字母、数字、短横线或下划线。", txtCode);
                return;
            }

            if (IsCodeDuplicated(code))
            {
                Warn("产品编码「" + code + "」已存在，请换一个。", txtCode);
                return;
            }

            Result = new Product
            {
                Id = _editingId,
                ProductCode = code,
                ProductName = name,
                Spec = Trim(txtSpec.Text),
                Material = Trim(txtMaterial.Text),
                Thickness = (double)numThickness.Value,
                WeldLength = (double)numWeldLength.Value,
                DrawingNo = Trim(txtDrawing.Text),
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "件" : txtUnit.Text.Trim(),
                Remark = Trim(txtRemark.Text),
                CreateTime = _editingId > 0 ? null : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>编码查重：修改时要排除自己这一条</summary>
        private bool IsCodeDuplicated(string code)
        {
            try
            {
                if (!FreeSQLHelper.IsInitialized) return false;

                int selfId = _editingId;

                return FreeSQLHelper.Exists<Product>(p => p.ProductCode == code && p.Id != selfId);
            }
            catch
            {
                // 查重失败不拦用户，交给数据库唯一约束兜底
                return false;
            }
        }

        private static string Trim(string value)
        {
            return value == null ? null : value.Trim();
        }

        private void Warn(string message, Control focus)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (focus != null) focus.Focus();
        }
    }
}
