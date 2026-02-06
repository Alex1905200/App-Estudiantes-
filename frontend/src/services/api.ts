import axios from "axios";
import type { Estudiante, Estadisticas, SyncResult, SyncLog } from "../types";

const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5218/api";
const BASE_URL = import.meta.env.VITE_BASE_URL || "http://localhost:5218";

const api = axios.create({
  baseURL: API_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

const baseApi = axios.create({
  baseURL: BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

// ==================== ESTUDIANTES ====================
export const getEstudiantesPostgres = async () => {
  const response = await api.get("/Estudiantes/postgres");
  return response.data;
};

export const getEstudiantesMongo = async () => {
  const response = await api.get("/Estudiantes/mongodb");
  return response.data;
};

export const getEstadisticas = async (): Promise<Estadisticas> => {
  const response = await api.get("/Estudiantes/stats");
  return response.data;
};

export const getEstudianteDetalle = async (id: number): Promise<Estudiante> => {
  const response = await api.get(`/Estudiantes/postgres/${id}`);
  return response.data.estudiante;
};

export const compararEstudiante = async (id: number) => {
  const response = await api.get(`/Estudiantes/compare/${id}`);
  return response.data;
};

// ==================== SINCRONIZACIÓN ====================
export const syncPostgresToMongoAll = async (): Promise<SyncResult> => {
  const response = await api.post("/Sync/postgres-to-mongo/all");
  return response.data;
};

export const syncPostgresToMongo = async (id: number): Promise<SyncResult> => {
  const response = await api.post(`/Sync/postgres-to-mongo/${id}`);
  return response.data;
};

export const syncMongoToPostgresAll = async (): Promise<SyncResult> => {
  const response = await api.post("/Sync/mongo-to-postgres/all");
  return response.data;
};

export const syncBidirectional = async (id: number): Promise<SyncResult> => {
  const response = await api.post(`/Sync/bidirectional/${id}`);
  return response.data;
};

export const getSyncLogs = async (
  limit: number = 50
): Promise<{ total: number; logs: SyncLog[] }> => {
  const response = await api.get(`/Sync/logs?limit=${limit}`);
  return response.data;
};

export const getSyncStats = async () => {
  const response = await api.get("/Sync/stats");
  return response.data;
};

// ==================== HEALTH CHECKS ====================
export const healthCheckMongo = async () => {
  const response = await baseApi.get("/health/mongodb");
  return response.data;
};

export const healthCheckPostgres = async () => {
  const response = await baseApi.get("/health/postgresql");
  return response.data;
};
