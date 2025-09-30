using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuizApp
{
    public partial class Results : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["QuizScore"] != null && Session["TotalQuestions"] != null)
                {
                    int score = (int)Session["QuizScore"];
                    int total = (int)Session["TotalQuestions"];

                    ScoreLabel.Text = $"{score}/{total}";
                    ScoreTextLabel.Text = score.ToString();
                    TotalLabel.Text = total.ToString();
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }
    }
}
