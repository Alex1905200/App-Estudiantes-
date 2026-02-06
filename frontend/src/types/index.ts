// Tipos para Estudiantes
export interface Estudiante {
  id: number;
  nombreCompleto: string;
  cedula: string;
  email: string;
  carrera: string;
  semestre: string;
  estado: string;
  totalMatriculas: number;
  matriculas: Matricula[];
}

export interface Matricula {
  id: number;
  curso: string;
  codigoCurso: string;
  creditos: number;
  estado: string;
  periodoAcademico?: string;
}

// Tipos para Estadísticas
export interface Estadisticas {
  postgresql: {
    totalEstudiantes: number;
    estudiantesActivos: number;
    estudiantesInactivos: number;
    totalMatriculas: number;
    promedioMatriculasPorEstudiante: number;
  };
  mongodb: {
    totalDocumentos: number;
    documentosActivos: number;
    documentosInactivos: number;
  };
  diferencias: {
    diferenciaTotal: number;
    sincronizado: boolean;
  };
}

// Tipos para Sincronización
export interface SyncResult {
  success: boolean;
  message: string;
  processedCount: number;
  failedCount: number;
  direction: string;
  durationMs?: number;
  errorDetail?: string;
}

export interface SyncLog {
  fechaSync: string | Date;
  origen: string;
  destino: string;
  tipoOperacion: string;
  estado: "Exitosa" | "Fallida" | string;
  mensaje: string;
  duracionMs: number;
}
