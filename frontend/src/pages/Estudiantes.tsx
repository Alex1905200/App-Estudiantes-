import { useEffect, useState } from "react";
import { getEstudiantesPostgres } from "../services/api";
import type { Estudiante } from "../types";
import Loading from "../components/common/Loading";
import EstudiantesTable from "../components/estudiantes/EstudiantesTable";
import { containerStyles, textStyles } from "../styles/common";
import { colors } from "../styles/variables";

export default function Estudiantes() {
  const [estudiantes, setEstudiantes] = useState<Estudiante[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadEstudiantes();
  }, []);

  const loadEstudiantes = async () => {
    try {
      setLoading(true);
      const data = await getEstudiantesPostgres();
      setEstudiantes(data.estudiantes || []);
    } catch (error) {
      console.error("Error cargando estudiantes:", error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div style={containerStyles.page}>
        <Loading message="Cargando estudiantes..." />
      </div>
    );
  }

  return (
    <div style={containerStyles.page}>
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          marginBottom: "2rem",
        }}
      >
        <h1 style={textStyles.title}>👥 Estudiantes</h1>
        <div
          style={{
            padding: "0.75rem 1.5rem",
            backgroundColor: colors.infoLight,
            borderRadius: "8px",
            fontWeight: 600,
            color: colors.infoDark,
          }}
        >
          Total: {estudiantes.length}
        </div>
      </div>

      <EstudiantesTable estudiantes={estudiantes} />
    </div>
  );
}
