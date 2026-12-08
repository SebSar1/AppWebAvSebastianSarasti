<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApp.Ex1.Default" ResponseEncoding="utf-8" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Colección de Videojuegos - Arquitectura N-Layer</title>
    <style type="text/css">
        body
        {
            background-color: #2b194d;
            color: #ffffff;
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 13px;
            margin: 0;
            padding: 20px;
        }

        .contenedor
        {
            width: 920px;
            margin: 0 auto;
        }

        h1
        {
            color: #29C5F6;
            font-size: 22px;
            letter-spacing: 1px;
            margin: 0 0 4px 0;
            text-transform: uppercase;
        }

        h2
        {
            color: #9bf0fa;
            font-size: 14px;
            margin: 0 0 12px 0;
            border-bottom: 2px solid #29C5F6;
            padding-bottom: 6px;
            text-transform: uppercase;
        }

        .subtitulo
        {
            color: #9bf0fa;
            font-size: 11px;
            margin: 0 0 18px 0;
        }

        .panel
        {
            background-color: #12101F;
            border: 2px solid #29C5F6;
            padding: 16px;
            margin-bottom: 20px;
        }

        .etiqueta
        {
            color: #9bf0fa;
            font-weight: bold;
            padding-right: 8px;
            white-space: nowrap;
        }

        .caja
        {
            background-color: #1d1a2e;
            border: 1px solid #29C5F6;
            color: #ffffff;
            font-family: Verdana, Arial, sans-serif;
            font-size: 13px;
            padding: 5px;
            width: 210px;
        }

        .caja-corta
        {
            width: 90px;
        }

        .boton
        {
            background-color: #F3AF19;
            border: none;
            color: #000000;
            cursor: pointer;
            font-family: Verdana, Arial, sans-serif;
            font-size: 13px;
            font-weight: bold;
            padding: 8px 20px;
        }

        .boton:hover
        {
            background-color: #ffc84d;
        }

        .boton-secundario
        {
            background-color: #29C5F6;
            border: none;
            color: #000000;
            cursor: pointer;
            font-family: Verdana, Arial, sans-serif;
            font-size: 13px;
            font-weight: bold;
            padding: 8px 20px;
        }

        .boton-secundario:hover
        {
            background-color: #6bdcff;
        }

        .mensaje
        {
            color: #F3AF19;
            display: block;
            font-weight: bold;
            margin-bottom: 12px;
            min-height: 16px;
        }

        .grid
        {
            border-collapse: collapse;
            width: 100%;
        }

        .grid th
        {
            background-color: #2b194d;
            border: 1px solid #29C5F6;
            color: #29C5F6;
            font-size: 11px;
            padding: 8px;
            text-align: left;
            text-transform: uppercase;
        }

        .grid td
        {
            border: 1px solid #29C5F6;
            color: #ffffff;
            padding: 6px 8px;
        }

        .grid .fila-alterna td
        {
            background-color: #1b1830;
        }

        .grid a
        {
            color: #F3AF19;
            font-weight: bold;
            text-decoration: none;
        }

        .grid a:hover
        {
            text-decoration: underline;
        }

        .grid a.eliminar
        {
            color: #ff6b6b;
        }

        .pie
        {
            color: #9bf0fa;
            font-size: 11px;
            margin-top: 10px;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="contenedor">

        <h1>Colección de Videojuegos</h1>
        <p class="subtitulo">EntityLayer &gt; DAL &gt; BLL &gt; WebApp | ASP.NET Web Forms + ADO.NET</p>

        <div class="panel">
            <h2>Registrar / Editar videojuego</h2>

            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>

            <asp:HiddenField ID="hfId" runat="server" />

            <table>
                <tr>
                    <td class="etiqueta">Título:</td>
                    <td>
                        <asp:TextBox ID="txtTitulo" runat="server" CssClass="caja" MaxLength="100"></asp:TextBox>
                    </td>
                    <td class="etiqueta">Plataforma:</td>
                    <td>
                        <asp:TextBox ID="txtPlataforma" runat="server" CssClass="caja" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="etiqueta">Año de lanzamiento:</td>
                    <td>
                        <asp:TextBox ID="txtAno" runat="server" CssClass="caja caja-corta" MaxLength="4"></asp:TextBox>
                    </td>
                    <td class="etiqueta">Horas jugadas:</td>
                    <td>
                        <asp:TextBox ID="txtHoras" runat="server" CssClass="caja caja-corta" MaxLength="6"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="etiqueta">Terminado:</td>
                    <td>
                        <asp:DropDownList ID="ddlTerminado" runat="server" CssClass="caja caja-corta">
                            <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                            <asp:ListItem Text="SI" Value="SI"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td colspan="2"></td>
                </tr>
            </table>

            <div style="margin-top: 16px;">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton"
                    OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Limpiar" CssClass="boton-secundario"
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="panel">
            <h2>Listado de videojuegos</h2>

            <asp:GridView ID="gvVideojuegos" runat="server" AutoGenerateColumns="False"
                CssClass="grid" GridLines="None" DataKeyNames="ID"
                EmptyDataText="No hay videojuegos registrados todavía."
                OnRowCommand="gvVideojuegos_RowCommand"
                OnRowDeleting="gvVideojuegos_RowDeleting">
                <AlternatingRowStyle CssClass="fila-alterna" />
                <Columns>
                    <asp:BoundField DataField="ID" HeaderText="ID" />
                    <asp:BoundField DataField="TITULO" HeaderText="Título" />
                    <asp:BoundField DataField="PLATAFORMA" HeaderText="Plataforma" />
                    <asp:BoundField DataField="ANO_LANZAMIENTO" HeaderText="Año" />
                    <asp:BoundField DataField="HORAS_JUGADAS" HeaderText="Horas jugadas" />
                    <asp:BoundField DataField="TERMINADO" HeaderText="Terminado" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar"
                                CommandName="Editar" CommandArgument='<%# Eval("ID") %>'></asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar"
                                CssClass="eliminar" CommandName="Delete"
                                CommandArgument='<%# Eval("ID") %>'
                                OnClientClick="return confirm('¿Está seguro de eliminar este videojuego?');"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <div class="pie">Examen Práctico - Sarasti Sebastian | Arquitectura N-Layer</div>

    </div>
    </form>
</body>
</html>
