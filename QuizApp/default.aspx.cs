using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuizApp
{
    public partial class _default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadQuizzes();
            }
        }

        private void LoadQuizzes()
        {
            string query = "SELECT QuizId, Title, Description, TimeLimit FROM Quizzes WHERE IsActive = 1";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            QuizRepeater.DataSource = dt;
            QuizRepeater.DataBind();
        }

        protected void StartQuiz_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int quizId = Convert.ToInt32(btn.CommandArgument);
            Response.Redirect($"TakeQuiz.aspx?quizId={quizId}");
        }
    }
}
