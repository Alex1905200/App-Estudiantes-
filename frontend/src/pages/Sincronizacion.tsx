import { useEffect, useState } from "react";
import {
  syncPostgresToMongoAll,
  syncMongoToPostgresAll,
  getSyncLogs,
  getSyncStats,
} from "../services/api";
import type { SyncLog } from "../types";
import Loading from "../components/common/Loading";
import Card from "../components/common/Card";
import Button from "../components/common/Button";
import {
  containerStyles,
  textStyles,
  tableStyles,
  badgeStyles,
} from "../styles/common";
import { colors, spacing } from "../styles/variables";

// Interfaz para las estadísticas de sincronización (corregida para coincidir con el backend)
interface SyncStats {
  totalSincronizaciones: number;
  exitosas: number;
  fallidas: number;
  duracionPromedio: number;
}

export default function Sincronizacion() {
  const [logs, setLogs] = useState<SyncLog[]>([]);
  const [stats, setStats] = useState<SyncStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [syncing, setSyncing] = useState(false);
  const [syncMessage, setSyncMessage] = useState("");
  const [syncType, setSyncType] = useState<
    "pg-to-mongo" | "mongo-to-pg" | null
  >(null);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [logsData, statsData] = await Promise.all([
        getSyncLogs(20),
        getSyncStats(),
      ]);
      setLogs(logsData.logs || []);
      setStats(statsData);
    } catch (error) {
      console.error("Error cargando datos de sincronización:", error);
    } finally {
      setLoading(false);
    }
  };

  const handleSyncPgToMongo = async () => {
    try {
      setSyncing(true);
      setSyncMessage("");
      setSyncType("pg-to-mongo");

      const result = await syncPostgresToMongoAll();

      if (result.success) {
        setSyncMessage(`✅ ${result.message} (${result.durationMs}ms)`);
      } else {
        setSyncMessage(`❌ ${result.message}`);
      }

      // Recargar datos
      setTimeout(() => {
        loadData();
      }, 1000);
    } catch (error) {
      const errorMessage =
        error instanceof Error ? error.message : "Error desconocido";
      setSyncMessage(`❌ Error: ${errorMessage}`);
    } finally {
      setSyncing(false);
      setSyncType(null);
    }
  };

  const handleSyncMongoToPg = async () => {
    try {
      setSyncing(true);
      setSyncMessage("");
      setSyncType("mongo-to-pg");

      const result = await syncMongoToPostgresAll();

      if (result.success) {
        setSyncMessage(`✅ ${result.message} (${result.durationMs}ms)`);
      } else {
        setSyncMessage(`❌ ${result.message}`);
      }

      // Recargar datos
      setTimeout(() => {
        loadData();
      }, 1000);
    } catch (error) {
      const errorMessage =
        error instanceof Error ? error.message : "Error desconocido";
      setSyncMessage(`❌ Error: ${errorMessage}`);
    } finally {
      setSyncing(false);
      setSyncType(null);
    }
  };

  if (loading) {
    return (
      <div style={containerStyles.page}>
        <Loading message="Cargando información de sincronización..." />
      </div>
    );
  }

  return (
    <div style={containerStyles.page}>
      <h1 style={textStyles.title}>🔄 Módulo de Sincronización</h1>

      {/* Mensaje de resultado */}
      {syncMessage && (
        <div
          style={{
            padding: spacing.md,
            backgroundColor: syncMessage.includes("❌")
              ? colors.errorLight
              : colors.successLight,
            color: syncMessage.includes("❌")
              ? colors.errorDark
              : colors.successDark,
            borderRadius: "8px",
            marginBottom: spacing.xl,
            fontSize: "1rem",
            fontWeight: 500,
          }}
        >
          {syncMessage}
        </div>
      )}

      {/* Botones de sincronización */}
      <div style={{ ...syncButtonsContainer, marginBottom: spacing.xl }}>
        <Card>
          <div style={syncCardContent}>
            <div>
              <h3 style={textStyles.heading}>PostgreSQL → MongoDB</h3>
              <p style={{ color: colors.gray600, marginTop: spacing.sm }}>
                Sincronizar datos desde PostgreSQL hacia MongoDB
              </p>
            </div>
            <Button
              onClick={handleSyncPgToMongo}
              loading={syncing && syncType === "pg-to-mongo"}
              disabled={syncing}
              variant="primary"
            >
              {syncing && syncType === "pg-to-mongo"
                ? "Sincronizando..."
                : "→ Sincronizar PG→Mongo"}
            </Button>
          </div>
        </Card>

        <Card>
          <div style={syncCardContent}>
            <div>
              <h3 style={textStyles.heading}>MongoDB → PostgreSQL</h3>
              <p style={{ color: colors.gray600, marginTop: spacing.sm }}>
                Sincronizar datos desde MongoDB hacia PostgreSQL
              </p>
            </div>
            <Button
              onClick={handleSyncMongoToPg}
              loading={syncing && syncType === "mongo-to-pg"}
              disabled={syncing}
              variant="success"
            >
              {syncing && syncType === "mongo-to-pg"
                ? "Sincronizando..."
                : "← Sincronizar Mongo→PG"}
            </Button>
          </div>
        </Card>
      </div>

      {/* Estadísticas */}
      {stats && (
        <div style={{ marginBottom: spacing.xl }}>
          <h2 style={textStyles.subtitle}>📊 Estadísticas de Sincronización</h2>
          <div
            style={{
              display: "grid",
              gridTemplateColumns: "repeat(4, 1fr)",
              gap: spacing.md,
            }}
          >
            <div style={statCardStyle}>
              <div
                style={{
                  fontSize: "2rem",
                  fontWeight: "bold",
                  color: colors.info,
                }}
              >
                {stats.totalSincronizaciones || 0}
              </div>
              <div
                style={{
                  fontSize: "0.875rem",
                  color: colors.gray600,
                  marginTop: spacing.sm,
                }}
              >
                Total Sincronizaciones
              </div>
            </div>
            <div style={statCardStyle}>
              <div
                style={{
                  fontSize: "2rem",
                  fontWeight: "bold",
                  color: colors.success,
                }}
              >
                {stats.exitosas || 0}
              </div>
              <div
                style={{
                  fontSize: "0.875rem",
                  color: colors.gray600,
                  marginTop: spacing.sm,
                }}
              >
                Exitosas
              </div>
            </div>
            <div style={statCardStyle}>
              <div
                style={{
                  fontSize: "2rem",
                  fontWeight: "bold",
                  color: colors.error,
                }}
              >
                {stats.fallidas || 0}
              </div>
              <div
                style={{
                  fontSize: "0.875rem",
                  color: colors.gray600,
                  marginTop: spacing.sm,
                }}
              >
                Fallidas
              </div>
            </div>
            <div style={statCardStyle}>
              <div
                style={{
                  fontSize: "2rem",
                  fontWeight: "bold",
                  color: colors.warning,
                }}
              >
                {Math.round(stats.duracionPromedio || 0)}ms
              </div>
              <div
                style={{
                  fontSize: "0.875rem",
                  color: colors.gray600,
                  marginTop: spacing.sm,
                }}
              >
                Duración Promedio
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Logs de sincronización */}
      <div>
        <div
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            marginBottom: spacing.md,
          }}
        >
          <h2 style={textStyles.subtitle}>
            📋 Historial de Sincronizaciones (últimas 20)
          </h2>
          <Button onClick={loadData} variant="secondary">
            🔄 Actualizar
          </Button>
        </div>

        {logs.length > 0 ? (
          <div style={tableStyles.container}>
            <table style={tableStyles.table}>
              <thead>
                <tr>
                  <th style={tableStyles.th}>Fecha</th>
                  <th style={tableStyles.th}>Origen</th>
                  <th style={tableStyles.th}>Destino</th>
                  <th style={tableStyles.th}>Operación</th>
                  <th style={tableStyles.th}>Estado</th>
                  <th style={tableStyles.th}>Mensaje</th>
                  <th style={tableStyles.th}>Duración</th>
                </tr>
              </thead>
              <tbody>
                {logs.map((log, index) => (
                  <tr key={index} style={tableStyles.row}>
                    <td style={tableStyles.td}>
                      {new Date(log.fechaSync).toLocaleString("es-ES")}
                    </td>
                    <td style={tableStyles.td}>
                      <span
                        style={{
                          ...badgeStyles.base,
                          ...(log.origen === "PostgreSQL"
                            ? badgeStyles.info
                            : {
                                backgroundColor: "#e0e7ff",
                                color: colors.infoDark,
                              }),
                        }}
                      >
                        {log.origen}
                      </span>
                    </td>
                    <td style={tableStyles.td}>
                      <span
                        style={{
                          ...badgeStyles.base,
                          ...(log.destino === "MongoDB"
                            ? {
                                backgroundColor: "#e0e7ff",
                                color: colors.infoDark,
                              }
                            : badgeStyles.info),
                        }}
                      >
                        {log.destino}
                      </span>
                    </td>
                    <td style={tableStyles.td}>{log.tipoOperacion}</td>
                    <td style={tableStyles.td}>
                      <span
                        style={{
                          ...badgeStyles.base,
                          ...(log.estado === "Exitosa"
                            ? badgeStyles.success
                            : badgeStyles.error),
                        }}
                      >
                        {log.estado}
                      </span>
                    </td>
                    <td style={tableStyles.td}>{log.mensaje}</td>
                    <td style={tableStyles.td}>{log.duracionMs}ms</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Card>
            <p
              style={{
                textAlign: "center",
                color: colors.gray500,
                padding: spacing.xl,
              }}
            >
              No hay registros de sincronización todavía
            </p>
          </Card>
        )}
      </div>

      {/* Información adicional */}
      <Card>
        <h3 style={textStyles.heading}>ℹ️ Información sobre Sincronización</h3>
        <div style={{ color: colors.gray600, lineHeight: 1.8 }}>
          <p>
            <strong>Estrategia:</strong> Última actualización gana (Last Write
            Wins)
          </p>
          <p>
            <strong>PostgreSQL → MongoDB:</strong> Transforma datos relacionales
            en documentos desnormalizados
          </p>
          <p>
            <strong>MongoDB → PostgreSQL:</strong> Transforma documentos en
            tablas relacionales normalizadas
          </p>
          <p>
            <strong>Resolución de conflictos:</strong> Se comparan los
            timestamps y prevalece el más reciente
          </p>
        </div>
      </Card>
    </div>
  );
}

const syncButtonsContainer: React.CSSProperties = {
  display: "grid",
  gridTemplateColumns: "1fr 1fr",
  gap: spacing.xl,
};

const syncCardContent: React.CSSProperties = {
  display: "flex",
  justifyContent: "space-between",
  alignItems: "center",
  gap: spacing.xl,
};

const statCardStyle: React.CSSProperties = {
  backgroundColor: colors.white,
  padding: spacing.xl,
  borderRadius: "8px",
  boxShadow: "0 1px 3px rgba(0,0,0,0.1)",
  textAlign: "center" as const,
};
