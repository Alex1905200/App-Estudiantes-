import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import { getEstudianteDetalle, syncBidirectional } from "../services/api";
import type { Estudiante } from "../types";
import Loading from "../components/common/Loading";
import Card from "../components/common/Card";
import Button from "../components/common/Button";
import {
  containerStyles,
  textStyles,
  badgeStyles,
  tableStyles,
} from "../styles/common";
import { colors, spacing } from "../styles/variables";

export default function EstudianteDetalle() {
  const { id } = useParams<{ id: string }>();
  const [estudiante, setEstudiante] = useState<Estudiante | null>(null);
  const [loading, setLoading] = useState(true);
  const [syncing, setSyncing] = useState(false);
  const [syncMessage, setSyncMessage] = useState("");

  useEffect(() => {
    if (id) {
      loadEstudiante(parseInt(id));
    }
  }, [id]);

  const loadEstudiante = async (estudianteId: number) => {
    try {
      setLoading(true);
      const data = await getEstudianteDetalle(estudianteId);
      setEstudiante(data);
    } catch (error) {
      console.error("Error cargando estudiante:", error);
    } finally {
      setLoading(false);
    }
  };

  const handleSync = async () => {
    if (!id) return;

    try {
      setSyncing(true);
      setSyncMessage("");
      const result = await syncBidirectional(parseInt(id));
      setSyncMessage(result.message);

      // Recargar datos
      setTimeout(() => {
        loadEstudiante(parseInt(id));
      }, 1000);
    } catch (error) {
      const errorMessage =
        error instanceof Error ? error.message : "Error desconocido";
      setSyncMessage(`Error: ${errorMessage}`);
    } finally {
      setSyncing(false);
    }
  };

  if (loading) {
    return (
      <div style={containerStyles.page}>
        <Loading message="Cargando detalles del estudiante..." />
      </div>
    );
  }

  if (!estudiante) {
    return (
      <div style={containerStyles.page}>
        <div
          style={{ textAlign: "center", padding: "3rem", color: colors.error }}
        >
          Estudiante no encontrado
        </div>
        <div style={{ textAlign: "center" }}>
          <Link to="/estudiantes" style={{ color: colors.primaryLight }}>
            ← Volver al listado
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div style={containerStyles.page}>
      <div style={{ marginBottom: spacing.xl }}>
        <Link
          to="/estudiantes"
          style={{ color: colors.primaryLight, textDecoration: "none" }}
        >
          ← Volver al listado
        </Link>
      </div>

      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          marginBottom: "2rem",
        }}
      >
        <h1 style={textStyles.title}>📄 Detalle del Estudiante</h1>
        <Button onClick={handleSync} loading={syncing} variant="primary">
          🔄 Sincronizar
        </Button>
      </div>

      {syncMessage && (
        <div
          style={{
            padding: spacing.md,
            backgroundColor: syncMessage.includes("Error")
              ? colors.errorLight
              : colors.successLight,
            color: syncMessage.includes("Error")
              ? colors.errorDark
              : colors.successDark,
            borderRadius: "8px",
            marginBottom: spacing.xl,
          }}
        >
          {syncMessage}
        </div>
      )}

      <div
        style={{
          display: "grid",
          gridTemplateColumns: "1fr 1fr",
          gap: spacing.xl,
          marginBottom: spacing.xl,
        }}
      >
        <Card title="Información Personal">
          <div style={infoRowStyle}>
            <strong>ID:</strong> {estudiante.id}
          </div>
          <div style={infoRowStyle}>
            <strong>Nombre Completo:</strong> {estudiante.nombreCompleto}
          </div>
          <div style={infoRowStyle}>
            <strong>Cédula:</strong> {estudiante.cedula}
          </div>
          <div style={infoRowStyle}>
            <strong>Email:</strong> {estudiante.email}
          </div>
        </Card>

        <Card title="Información Académica">
          <div style={infoRowStyle}>
            <strong>Carrera:</strong> {estudiante.carrera}
          </div>
          <div style={infoRowStyle}>
            <strong>Semestre:</strong> {estudiante.semestre}
          </div>
          <div style={infoRowStyle}>
            <strong>Estado:</strong>{" "}
            <span
              style={{
                ...badgeStyles.base,
                ...(estudiante.estado === "Activo"
                  ? badgeStyles.success
                  : badgeStyles.error),
              }}
            >
              {estudiante.estado}
            </span>
          </div>
          <div style={infoRowStyle}>
            <strong>Total Matrículas:</strong> {estudiante.totalMatriculas}
          </div>
        </Card>
      </div>

      <Card title="Matrículas">
        {estudiante.matriculas && estudiante.matriculas.length > 0 ? (
          <div style={tableStyles.container}>
            <table style={tableStyles.table}>
              <thead>
                <tr>
                  <th style={tableStyles.th}>ID</th>
                  <th style={tableStyles.th}>Curso</th>
                  <th style={tableStyles.th}>Código</th>
                  <th style={tableStyles.th}>Créditos</th>
                  <th style={tableStyles.th}>Período</th>
                  <th style={tableStyles.th}>Estado</th>
                </tr>
              </thead>
              <tbody>
                {estudiante.matriculas.map((matricula) => (
                  <tr key={matricula.id}>
                    <td style={tableStyles.td}>{matricula.id}</td>
                    <td style={tableStyles.td}>{matricula.curso}</td>
                    <td style={tableStyles.td}>{matricula.codigoCurso}</td>
                    <td style={tableStyles.td}>{matricula.creditos}</td>
                    <td style={tableStyles.td}>
                      {matricula.periodoAcademico || "N/A"}
                    </td>
                    <td style={tableStyles.td}>
                      <span
                        style={{
                          ...badgeStyles.base,
                          ...(matricula.estado === "Completada"
                            ? badgeStyles.success
                            : badgeStyles.info),
                        }}
                      >
                        {matricula.estado}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <p style={{ color: colors.gray500 }}>
            No tiene matrículas registradas
          </p>
        )}
      </Card>
    </div>
  );
}

const infoRowStyle: React.CSSProperties = {
  padding: "0.75rem 0",
  borderBottom: `1px solid ${colors.gray200}`,
  display: "flex",
  justifyContent: "space-between",
};
