<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TakeQuiz.aspx.cs" Inherits="QuizApp.TakeQuiz" %>


<!DOCTYPE html>
<html>
<head>
    <title>Take Quiz</title>
    <style>
    * { margin: 0; padding: 0; box-sizing: border-box; }
    body { 
        font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
        background: #f7fafc;
        min-height: 100vh;
        padding: 40px 20px;
    }
    .container {
        max-width: 700px;
        margin: 0 auto;
        background: white;
        border-radius: 12px;
        padding: 40px;
        box-shadow: 0 4px 6px rgba(0,0,0,0.1);
    }
    .quiz-header {
        text-align: center;
        margin-bottom: 40px;
        padding-bottom: 20px;
        border-bottom: 2px solid #e2e8f0;
    }
    .quiz-title {
        font-size: 1.8rem;
        color: #1a202c;
        margin-bottom: 10px;
    }
    .question-counter {
        color: #667eea;
        font-weight: 600;
    }
    .question-text {
        font-size: 1.3rem;
        color: #2d3748;
        margin-bottom: 30px;
        line-height: 1.6;
    }
    
    /* RadioButtonList styling */
    #AnswersList {
        list-style: none;
        padding: 0;
        margin: 0;
    }
    
    #AnswersList tr,
    #AnswersList td {
        display: block;
        width: 100%;
    }
    
    #AnswersList td {
        background: #f7fafc;
        border: 2px solid #e2e8f0;
        border-radius: 8px;
        padding: 16px;
        margin-bottom: 12px;
        cursor: pointer;
        transition: all 0.2s;
    }
    
    #AnswersList td:hover {
        border-color: #667eea;
        background: #edf2f7;
    }
    
    #AnswersList input[type="radio"] {
        margin-right: 12px;
        width: 18px;
        height: 18px;
        cursor: pointer;
        vertical-align: middle;
    }
    
    #AnswersList label {
        cursor: pointer;
        font-size: 1.05rem;
        color: #2d3748;
        vertical-align: middle;
        display: inline;
    }
    
    .btn-container {
        margin-top: 40px;
        text-align: center;
    }
    .btn {
        background: #667eea;
        color: white;
        border: none;
        padding: 14px 32px;
        border-radius: 8px;
        cursor: pointer;
        font-size: 1.1rem;
        transition: background 0.2s;
    }
    .btn:hover {
        background: #5568d3;
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="quiz-header">
                <div class="quiz-title">
                    <asp:Label ID="QuizTitleLabel" runat="server"></asp:Label>
                </div>
                <div class="question-counter">
                    Question <asp:Label ID="QuestionNumberLabel" runat="server"></asp:Label> 
                    of <asp:Label ID="TotalQuestionsLabel" runat="server"></asp:Label>
                </div>
            </div>

            <div class="question-text">
                <asp:Label ID="QuestionTextLabel" runat="server"></asp:Label>
            </div>

            <asp:RadioButtonList ID="AnswersList" runat="server" CssClass="answers-list" CellPadding="1" CellSpacing="1">
            </asp:RadioButtonList>

            <div class="btn-container">
                <asp:Button ID="NextButton" runat="server" Text="Next Question" 
                    CssClass="btn" OnClick="NextButton_Click" />
            </div>
        </div>
    </form>
</body>
</html>