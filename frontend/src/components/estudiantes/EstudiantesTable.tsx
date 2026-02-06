import { Link } from "react-router-dom";
import type { Estudiante } from "../../types";
import { tableStyles, badgeStyles, buttonStyles } from "../../styles/common";

interface EstudiantesTableProps {
  estudiantes: Estudiante[];
}

export default function EstudiantesTable({
  estudiantes,
}: EstudiantesTableProps) {
  return (
    <div style={tableStyles.container}>
      <table style={tableStyles.table}>
        <thead>
          <tr>
            <th style={tableStyles.th}>ID</th>
            <th style={tableStyles.th}>Nombre Completo</th>
            <th style={tableStyles.th}>Cédula</th>
            <th style={tableStyles.th}>Email</th>
            <th style={tableStyles.th}>Carrera</th>
            <th style={tableStyles.th}>Semestre</th>
            <th style={tableStyles.th}>Estado</th>
            <th style={tableStyles.th}>Matrículas</th>
            <th style={tableStyles.th}>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {estudiantes.map((estudiante) => (
            <tr key={estudiante.id} style={tableStyles.row}>
              <td style={tableStyles.td}>{estudiante.id}</td>
              <td style={tableStyles.td}>{estudiante.nombreCompleto}</td>
              <td style={tableStyles.td}>{estudiante.cedula}</td>
              <td style={tableStyles.td}>{estudiante.email}</td>
              <td style={tableStyles.td}>{estudiante.carrera}</td>
              <td style={tableStyles.td}>{estudiante.semestre}</td>
              <td style={tableStyles.td}>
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
              </td>
              <td style={tableStyles.td}>{estudiante.totalMatriculas}</td>
              <td style={tableStyles.td}>
                <Link
                  to={`/estudiantes/${estudiante.id}`}
                  style={{
                    ...buttonStyles.base,
                    ...buttonStyles.primary,
                    padding: "0.5rem 1rem",
                    fontSize: "0.875rem",
                  }}
                >
                  Ver Detalle
                </Link>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
