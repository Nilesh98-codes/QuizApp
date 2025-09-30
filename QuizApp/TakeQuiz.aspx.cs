using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace QuizApp
{
    public partial class TakeQuiz : System.Web.UI.Page
    {
        private int QuizId
        {
            get { return ViewState["QuizId"] != null ? (int)ViewState["QuizId"] : 0; }
            set { ViewState["QuizId"] = value; }
        }

        private int CurrentQuestionIndex
        {
            get { return ViewState["CurrentQuestionIndex"] != null ? (int)ViewState["CurrentQuestionIndex"] : 0; }
            set { ViewState["CurrentQuestionIndex"] = value; }
        }

        private Dictionary<int, int> UserAnswers
        {
            get
            {
                if (Session["UserAnswers"] == null)
                    Session["UserAnswers"] = new Dictionary<int, int>();
                return (Dictionary<int, int>)Session["UserAnswers"];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                QuizId = Convert.ToInt32(Request.QueryString["quizId"]);
                CurrentQuestionIndex = 0;
                Session["UserAnswers"] = new Dictionary<int, int>();
                LoadQuizData();
            }
        }

        private void LoadQuizData()
        {
            // Get quiz title
            string quizQuery = "SELECT Title FROM Quizzes WHERE QuizId = @QuizId";
            SqlParameter[] quizParams = { new SqlParameter("@QuizId", QuizId) };
            DataTable quizDt = DatabaseHelper.ExecuteQuery(quizQuery, quizParams);

            if (quizDt.Rows.Count > 0)
            {
                QuizTitleLabel.Text = quizDt.Rows[0]["Title"].ToString();
            }

            // Get questions
            string questionsQuery = @"SELECT QuestionId, QuestionText, QuestionOrder 
                                  FROM Questions 
                                  WHERE QuizId = @QuizId 
                                  ORDER BY QuestionOrder";
            DataTable questionsDt = DatabaseHelper.ExecuteQuery(questionsQuery, quizParams);

            if (questionsDt.Rows.Count > 0)
            {
                TotalQuestionsLabel.Text = questionsDt.Rows.Count.ToString();
                LoadQuestion(questionsDt);
            }
        }

        private void LoadQuestion(DataTable questionsDt)
        {
            if (CurrentQuestionIndex < questionsDt.Rows.Count)
            {
                DataRow questionRow = questionsDt.Rows[CurrentQuestionIndex];
                int questionId = Convert.ToInt32(questionRow["QuestionId"]);

                QuestionNumberLabel.Text = (CurrentQuestionIndex + 1).ToString();
                QuestionTextLabel.Text = questionRow["QuestionText"].ToString();

                // Load answers
                string answersQuery = "SELECT AnswerId, AnswerText FROM Answers WHERE QuestionId = @QuestionId";
                SqlParameter[] answerParams = { new SqlParameter("@QuestionId", questionId) };
                DataTable answersDt = DatabaseHelper.ExecuteQuery(answersQuery, answerParams);

                AnswersList.Items.Clear();
                foreach (DataRow row in answersDt.Rows)
                {
                    ListItem item = new ListItem(row["AnswerText"].ToString(), row["AnswerId"].ToString());
                    item.Attributes.Add("class", "answer-option");
                    AnswersList.Items.Add(item);
                }

                // Update button text
                if (CurrentQuestionIndex == questionsDt.Rows.Count - 1)
                {
                    NextButton.Text = "Submit Quiz";
                }
            }
        }

        protected void NextButton_Click(object sender, EventArgs e)
        {
            // Save current answer
            if (AnswersList.SelectedValue != "")
            {
                string questionsQuery = @"SELECT QuestionId FROM Questions 
                                      WHERE QuizId = @QuizId 
                                      ORDER BY QuestionOrder";
                SqlParameter[] quizParams = { new SqlParameter("@QuizId", QuizId) };
                DataTable questionsDt = DatabaseHelper.ExecuteQuery(questionsQuery, quizParams);

                int questionId = Convert.ToInt32(questionsDt.Rows[CurrentQuestionIndex]["QuestionId"]);
                int answerId = Convert.ToInt32(AnswersList.SelectedValue);
                UserAnswers[questionId] = answerId;
            }

            CurrentQuestionIndex++;

            // Check if quiz is complete
            string totalQuery = "SELECT COUNT(*) FROM Questions WHERE QuizId = @QuizId";
            SqlParameter[] countParams = { new SqlParameter("@QuizId", QuizId) };
            int totalQuestions = Convert.ToInt32(DatabaseHelper.ExecuteScalar(totalQuery, countParams));

            if (CurrentQuestionIndex >= totalQuestions)
            {
                CalculateAndSaveResults();
                Response.Redirect($"Results.aspx?quizId={QuizId}");
            }
            else
            {
                LoadQuizData();
            }
        }

        private void CalculateAndSaveResults()
        {
            int score = 0;
            int totalQuestions = UserAnswers.Count;

            foreach (var answer in UserAnswers)
            {
                string query = "SELECT IsCorrect FROM Answers WHERE AnswerId = @AnswerId";
                SqlParameter[] parameters = { new SqlParameter("@AnswerId", answer.Value) };
                bool isCorrect = Convert.ToBoolean(DatabaseHelper.ExecuteScalar(query, parameters));

                if (isCorrect) score++;
            }

            // Save results
            string insertQuery = @"INSERT INTO QuizResults (QuizId, UserName, Score, TotalQuestions) 
                               VALUES (@QuizId, @UserName, @Score, @TotalQuestions)";
            SqlParameter[] insertParams = {
            new SqlParameter("@QuizId", QuizId),
            new SqlParameter("@UserName", "Guest"), // You can add user authentication
            new SqlParameter("@Score", score),
            new SqlParameter("@TotalQuestions", totalQuestions)
        };
            DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);

            Session["QuizScore"] = score;
            Session["TotalQuestions"] = totalQuestions;
        }
    }
}

