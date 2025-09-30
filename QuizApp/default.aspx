<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="QuizApp._default" %>


<!DOCTYPE html>
<html>
<head>
    <title>Quiz Application</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 40px 20px;
        }
        .container {
            max-width: 800px;
            margin: 0 auto;
        }
        h1 {
            color: white;
            text-align: center;
            margin-bottom: 40px;
            font-size: 2.5rem;
        }
        .quiz-card {
            background: white;
            border-radius: 12px;
            padding: 24px;
            margin-bottom: 20px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
            transition: transform 0.2s;
        }
        .quiz-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 8px 12px rgba(0,0,0,0.15);
        }
        .quiz-title {
            font-size: 1.5rem;
            color: #1a202c;
            margin-bottom: 8px;
        }
        .quiz-description {
            color: #718096;
            margin-bottom: 16px;
        }
        .quiz-meta {
            display: flex;
            gap: 20px;
            margin-bottom: 16px;
            font-size: 0.875rem;
            color: #4a5568;
        }
        .btn {
            background: #667eea;
            color: white;
            border: none;
            padding: 12px 24px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 1rem;
            transition: background 0.2s;
        }
        .btn:hover {
            background: #5568d3;
        }
        .admin-link {
            text-align: center;
            margin-top: 30px;
        }
        .admin-link a {
            color: white;
            text-decoration: none;
            font-size: 1.1rem;
            padding: 10px 20px;
            border: 2px solid white;
            border-radius: 8px;
            display: inline-block;
            transition: all 0.2s;
        }
        .admin-link a:hover {
            background: white;
            color: #667eea;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Available Quizzes</h1>
            <asp:Repeater ID="QuizRepeater" runat="server">
                <ItemTemplate>
                    <div class="quiz-card">
                        <div class="quiz-title"><%# Eval("Title") %></div>
                        <div class="quiz-description"><%# Eval("Description") %></div>
                        <div class="quiz-meta">
                            <span>⏱️ Time Limit: <%# Eval("TimeLimit") %> minutes</span>
                        </div>
                        <asp:Button ID="StartQuizBtn" runat="server" 
                            Text="Start Quiz" 
                            CssClass="btn"
                            CommandArgument='<%# Eval("QuizId") %>'
                            OnClick="StartQuiz_Click" />
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            
<%--  --%>
        </div>
    </form>
</body>
</html>