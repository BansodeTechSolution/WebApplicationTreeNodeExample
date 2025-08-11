using System;
using System.Data;
using System.Web.UI.WebControls;

namespace WebApplicationTreeNodeExample
{
    public partial class WebFormTreeNode1:System.Web.UI.Page
    {
        protected void Page_Load(object sender,EventArgs e)
        {
            if(!IsPostBack)
            {
                BindTreeView();
            }
        }

        private void BindTreeView()
        {
            TreeNode electronics= new TreeNode("Electronics");
            electronics.ChildNodes.Add(new TreeNode("Mobile","Mobile"));
            electronics.ChildNodes.Add(new TreeNode("Laptop","Laptop"));
            electronics.ChildNodes.Add(new TreeNode("TV","TV"));

            TreeNode clothing= new TreeNode("Clothing");
            clothing.ChildNodes.Add(new TreeNode("Men","Men"));
            clothing.ChildNodes.Add(new TreeNode("Women","Women"));

            TreeView1.Nodes.Add(electronics);
            TreeView1.Nodes.Add(clothing);

        }

        protected void TreeView1_SelectedNodeChanged(object sender,EventArgs e)
        {
            string category = TreeView1.SelectedValue;
            DataList1.DataSource = GetProductsByCategory(category);
            DataList1.DataBind();
        }

        private DataTable GetProductsByCategory(string category)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Title");
            dt.Columns.Add("Price");

            if(category == "Mobile")
            {
                dt.Rows.Add("Smartphone", "$699");
                dt.Rows.Add("TelePhone", "$99");
            }
            else if(category == "Laptop")
            {
                dt.Rows.Add("Dell", "30000$");
                dt.Rows.Add("Hp", "25000$");
            }
            else if(category == "TV")
            {
                dt.Rows.Add("Samsumg", "35800$");
                dt.Rows.Add("MI", "10000");
            }
            else if(category == "Men")
            {
                dt.Rows.Add("Shirt", "1000");
                dt.Rows.Add("Jeans", "500");
            } 
            else if(category == "Women")
            {
                dt.Rows.Add("saree", "5000");
                dt.Rows.Add("Handbag", "1500");
            }

            return dt;
        }
    }
}