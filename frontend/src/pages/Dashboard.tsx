import { useEffect, useState } from "react";
import {
  getEstadisticas,
  healthCheckMongo,
  healthCheckPostgres,
} from "../services/api";
import type { Estadisticas } from "../types";
import Loading from "../components/common/Loading";
import Card from "../components/common/Card";
import { containerStyles, gridStyles, textStyles } from "../styles/common";
import { colors } from "../styles/variables";

export default function Dashboard() {
  const [stats, setStats] = useState<Estadisticas | null>(null);
  const [mongoHealth, setMongoHealth] = useState<string>("checking");
  const [pgHealth, setPgHealth] = useState<string>("checking");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [statsData, mongoData, pgData] = await Promise.all([
        getEstadisticas(),
        healthCheckMongo(),
        healthCheckPostgres(),
      ]);
      setStats(statsData);
      setMongoHealth(mongoData.status);
      setPgHealth(pgData.status);
    } catch (error) {
      console.error("Error cargando dashboard:", error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div style={containerStyles.page}>
        <Loading message="Cargando estadísticas..." />
      </div>
    );
  }

  if (!stats) {
    return (
      <div style={containerStyles.page}>
        <div
          style={{ textAlign: "center", padding: "3rem", color: colors.error }}
        >
          Error al cargar estadísticas
        </div>
      </div>
    );
  }

  return (
    <div style={containerStyles.page}>
      <h1 style={textStyles.title}>📊 Dashboard - EduManage</h1>

      {/* Health Status */}
      <div
        style={{
          ...gridStyles.base,
          ...gridStyles.cols2,
          marginBottom: "2rem",
        }}
      >
        <Card bordered>
          <h3 style={textStyles.heading}>PostgreSQL</h3>
          <p style={{ fontSize: "1.125rem" }}>
            Estado:{" "}
            <span
              style={
                pgHealth === "healthy"
                  ? { color: colors.success, fontWeight: 600 }
                  : { color: colors.error, fontWeight: 600 }
              }
            >
              {pgHealth === "healthy" ? "✅ Conectado" : "❌ Desconectado"}
            </span>
          </p>
        </Card>

        <Card bordered>
          <h3 style={textStyles.heading}>MongoDB</h3>
          <p style={{ fontSize: "1.125rem" }}>
            Estado:{" "}
            <span
              style={
                mongoHealth === "healthy"
                  ? { color: colors.success, fontWeight: 600 }
                  : { color: colors.error, fontWeight: 600 }
              }
            >
              {mongoHealth === "healthy" ? "✅ Conectado" : "❌ Desconectado"}
            </span>
          </p>
        </Card>
      </div>

      {/* Estadísticas PostgreSQL */}
      <h2 style={textStyles.subtitle}>PostgreSQL</h2>
      <div
        style={{
          ...gridStyles.base,
          ...gridStyles.cols4,
          marginBottom: "2rem",
        }}
      >
        <div style={{ ...statCardStyle, backgroundColor: colors.infoLight }}>
          <div style={statNumberStyle}>{stats.postgresql.totalEstudiantes}</div>
          <div style={statLabelStyle}>Total Estudiantes</div>
        </div>
        <div style={{ ...statCardStyle, backgroundColor: colors.successLight }}>
          <div style={statNumberStyle}>
            {stats.postgresql.estudiantesActivos}
          </div>
          <div style={statLabelStyle}>Estudiantes Activos</div>
        </div>
        <div style={{ ...statCardStyle, backgroundColor: colors.errorLight }}>
          <div style={statNumberStyle}>
            {stats.postgresql.estudiantesInactivos}
          </div>
          <div style={statLabelStyle}>Estudiantes Inactivos</div>
        </div>
        <div style={{ ...statCardStyle, backgroundColor: colors.warningLight }}>
          <div style={statNumberStyle}>{stats.postgresql.totalMatriculas}</div>
          <div style={statLabelStyle}>Total Matrículas</div>
        </div>
      </div>

      {/* Estadísticas MongoDB */}
      <h2 style={textStyles.subtitle}>MongoDB</h2>
      <div
        style={{
          ...gridStyles.base,
          ...gridStyles.cols3,
          marginBottom: "2rem",
        }}
      >
        <div style={{ ...statCardStyle, backgroundColor: "#e0e7ff" }}>
          <div style={statNumberStyle}>{stats.mongodb.totalDocumentos}</div>
          <div style={statLabelStyle}>Total Documentos</div>
        </div>
        <div style={{ ...statCardStyle, backgroundColor: colors.successLight }}>
          <div style={statNumberStyle}>{stats.mongodb.documentosActivos}</div>
          <div style={statLabelStyle}>Documentos Activos</div>
        </div>
        <div style={{ ...statCardStyle, backgroundColor: colors.errorLight }}>
          <div style={statNumberStyle}>{stats.mongodb.documentosInactivos}</div>
          <div style={statLabelStyle}>Documentos Inactivos</div>
        </div>
      </div>

      {/* Estado de Sincronización */}
      <Card>
        <h3 style={textStyles.heading}>Estado de Sincronización</h3>
        <p style={{ fontSize: "1.125rem" }}>
          {stats.diferencias.sincronizado ? (
            <span style={{ color: colors.success, fontWeight: 600 }}>
              ✅ Bases de datos sincronizadas
            </span>
          ) : (
            <span style={{ color: colors.warning, fontWeight: 600 }}>
              ⚠️ Diferencia de {stats.diferencias.diferenciaTotal} registros
            </span>
          )}
        </p>
      </Card>
    </div>
  );
}

const statCardStyle: React.CSSProperties = {
  padding: "1.5rem",
  borderRadius: "8px",
  textAlign: "center" as const,
};

const statNumberStyle: React.CSSProperties = {
  fontSize: "2.5rem",
  fontWeight: "bold",
  color: colors.gray900,
};

const statLabelStyle: React.CSSProperties = {
  fontSize: "0.875rem",
  color: colors.gray600,
  marginTop: "0.5rem",
};
