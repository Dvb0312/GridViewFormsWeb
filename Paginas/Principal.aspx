<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="GridViewFormsWeb.Paginas.Principal" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CRUD de Personas - ASP.NET Web Forms</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
            background-color: #f5f5f5;
        }

        .container {
            max-width: 1200px;
            margin: 0 auto;
            background-color: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        h1 {
            color: #333;
            border-bottom: 3px solid #007bff;
            padding-bottom: 10px;
        }

        h2 {
            color: #555;
            margin-top: 30px;
        }

        .form-section {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 5px;
            margin-bottom: 30px;
        }

        .form-group {
            margin-bottom: 15px;
        }

            .form-group label {
                display: inline-block;
                width: 120px;
                font-weight: bold;
                color: #555;
            }

            .form-group input {
                padding: 8px;
                width: 300px;
                border: 1px solid #ddd;
                border-radius: 4px;
            }

            .form-group .validator {
                color: #dc3545;
                font-size: 12px;
                display: block;
                margin-left: 125px;
                margin-top: 5px;
            }

        .btn {
            padding: 10px 20px;
            margin-right: 10px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 14px;
        }

        .btn-primary {
            background-color: #007bff;
            color: white;
        }

            .btn-primary:hover {
                background-color: #0056b3;
            }

        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }

            .btn-secondary:hover {
                background-color: #545b62;
            }

        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

            .gridview th {
                background-color: #007bff;
                color: white;
                padding: 12px;
                text-align: left;
                font-weight: bold;
            }

            .gridview td {
                padding: 10px;
                border-bottom: 1px solid #ddd;
            }

            .gridview tr:hover {
                background-color: #f8f9fa;
            }

            .gridview .btn {
                padding: 5px 12px;
                font-size: 12px;
            }

        .btn-edit {
            background-color: #ffc107;
            color: #000;
        }

            .btn-edit:hover {
                background-color: #e0a800;
            }

        .btn-delete {
            background-color: #dc3545;
            color: white;
        }

            .btn-delete:hover {
                background-color: #c82333;
            }

        .message {
            padding: 10px;
            margin-bottom: 20px;
            border-radius: 4px;
        }

        .message-success {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }

        .message-error {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Gestión de Personas</h1>

            <asp:Label ID="lblMensaje" runat="server" CssClass="message" Visible="false"></asp:Label>

            <div class="form-section">
                <h2>
                    <asp:Label ID="lblTituloFormulario" runat="server" Text="Agregar Nueva Persona"></asp:Label>
                </h2>
                <asp:HiddenField ID="hfPersonaId" runat="server" Value="0" />

                <div class="form-group">
                    <label for="txtNombre">Nombre:</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="100"></asp:TextBox>
                    <asp:RequiredFieldValidator
                        ID="rfvNombre"
                        runat="server"
                        ControlToValidate="txtNombre"
                        ErrorMessage="El nombre es obligatorio"
                        CssClass="validator"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <label for="txtEmail">Email:</label>
                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" TextMode="Email"></asp:TextBox>
                    <asp:RequiredFieldValidator
                        ID="rfvEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="El email es obligatorio"
                        CssClass="validator"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator
                        ID="revEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="Formato de email inválido"
                        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                        CssClass="validator"
                        Display="Dynamic">
                    </asp:RegularExpressionValidator>
                </div>

                <div class="form-group">
                    <label for="txtEdad">Edad:</label>
                    <asp:TextBox ID="txtEdad" runat="server" TextMode="Number"></asp:TextBox>
                    <asp:RequiredFieldValidator
                        ID="rfvEdad"
                        runat="server"
                        ControlToValidate="txtEdad"
                        ErrorMessage="La edad es obligatoria"
                        CssClass="validator"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                    <asp:RangeValidator
                        ID="rvEdad"
                        runat="server"
                        ControlToValidate="txtEdad"
                        ErrorMessage="La edad debe estar entre 18 y 100 años"
                        MinimumValue="18"
                        MaximumValue="100"
                        Type="Integer"
                        CssClass="validator"
                        Display="Dynamic">
                    </asp:RangeValidator>
                </div>

                <div class="form-group">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" Visible="false" />
                </div>
            </div>

            <h2>Lista de Personas</h2>

            <asp:GridView
                ID="gvPersonas"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="gridview"
                OnRowCommand="gvPersonas_RowCommand"
                DataKeyNames="Id">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Edad" HeaderText="Edad" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:Button
                                ID="btnEditar"
                                runat="server"
                                Text="Editar"
                                CommandName="Editar"
                                CommandArgument='<%# Eval("Id") %>'
                                CssClass="btn btn-edit"
                                CausesValidation="false" />
                            <asp:Button
                                ID="btnEliminar"
                                runat="server"
                                Text="Eliminar"
                                CommandName="Eliminar"
                                CommandArgument='<%# Eval("Id") %>'
                                CssClass="btn btn-delete"
                                OnClientClick="return confirm('¿Está seguro de eliminar esta persona?');"
                                CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="padding: 20px; text-align: center; color: #666;">
                        No hay personas registradas. Agregue la primera persona usando el formulario anterior.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
