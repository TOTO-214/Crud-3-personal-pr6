<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="CRUD_3_PR6.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Mantenimiento de Viajes de Estudio</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-4">
            
            <div class="d-flex justify-content-start mb-3">
              
            </div>

            <div class="card shadow-sm mx-auto" style="max-width: 700px;">
                <div class="card-header bg-dark text-white">
                    <h3 class="card-title mb-0">Control de Viajes de Estudio</h3>
                </div>
                <div class="card-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Código del Viaje (6 Caracteres):</label>
                            <asp:TextBox ID="txtCodigoViaje" runat="server" CssClass="form-control" MaxLength="6"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Destino:</label>
                            <asp:TextBox ID="txtDestino" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-12">
                            <label class="form-label fw-bold">Cantidad de Alumnos:</label>
                            <asp:TextBox ID="txtCantidadAlumnos" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label fw-bold text-success">Costo por Alumno ($):</label>
                            <asp:TextBox ID="txtCostoAlumno" runat="server" CssClass="form-control bg-white" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold text-success">Costo Total a Pagar ($):</label>
                            <asp:TextBox ID="txtCostoTotal" runat="server" CssClass="form-control bg-white" Enabled="false"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mt-4 text-center">
                        <asp:Label ID="lblMensaje" runat="server" CssClass="fw-bold fs-5"></asp:Label>
                    </div>
                </div>
                
                <div class="card-footer text-center bg-light">
                    <asp:Button ID="btnNew" runat="server" Text="NEW" CssClass="btn btn-outline-primary mx-1" OnClick="btnNew_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="SAVE" CssClass="btn btn-outline-success mx-1" OnClick="btnSave_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="UPDATE" CssClass="btn btn-outline-warning mx-1" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="DELETE" CssClass="btn btn-outline-danger mx-1" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnSearch" runat="server" Text="SEARCH" CssClass="btn btn-outline-info mx-1" OnClick="btnSearch_Click" />
                </div>
            </div>

            <div class="mt-4 mx-auto" style="max-width: 800px;">
                <asp:GridView ID="GridViewViajes" runat="server" CssClass="table table-striped table-bordered bg-white shadow-sm" AutoGenerateColumns="true">
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>