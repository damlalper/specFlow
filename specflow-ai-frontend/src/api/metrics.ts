import api from './client';

export interface MetricsDto {
  specCompleteness: number;
  storyClarity: number;
  testCoverage: number;
  calculatedAt: string;
}

export interface QaReportDto {
  id: string;
  projectId: string;
  content: string;
  generatedAt: string;
}

export const metricsApi = {
  get: (projectId: string) => api.get<MetricsDto>(`/metrics/${projectId}`),
  getQaReports: (projectId: string) =>
    api.get<{ items: QaReportDto[] }>(`/qareports/project/${projectId}`),
};
