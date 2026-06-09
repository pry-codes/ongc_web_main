<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ResetRequest.aspx.cs"
    Inherits="ongc_webapp.ResetRequest" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Password Reset Request — ONGC</title>

    <link href="https://fonts.googleapis.com/css2?family=Public+Sans:wght@300;400;500;600;700&family=Playfair+Display:wght@700&display=swap" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet">

    <style>
        body {
            margin: 0;
            font-family: 'Public Sans', sans-serif;
            background: #eeece8;
        }

        .login-shell {
            display: flex;
            max-width: 850px;
            margin: 40px auto;
            background: #fff;
            border-radius: 20px;
            overflow: hidden;
            box-shadow: 0 20px 60px rgba(0,0,0,0.15);
            min-height: 80vh;
        }

        /* LEFT PANEL */
        .visual-panel {
            flex: 1.2;
            background: url('images/ongc_refinery.jpg') center/cover no-repeat;
            position: relative;
            

        }

        .visual-panel::before {
            content: "";
            position: absolute;
            inset: 0;
            background: rgba(80,0,0,0.6);
        }

        .visual-text {
            position: absolute;
            bottom: 40px;
            left: 40px;
            color: white;
        }

        .visual-text h1 {
            font-family: 'Playfair Display', serif;
            margin: 0;
        }

        /* RIGHT PANEL */
        .form-panel {
            flex: 1.5;
            padding: 50px;
        }

        .title {
            color: #800000;
            font-size: 28px;
            font-weight: 800;
        }

        .subtitle {
            color: #666;
            font-size: 14px;
            margin-bottom: 30px;
        }

        .field {
            margin-bottom: 18px;
        }

        label {
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            color: #444;
        }

        .input {
            width: 100%;
            padding: 12px;
            border-radius: 8px;
            border: 1px solid #ddd;
            margin-top: 6px;
        }

        .btn {
            width: 100%;
            background: #800000;
            color: white;
            padding: 12px;
            border: none;
            border-radius: 8px;
            font-weight: 700;
            cursor: pointer;
        }

        .btn:hover {
            background: #a80000;
        }

        .back {
            display: block;
            margin-top: 15px;
            text-align: center;
            color: #800000;
            text-decoration: none;
            font-weight: 600;
        }
    </style>

</head>

<body>

<form id="form1" runat="server">

<div class="login-shell">

    <!-- LEFT -->
    <div class="visual-panel">
        <div class="visual-text">
            <h1>Powering India’s Future</h1>
            <p>ONGC Enterprise Portal</p>
        </div>
    </div>

    <!-- RIGHT -->
    <div class="form-panel">

        <div class="title">Password Reset Request</div>
        <div class="subtitle">
            Submit your request for admin approval
        </div>

        <div class="field">
            <label>Employee ID</label>
            <asp:TextBox ID="txtEmployeeId" runat="server" CssClass="input"></asp:TextBox>
        </div>

        <div class="field">
            <label>Corporate Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="input"></asp:TextBox>
        </div>

        <asp:Button
            ID="btnSubmit"
            runat="server"
            Text="Submit Request"
            CssClass="btn"
            OnClick="btnSubmit_Click" />

        <a href="Login.aspx" class="back">
            ← Back to Login
        </a>

    </div>

</div>

</form>

</body>
</html>