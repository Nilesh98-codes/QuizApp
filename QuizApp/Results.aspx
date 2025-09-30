<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Results.aspx.cs" Inherits="QuizApp.Results" %>


<!DOCTYPE html>
<html>
<head>
    <title>Quiz Results</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }
        .results-container {
            background: white;
            border-radius: 16px;
            padding: 50px;
            text-align: center;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            max-width: 500px;
        }
        .results-title {
            font-size: 2rem;
            color: #1a202c;
            margin-bottom: 30px;
        }
        .score-circle {
            width: 200px;
            height: 200px;
            border-radius: 50%;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 30px;
            color: white;
            font-size: 3rem;
            font-weight: bold;
        }
        .score-text {
            font-size: 1.2rem;
            color: #4a5568;
            margin-bottom: 30px;
        }
        .btn {
            background: #667eea;
            color: white;
            border: none;
            padding: 14px 32px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 1.1rem;
            text-decoration: none;
            display: inline-block;
            transition: background 0.2s;
        }
        .btn:hover {
            background: #5568d3;
        }
    </style>
</head>
<body>
    <div class="results-container">
        <div class="results-title">Quiz Complete!</div>
        <div class="score-circle">
            <asp:Label ID="ScoreLabel" runat="server"></asp:Label>
        </div>
        <div class="score-text">
            You scored <asp:Label ID="ScoreTextLabel" runat="server"></asp:Label> 
            out of <asp:Label ID="TotalLabel" runat="server"></asp:Label>
        </div>
        <a href="Default.aspx" class="btn">Back to Quizzes</a>
    </div>
</body>
</html>
